using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

/// <summary>
/// Official Melipayamak REST API provider supporting BOTH official API generations:
/// 1) Classic REST (rest.payamak-panel.com):
///    - Simple:  POST /api/SendSMS/SendSMS           { username, password, to, from, text, isFlash }
///    - Pattern: POST /api/SendSMS/BaseServiceNumber { username, password, text, to, bodyId }
///    - Credit:  POST /api/SendSMS/GetCredit         { username, password }
///    - Status:  POST /api/SendSMS/GetDeliveries2    { username, password, recID }
/// 2) Console API (console.melipayamak.com):
///    - Simple:  POST /api/send/simple/{token}       { from, to, text }
///    - Pattern: POST /api/send/shared/{token}       { bodyId, to, args[] }
///    - Credit:  GET  /api/receive/credit/{token}
/// </summary>
public class MelipayamakSmsProvider : ISmsGatewayProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MelipayamakSmsProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string ProviderType => SmsProviderTypes.Melipayamak;

    public async Task<SmsSendResult> SendAsync(SmsSendRequest request, CancellationToken cancellationToken = default)
    {
        var cfg = request.Config ?? new SmsProviderConfig { ProviderType = ProviderType };
        var apiMode = cfg.GetSetting("ApiMode", "ClassicRest");
        var isConsole = apiMode.Equals("ConsoleApi", StringComparison.OrdinalIgnoreCase);
        var receptors = (request.Receptors ?? new List<string>()).Where(r => !string.IsNullOrWhiteSpace(r)).ToList();

        var result = new SmsSendResult
        {
            ProviderType = ProviderType,
            ProviderDisplayName = cfg.DisplayName,
            SenderNumber = request.SenderNumber ?? string.Empty,
            Receptor = string.Join(",", receptors)
        };

        if (receptors.Count == 0)
        {
            result.Message = "شماره گیرنده برای ارسال پیامک مشخص نشده است.";
            return result;
        }

        return isConsole
            ? await SendViaConsoleApiAsync(request, cfg, receptors, result, cancellationToken)
            : await SendViaClassicRestAsync(request, cfg, receptors, result, cancellationToken);
    }

    private async Task<SmsSendResult> SendViaClassicRestAsync(
        SmsSendRequest request,
        SmsProviderConfig cfg,
        List<string> receptors,
        SmsSendResult result,
        CancellationToken cancellationToken)
    {
        var username = cfg.GetSetting("Username");
        var password = cfg.GetSetting("Password", request.Account?.Token ?? string.Empty);
        var baseUrl = cfg.GetSetting("BaseUrl", "https://rest.payamak-panel.com").TrimEnd('/');
        var isFlash = cfg.GetSetting("IsFlash", "false").Equals("true", StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            result.Message = "نام کاربری و رمز عبور (یا ApiKey) ملی‌پیامک در حالت REST کلاسیک الزامی است.";
            return result;
        }

        string endpoint;
        object payload;

        if (request.IsTemplateMode)
        {
            var rawBodyId = !string.IsNullOrWhiteSpace(request.TemplateIdOrName)
                ? SmsProviderConfig.NormalizeDigits(request.TemplateIdOrName)
                : SmsProviderConfig.NormalizeDigits(cfg.GetSetting("DefaultBodyId"));

            if (!int.TryParse(rawBodyId, out var bodyId) || bodyId <= 0)
            {
                result.Message = "در ارسال خدماتی ملی‌پیامک (BaseServiceNumber)، کد متن (bodyId) عددی معتبر الزامی است.";
                return result;
            }

            var args = ExtractOrderedArgs(request.TemplateParameters, request.Message);
            var joinedText = string.Join(";", args);
            if (string.IsNullOrWhiteSpace(joinedText))
            {
                result.Message = "مقادیر متغیرهای متن خدماتی ملی‌پیامک نمی‌تواند خالی باشد.";
                return result;
            }

            endpoint = $"{baseUrl}/api/SendSMS/BaseServiceNumber";
            payload = new
            {
                username,
                password,
                text = joinedText,
                to = receptors[0],
                bodyId
            };
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                result.Message = "متن پیامک نمی‌تواند خالی باشد.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.SenderNumber))
            {
                result.Message = "شماره خط ارسال‌کننده برای ارسال ساده ملی‌پیامک الزامی است.";
                return result;
            }

            endpoint = $"{baseUrl}/api/SendSMS/SendSMS";
            payload = new
            {
                username,
                password,
                to = string.Join(",", receptors),
                from = request.SenderNumber.Trim(),
                text = request.Message,
                isFlash
            };
        }

        result.EndpointCalled = endpoint;

        if (cfg.SandboxMode)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.StatusCode = 1;
            result.ReferenceId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            result.StatusText = "ارسال آزمایشی (Sandbox)";
            result.Message = $"ارسال شبیه‌سازی‌شده (Sandbox) از طریق ملی‌پیامک (REST کلاسیک) با خط «{request.SenderNumber}» ثبت شد.";
            result.RawResponse = "{\"RetStatus\":1,\"StrRetStatus\":\"Ok\",\"Value\":\"1000000001\"}";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(cfg.GetTimeoutSeconds());

            using var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            using var resp = await client.PostAsync(endpoint, content, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var retStatus = json?["RetStatus"]?.Value<int?>() ?? json?["retStatus"]?.Value<int?>() ?? 0;
            var valueRaw = json?["Value"]?.ToString()?.Trim() ?? json?["value"]?.ToString()?.Trim() ?? string.Empty;
            var strStatus = json?["StrRetStatus"]?.Value<string>() ?? json?["strRetStatus"]?.Value<string>() ?? string.Empty;

            result.StatusCode = retStatus;

            // Melipayamak returns RecId (> 1000) in Value when successful; small codes (0..35 or negative) indicate errors
            var parsedValueOk = long.TryParse(valueRaw, out var numericVal);
            var isSuccessRecId = retStatus == 1 && (!parsedValueOk || numericVal > 1000);

            if (resp.IsSuccessStatusCode && isSuccessRecId)
            {
                result.Success = true;
                result.ReferenceId = parsedValueOk ? numericVal : 0;
                result.StatusText = string.IsNullOrWhiteSpace(strStatus) ? "موفق" : strStatus;
                result.Message = $"پیامک با موفقیت از طریق ملی‌پیامک ارسال شد (کد پیگیری: {valueRaw}).";
            }
            else
            {
                result.Success = false;
                var errDesc = parsedValueOk ? TranslateMelipayamakCode(numericVal) : strStatus;
                result.StatusText = errDesc;
                result.Message = $"خطای ملی‌پیامک (RetStatus={retStatus}, Value={valueRaw}): {errDesc}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.StatusCode = 500;
            result.Message = $"خطا در ارتباط با وب‌سرویس ملی‌پیامک: {ex.Message}";
        }

        return result;
    }

    private async Task<SmsSendResult> SendViaConsoleApiAsync(
        SmsSendRequest request,
        SmsProviderConfig cfg,
        List<string> receptors,
        SmsSendResult result,
        CancellationToken cancellationToken)
    {
        var token = cfg.GetSetting("ApiToken", request.Account?.Token ?? string.Empty);
        var baseUrl = cfg.GetSetting("BaseUrl", "https://console.melipayamak.com").TrimEnd('/');

        if (string.IsNullOrWhiteSpace(token))
        {
            result.Message = "توکن کنسول ملی‌پیامک (ApiToken) تنظیم نشده است.";
            return result;
        }

        string endpoint;
        object payload;

        if (request.IsTemplateMode)
        {
            var rawBodyId = !string.IsNullOrWhiteSpace(request.TemplateIdOrName)
                ? SmsProviderConfig.NormalizeDigits(request.TemplateIdOrName)
                : SmsProviderConfig.NormalizeDigits(cfg.GetSetting("DefaultBodyId"));

            if (!int.TryParse(rawBodyId, out var bodyId) || bodyId <= 0)
            {
                result.Message = "در ارسال اشتراکی کنسول ملی‌پیامک (send/shared)، کد متن (bodyId) عددی معتبر الزامی است.";
                return result;
            }

            var args = ExtractOrderedArgs(request.TemplateParameters, request.Message);
            endpoint = $"{baseUrl}/api/send/shared/{Uri.EscapeDataString(token)}";
            payload = new
            {
                bodyId,
                to = receptors[0],
                args
            };
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                result.Message = "متن پیامک نمی‌تواند خالی باشد.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.SenderNumber))
            {
                result.Message = "شماره خط ارسال‌کننده برای ارسال ساده ملی‌پیامک الزامی است.";
                return result;
            }

            endpoint = $"{baseUrl}/api/send/simple/{Uri.EscapeDataString(token)}";
            payload = new
            {
                from = request.SenderNumber.Trim(),
                to = receptors[0],
                text = request.Message
            };
        }

        result.EndpointCalled = endpoint.Replace(Uri.EscapeDataString(token), "***");

        if (cfg.SandboxMode)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.StatusCode = 200;
            result.ReferenceId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            result.StatusText = "ارسال آزمایشی (Sandbox)";
            result.Message = $"ارسال شبیه‌سازی‌شده (Sandbox) از طریق کنسول جدید ملی‌پیامک با خط «{request.SenderNumber}» ثبت شد.";
            result.RawResponse = "{\"recId\":1000000002,\"status\":\"ارسال موفق بود (Sandbox)\"}";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(cfg.GetTimeoutSeconds());

            using var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            using var resp = await client.PostAsync(endpoint, content, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var recId = json?["recId"]?.Value<long?>() ?? 0;
            var statusMsg = json?["status"]?.Value<string>() ?? string.Empty;
            result.StatusCode = (int)resp.StatusCode;

            var okText = statusMsg.Contains("موفق", StringComparison.OrdinalIgnoreCase)
                || statusMsg.Equals("ok", StringComparison.OrdinalIgnoreCase);

            if (resp.IsSuccessStatusCode && (recId > 0 || okText))
            {
                result.Success = true;
                result.ReferenceId = recId;
                result.StatusText = string.IsNullOrWhiteSpace(statusMsg) ? "ارسال موفق بود" : statusMsg;
                result.Message = $"پیامک با موفقیت از طریق کنسول ملی‌پیامک ارسال شد (کد پیگیری: {recId}).";
            }
            else
            {
                result.Success = false;
                result.StatusText = statusMsg;
                result.Message = string.IsNullOrWhiteSpace(statusMsg)
                    ? $"خطا در ارسال از طریق کنسول ملی‌پیامک (HTTP {(int)resp.StatusCode})"
                    : $"خطای کنسول ملی‌پیامک: {statusMsg}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.StatusCode = 500;
            result.Message = $"خطا در ارتباط با کنسول ملی‌پیامک: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsCreditResult> GetCreditAsync(SmsProviderConfig config, CancellationToken cancellationToken = default)
    {
        var apiMode = config?.GetSetting("ApiMode", "ClassicRest") ?? "ClassicRest";
        var isConsole = apiMode.Equals("ConsoleApi", StringComparison.OrdinalIgnoreCase);
        var result = new SmsCreditResult { ProviderType = ProviderType, Unit = "پیامک" };

        if (config?.SandboxMode == true)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.Balance = 2_450m;
            result.Message = "اتصال در حالت آزمایشی (Sandbox) برقرار است. اعتبار شبیه‌سازی‌شده: 2,450 پیامک";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config?.GetTimeoutSeconds() ?? 15);

            if (isConsole)
            {
                var token = config.GetSetting("ApiToken");
                if (string.IsNullOrWhiteSpace(token))
                {
                    result.Message = "توکن کنسول ملی‌پیامک وارد نشده است.";
                    return result;
                }
                var baseUrl = config.GetSetting("BaseUrl", "https://console.melipayamak.com").TrimEnd('/');
                using var resp = await client.GetAsync($"{baseUrl}/api/receive/credit/{Uri.EscapeDataString(token)}", cancellationToken);
                var body = await resp.Content.ReadAsStringAsync(cancellationToken);
                result.RawResponse = body;
                var json = TryParseObject(body);
                var amount = json?["amount"]?.Value<decimal?>() ?? json?["credit"]?.Value<decimal?>() ?? json?["value"]?.Value<decimal?>();
                if (resp.IsSuccessStatusCode && amount.HasValue)
                {
                    result.Success = true;
                    result.Balance = amount;
                    result.Message = $"اتصال به کنسول ملی‌پیامک برقرار است. اعتبار باقیمانده: {amount.Value:N0} پیامک";
                }
                else
                {
                    result.Success = false;
                    result.Message = $"خطا در استعلام اعتبار کنسول ملی‌پیامک: {json?["status"]?.Value<string>() ?? $"HTTP {(int)resp.StatusCode}"}";
                }
            }
            else
            {
                var username = config.GetSetting("Username");
                var password = config.GetSetting("Password");
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    result.Message = "نام کاربری و رمز عبور ملی‌پیامک وارد نشده است.";
                    return result;
                }
                var baseUrl = config.GetSetting("BaseUrl", "https://rest.payamak-panel.com").TrimEnd('/');
                using var content = new StringContent(JsonConvert.SerializeObject(new { username, password }), Encoding.UTF8, "application/json");
                using var resp = await client.PostAsync($"{baseUrl}/api/SendSMS/GetCredit", content, cancellationToken);
                var body = await resp.Content.ReadAsStringAsync(cancellationToken);
                result.RawResponse = body;
                var json = TryParseObject(body);
                var retStatus = json?["RetStatus"]?.Value<int?>() ?? 0;
                var valStr = json?["Value"]?.ToString()?.Trim();
                if (resp.IsSuccessStatusCode && retStatus == 1 && decimal.TryParse(valStr, out var bal))
                {
                    result.Success = true;
                    result.Balance = bal;
                    result.Message = $"اتصال به ملی‌پیامک برقرار است. اعتبار باقیمانده: {bal:N0} پیامک";
                }
                else
                {
                    result.Success = false;
                    result.Message = $"خطا در استعلام اعتبار ملی‌پیامک (RetStatus={retStatus}): {json?["StrRetStatus"]?.Value<string>() ?? valStr}";
                }
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در اتصال به سرور ملی‌پیامک: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsDeliveryStatusResult> GetStatusAsync(SmsProviderConfig config, long referenceId, CancellationToken cancellationToken = default)
    {
        var result = new SmsDeliveryStatusResult();
        if (config == null || referenceId <= 0)
            return result;

        if (config.SandboxMode)
        {
            result.Success = true;
            result.StatusCode = 1;
            result.StatusText = "رسیده به گوشی (Sandbox)";
            return result;
        }

        var apiMode = config.GetSetting("ApiMode", "ClassicRest");
        if (apiMode.Equals("ConsoleApi", StringComparison.OrdinalIgnoreCase))
            return result;

        var username = config.GetSetting("Username");
        var password = config.GetSetting("Password");
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return result;

        try
        {
            var baseUrl = config.GetSetting("BaseUrl", "https://rest.payamak-panel.com").TrimEnd('/');
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.GetTimeoutSeconds());
            using var content = new StringContent(JsonConvert.SerializeObject(new { username, password, recID = referenceId }), Encoding.UTF8, "application/json");
            using var resp = await client.PostAsync($"{baseUrl}/api/SendSMS/GetDeliveries2", content, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;
            var json = TryParseObject(body);
            if (resp.IsSuccessStatusCode && json?["RetStatus"]?.Value<int?>() == 1 && int.TryParse(json?["Value"]?.ToString(), out var st))
            {
                result.Success = true;
                result.StatusCode = st;
                result.StatusText = st switch
                {
                    0 => "ارسال‌شده به مخابرات",
                    1 => "رسیده به گوشی",
                    2 => "نرسیده به گوشی",
                    3 => "خطای مخابراتی",
                    5 => "خطای نامشخص",
                    8 => "رسیده به مخابرات",
                    16 => "نرسیده به مخابرات",
                    35 => "لیست سیاه مخابرات",
                    _ => $"وضعیت {st}"
                };
            }
        }
        catch
        {
            result.Success = false;
        }

        return result;
    }

    private static List<string> ExtractOrderedArgs(List<KeyValuePair<string, string>> parameters, string fallbackMessage)
    {
        var args = new List<string>();
        if (parameters != null && parameters.Count > 0)
        {
            foreach (var kv in parameters)
            {
                if (!string.IsNullOrWhiteSpace(kv.Value))
                    args.Add(kv.Value.Trim());
            }
        }
        else if (!string.IsNullOrWhiteSpace(fallbackMessage))
        {
            foreach (var part in fallbackMessage.Split(new[] { ';', '؛' }, StringSplitOptions.RemoveEmptyEntries))
                args.Add(part.Trim());
        }
        return args;
    }

    private static JObject TryParseObject(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JObject.Parse(json); } catch { return null; }
    }

    private static string TranslateMelipayamakCode(long code) => code switch
    {
        0 => "نام کاربری یا رمز عبور اشتباه است",
        2 => "اعتبار حساب کاربری کافی نیست",
        3 => "محدودیت در ارسال روزانه",
        4 => "محدودیت در حجم ارسال",
        5 => "شماره فرستنده معتبر نیست",
        6 => "سامانه در حال بروزرسانی است",
        7 => "متن حاوی کلمه فیلترشده است",
        9 => "ارسال از خطوط عمومی از طریق وب‌سرویس امکان‌پذیر نیست",
        10 => "کاربر مورد نظر فعال نیست",
        11 => "ارسال نشده",
        12 => "مدارک کاربر کامل نیست",
        14 => "متن حاوی لینک غیرمجاز است",
        15 => "عدم درج عبارت لغو۱۱ در انتهای متن پیامک تبلیغاتی",
        16 => "شماره گیرنده یافت نشد",
        17 => "متن پیامک خالی است",
        35 => "مخاطب در لیست سیاه مخابرات است",
        -1 => "دسترسی به وب‌سرویس غیرفعال است",
        -2 => "محدودیت تعداد شماره گیرنده",
        -3 => "خط ارسالی در سیستم تعریف نشده است",
        -4 => "کد متن (bodyId) ارسالی صحیح نیست یا تأیید نشده",
        -5 => "متن ارسالی با متغیرهای تعریف‌شده در کد متن همخوانی ندارد",
        -6 => "خطای داخلی سرور ملی‌پیامک",
        -7 => "خطا در شماره خط ارسال‌کننده",
        -10 => "ارسال لینک در متن پیامک مجاز نیست",
        _ => "خطای نامشخص در ملی‌پیامک"
    };
}
