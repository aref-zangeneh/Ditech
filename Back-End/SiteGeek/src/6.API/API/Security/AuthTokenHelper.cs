using Domain.Entities.Customers;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace API.Security;

public static class AuthTokenHelper
{
    private const string DefaultSecret = "Daitech_SiteGeek_JWT_Secret_Key_2026_ChangeInProd_!@#987";

    private static byte[] GetSecretBytes(IConfiguration? config)
    {
        var secret = config?["Auth:JwtSecret"];
        if (string.IsNullOrWhiteSpace(secret))
            secret = Environment.GetEnvironmentVariable("AUTH_JWT_SECRET") ?? DefaultSecret;
        return Encoding.UTF8.GetBytes(secret);
    }

    public static string GenerateToken(Customer customer, IConfiguration? config = null, int expireDays = 30)
    {
        var header = new { alg = "HS256", typ = "JWT" };
        var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var expUnix = DateTimeOffset.UtcNow.AddDays(expireDays).ToUnixTimeSeconds();

        var payload = new JwtPayloadModel
        {
            Sub = customer.Id,
            Guid = customer.CustomerGuid.ToString(),
            Phone = customer.Phone ?? string.Empty,
            Email = customer.Email ?? string.Empty,
            Iat = nowUnix,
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

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (payload.Exp <= nowUnix)
                return null;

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
        [JsonProperty("iat")]
        public long Iat { get; set; }
        [JsonProperty("exp")]
        public long Exp { get; set; }
    }
}
