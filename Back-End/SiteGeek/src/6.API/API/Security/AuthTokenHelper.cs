using Domain.Entities.Customers;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace API.Security;

public static class AuthTokenHelper
{
    private const string DevFallbackSecret = "Daitech_SiteGeek_JWT_Secret_Key_2026_ChangeInProd_!@#987";
    private const string ExpectedIssuer = "daitech-api";
    private const string ExpectedAudience = "daitech-storefront";

    // Tracks per-customer minimum valid iatMs (revokes all older tokens upon password reset/change or logout)
    private static readonly ConcurrentDictionary<int, long> RevokedBeforeMs = new();

    private static byte[] GetSecretBytes(IConfiguration? config)
    {
        var secret = config?["Auth:JwtSecret"];
        if (string.IsNullOrWhiteSpace(secret))
            secret = Environment.GetEnvironmentVariable("AUTH_JWT_SECRET");

        if (string.IsNullOrWhiteSpace(secret))
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            if (!env.Equals("Development", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("AUTH_JWT_SECRET / Auth:JwtSecret must be configured in non-Development environments.");
            secret = DevFallbackSecret;
        }
        return Encoding.UTF8.GetBytes(secret);
    }

    public static void RevokeTokensForCustomer(int customerId)
    {
        if (customerId > 0)
            RevokedBeforeMs[customerId] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public static string SignGuestToken(Guid guestGuid, IConfiguration? config = null)
    {
        var raw = guestGuid.ToString("N");
        using var hmac = new HMACSHA256(GetSecretBytes(config));
        var sig = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes($"guest:{raw}")));
        return $"{raw}.{sig}";
    }

    public static Guid? VerifyGuestToken(string? token, IConfiguration? config = null)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;
        var parts = token.Split('.');
        if (parts.Length != 2 || !Guid.TryParseExact(parts[0], "N", out var guid))
            return null;
        try
        {
            using var hmac = new HMACSHA256(GetSecretBytes(config));
            var expected = hmac.ComputeHash(Encoding.UTF8.GetBytes($"guest:{parts[0]}"));
            var provided = Base64UrlDecode(parts[1]);
            return CryptographicOperations.FixedTimeEquals(expected, provided) ? guid : null;
        }
        catch
        {
            return null;
        }
    }

    public static string SignPurposeToken(string purpose, string payload, IConfiguration? config = null)
    {
        using var hmac = new HMACSHA256(GetSecretBytes(config));
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{purpose}:{payload}")));
    }

    public static bool VerifyPurposeToken(string purpose, string payload, string? providedSig, IConfiguration? config = null)
    {
        if (string.IsNullOrWhiteSpace(providedSig))
            return false;
        try
        {
            using var hmac = new HMACSHA256(GetSecretBytes(config));
            var expected = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{purpose}:{payload}"));
            var provided = Base64UrlDecode(providedSig);
            return CryptographicOperations.FixedTimeEquals(expected, provided);
        }
        catch
        {
            return false;
        }
    }

    public static string GenerateToken(Customer customer, IConfiguration? config = null, int expireDays = 7)
    {
        var header = new { alg = "HS256", typ = "JWT" };
        var now = DateTimeOffset.UtcNow;
        var nowUnix = now.ToUnixTimeSeconds();
        var nowMs = now.ToUnixTimeMilliseconds();
        var expUnix = now.AddDays(expireDays).ToUnixTimeSeconds();

        var payload = new JwtPayloadModel
        {
            Sub = customer.Id,
            Guid = customer.CustomerGuid.ToString(),
            Phone = customer.Phone ?? string.Empty,
            Email = customer.Email ?? string.Empty,
            Iss = ExpectedIssuer,
            Aud = ExpectedAudience,
            Iat = nowUnix,
            IatMs = nowMs,
            Exp = expUnix
        };

        var headerB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(header)));
        var payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
        var signingInput = $"{headerB64}.{payloadB64}";

        using var hmac = new HMACSHA256(GetSecretBytes(config));
        var sigBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
        var sigB64 = Base64UrlEncode(sigBytes);

        return $"{signingInput}.{sigB64}";
    }

    public static int? ValidateBearerHeader(HttpRequest request, IConfiguration? config = null)
    {
        var authHeader = request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;

        var token = authHeader["Bearer ".Length..].Trim();
        return ValidateToken(token, config);
    }

    public static int? ValidateToken(string token, IConfiguration? config = null)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var parts = token.Split('.');
        if (parts.Length != 3)
            return null;

        try
        {
            var signingInput = $"{parts[0]}.{parts[1]}";
            using var hmac = new HMACSHA256(GetSecretBytes(config));
            var expectedSig = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
            var providedSig = Base64UrlDecode(parts[2]);

            if (!CryptographicOperations.FixedTimeEquals(expectedSig, providedSig))
                return null;

            var payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
            var payload = JsonConvert.DeserializeObject<JwtPayloadModel>(payloadJson);
            if (payload == null || payload.Sub <= 0)
                return null;

            if (!string.IsNullOrEmpty(payload.Iss) && payload.Iss != ExpectedIssuer)
                return null;
            if (!string.IsNullOrEmpty(payload.Aud) && payload.Aud != ExpectedAudience)
                return null;

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (payload.Exp <= nowUnix)
                return null;

            if (RevokedBeforeMs.TryGetValue(payload.Sub, out var revokedBefore))
            {
                var tokenIssuedMs = payload.IatMs > 0 ? payload.IatMs : payload.Iat * 1000L;
                if (tokenIssuedMs <= revokedBefore)
                    return null;
            }

            return payload.Sub;
        }
        catch
        {
            return null;
        }
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    private sealed class JwtPayloadModel
    {
        [JsonProperty("sub")]
        public int Sub { get; set; }
        [JsonProperty("guid")]
        public string Guid { get; set; } = string.Empty;
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("iss")]
        public string Iss { get; set; } = string.Empty;
        [JsonProperty("aud")]
        public string Aud { get; set; } = string.Empty;
        [JsonProperty("iat")]
        public long Iat { get; set; }
        [JsonProperty("iatMs")]
        public long IatMs { get; set; }
        [JsonProperty("exp")]
        public long Exp { get; set; }
    }
}
