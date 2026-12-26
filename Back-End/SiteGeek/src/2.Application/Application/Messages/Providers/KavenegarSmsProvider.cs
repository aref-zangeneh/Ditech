using System.Net.Http;
using Newtonsoft.Json.Linq;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

/// <summary>
/// Official Kavenegar REST API provider implementation:
/// - Simple SMS:   POST /v1/{API-KEY}/sms/send.json
/// - Verify/OTP:   POST /v1/{API-KEY}/verify/lookup.json
/// - Account Info: GET  /v1/{API-KEY}/account/info.json
/// - Status Check: GET  /v1/{API-KEY}/sms/status.json?messageid={id}
/// </summary>
public class KavenegarSmsProvider : ISmsGatewayProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public KavenegarSmsProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string ProviderType => SmsProviderTypes.Kavenegar;

    public async Task<SmsSendResult> SendAsync(SmsSendRequest request, CancellationToken cancellationToken = default)
    {
        var cfg = request.Config ?? new SmsProviderConfig { ProviderType = ProviderType };
        var apiKey = cfg.GetSetting("ApiKey", request.Account?.Token ?? string.Empty);
        var baseUrl = cfg.GetSetting("BaseUrl", "https://api.kavenegar.com").TrimEnd('/');
        var receptors = (request.Receptors ?? new List<string>()).Where(r => !string.IsNullOrWhiteSpace(r)).ToList();
        var receptorCsv = string.Join(",", receptors);

        var result = new SmsSendResult
        {
            ProviderType = ProviderType,
            ProviderDisplayName = cfg.DisplayName,
            SenderNumber = request.SenderNumber ?? string.Empty,
            Receptor = receptorCsv
        };

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            result.Message = "کلید API کاوه‌نگار (ApiKey) تنظیم نشده است.";
            return result;
        }

        if (receptors.Count == 0)
        {
            result.Message = "شماره گیرنده برای ارسال پیامک مشخص نشده است.";
            return result;
        }

        string endpoint;
        var formFields = new List<KeyValuePair<string, string>>();

        if (request.IsTemplateMode)
        {
            var templateName = !string.IsNullOrWhiteSpace(request.TemplateIdOrName)
                ? request.TemplateIdOrName.Trim()
                : cfg.GetSetting("DefaultVerifyTemplate");

            if (string.IsNullOrWhiteSpace(templateName))
            {
                result.Message = "برای ارسال الگویی کاوه‌نگار (verify/lookup)، نام الگو (template) الزامی است.";
                return result;
            }

            var pValues = ExtractKavenegarTokens(request.TemplateParameters, request.Message);
            if (!pValues.ContainsKey("token") || string.IsNullOrWhiteSpace(pValues["token"]))
            {
                result.Message = "در ارسال الگویی کاوه‌نگار، حداقل مقدار پارامتر اول (token) الزامی است.";
                return result;
            }

            endpoint = $"{baseUrl}/v1/{Uri.EscapeDataString(apiKey)}/verify/lookup.json";
            formFields.Add(new("receptor", receptors[0]));
            formFields.Add(new("template", templateName));
            foreach (var kv in pValues)
                formFields.Add(new(kv.Key, kv.Value));

            var deliveryType = cfg.GetSetting("VerifyDeliveryType", "sms");
            if (!string.IsNullOrWhiteSpace(deliveryType))
                formFields.Add(new("type", deliveryType));
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                result.Message = "متن پیامک نمی‌تواند خالی باشد.";
                return result;
            }

            endpoint = $"{baseUrl}/v1/{Uri.EscapeDataString(apiKey)}/sms/send.json";
            formFields.Add(new("receptor", receptorCsv));
            formFields.Add(new("message", request.Message));
            if (!string.IsNullOrWhiteSpace(request.SenderNumber))
                formFields.Add(new("sender", request.SenderNumber.Trim()));
            if (!string.IsNullOrWhiteSpace(request.LocalId))
                formFields.Add(new("localid", request.LocalId.Trim()));
        }

        result.EndpointCalled = MaskSecretInUrl(endpoint, apiKey);

        if (cfg.SandboxMode)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.StatusCode = 200;
            result.ReferenceId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            result.StatusText = "ارسال آزمایشی (Sandbox)";
            result.Message = $"ارسال شبیه‌سازی‌شده (Sandbox) از طریق کاوه‌نگار با خط «{request.SenderNumber}» با موفقیت ثبت شد.";
            result.RawResponse = "{\"return\":{\"status\":200,\"message\":\"تایید شد (Sandbox)\"}}";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(cfg.GetTimeoutSeconds());

            using var content = new FormUrlEncodedContent(formFields);
            using var resp = await client.PostAsync(endpoint, content, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var returnStatus = json?["return"]?["status"]?.Value<int?>() ?? (int)resp.StatusCode;
            var returnMessage = json?["return"]?["message"]?.Value<string>() ?? string.Empty;

            result.StatusCode = returnStatus;

            if (resp.IsSuccessStatusCode && returnStatus == 200)
            {
                var entry = ExtractFirstEntry(json?["entries"]);
                result.Success = true;
                result.ReferenceId = entry?["messageid"]?.Value<long?>() ?? 0;
                result.StatusText = entry?["statustext"]?.Value<string>() ?? "تایید شد";
                result.Cost = entry?["cost"]?.Value<decimal?>();
                result.Message = $"پیامک با موفقیت از طریق کاوه‌نگار ارسال شد (کد پیگیری: {result.ReferenceId}).";
            }
            else
            {
                result.Success = false;
                result.StatusText = TranslateKavenegarCode(returnStatus);
                result.Message = string.IsNullOrWhiteSpace(returnMessage)
                    ? $"خطای کاوه‌نگار (کد {returnStatus}): {result.StatusText}"
                    : $"خطای کاوه‌نگار (کد {returnStatus}): {returnMessage}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.StatusCode = 500;
            result.Message = $"خطا در ارتباط با وب‌سرویس کاوه‌نگار: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsCreditResult> GetCreditAsync(SmsProviderConfig config, CancellationToken cancellationToken = default)
    {
        var apiKey = config?.GetSetting("ApiKey") ?? string.Empty;
        var baseUrl = (config?.GetSetting("BaseUrl", "https://api.kavenegar.com") ?? "https://api.kavenegar.com").TrimEnd('/');

        var result = new SmsCreditResult { ProviderType = ProviderType, Unit = "ریال" };
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            result.Message = "کلید API کاوه‌نگار وارد نشده است.";
            return result;
        }

        if (config.SandboxMode)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.Balance = 1_500_000m;
            result.Message = "اتصال در حالت آزمایشی (Sandbox) برقرار است. اعتبار شبیه‌سازی‌شده: 1,500,000 ریال";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.GetTimeoutSeconds());
            var url = $"{baseUrl}/v1/{Uri.EscapeDataString(apiKey)}/account/info.json";
            using var resp = await client.GetAsync(url, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var status = json?["return"]?["status"]?.Value<int?>() ?? (int)resp.StatusCode;
            if (resp.IsSuccessStatusCode && status == 200)
            {
                var credit = json?["entries"]?["remaincredit"]?.Value<decimal?>();
                var accountType = json?["entries"]?["type"]?.Value<string>() ?? string.Empty;
                result.Success = true;
                result.Balance = credit;
                result.Message = credit.HasValue
                    ? $"اتصال به کاوه‌نگار برقرار است. اعتبار باقیمانده: {credit.Value:N0} ریال" + (string.IsNullOrWhiteSpace(accountType) ? "" : $" ({accountType})")
                    : "اتصال به کاوه‌نگار با موفقیت تأیید شد.";
            }
            else
            {
                var msg = json?["return"]?["message"]?.Value<string>();
                result.Success = false;
                result.Message = $"خطا در استعلام اعتبار کاوه‌نگار (کد {status}): {(string.IsNullOrWhiteSpace(msg) ? TranslateKavenegarCode(status) : msg)}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در اتصال به سرور کاوه‌نگار: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsDeliveryStatusResult> GetStatusAsync(SmsProviderConfig config, long referenceId, CancellationToken cancellationToken = default)
    {
        var apiKey = config?.GetSetting("ApiKey") ?? string.Empty;
        var baseUrl = (config?.GetSetting("BaseUrl", "https://api.kavenegar.com") ?? "https://api.kavenegar.com").TrimEnd('/');
        var result = new SmsDeliveryStatusResult();

        if (string.IsNullOrWhiteSpace(apiKey) || referenceId <= 0)
            return result;

        if (config.SandboxMode)
        {
            result.Success = true;
            result.StatusCode = 10;
            result.StatusText = "تحویل به گیرنده (Sandbox)";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.GetTimeoutSeconds());
            var url = $"{baseUrl}/v1/{Uri.EscapeDataString(apiKey)}/sms/status.json?messageid={referenceId}";
            using var resp = await client.GetAsync(url, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            if (resp.IsSuccessStatusCode && json?["return"]?["status"]?.Value<int?>() == 200)
            {
                var entry = ExtractFirstEntry(json["entries"]);
                result.Success = true;
                result.StatusCode = entry?["status"]?.Value<int?>();
                result.StatusText = entry?["statustext"]?.Value<string>() ?? string.Empty;
            }
        }
        catch
        {
            result.Success = false;
        }

        return result;
    }

    private static Dictionary<string, string> ExtractKavenegarTokens(List<KeyValuePair<string, string>> parameters, string fallbackMessage)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var allowedKeys = new[] { "token", "token2", "token3", "token10", "token20" };

        if (parameters != null && parameters.Count > 0)
        {
            var autoIdx = 0;
            foreach (var kv in parameters)
            {
                if (string.IsNullOrWhiteSpace(kv.Value))
                    continue;

                if (!string.IsNullOrWhiteSpace(kv.Key) && allowedKeys.Contains(kv.Key.Trim(), StringComparer.OrdinalIgnoreCase))
                {
                    map[kv.Key.Trim().ToLowerInvariant()] = kv.Value.Trim();
                }
                else if (autoIdx < allowedKeys.Length)
                {
                    while (autoIdx < allowedKeys.Length && map.ContainsKey(allowedKeys[autoIdx]))
                        autoIdx++;
                    if (autoIdx < allowedKeys.Length)
                        map[allowedKeys[autoIdx++]] = kv.Value.Trim();
                }
            }
        }

        if (map.Count == 0 && !string.IsNullOrWhiteSpace(fallbackMessage))
            map["token"] = fallbackMessage.Trim();

        return map;
    }

    private static JObject TryParseObject(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JObject.Parse(json); } catch { return null; }
    }

    private static JObject ExtractFirstEntry(JToken entries)
    {
        if (entries is JArray arr && arr.Count > 0) return arr[0] as JObject;
        if (entries is JObject obj) return obj;
        return null;
    }

    private static string MaskSecretInUrl(string url, string secret)
        => string.IsNullOrWhiteSpace(secret) ? url : url.Replace(Uri.EscapeDataString(secret), "***");

    private static string TranslateKavenegarCode(int code) => code switch
    {
        200 => "تایید شد",
        400 => "پارامترهای ارسالی ناقص است",
        401 => "حساب کاربری غیرفعال است",
        402 => "عملیات ناموفق بود",
        403 => "کد شناسائی API-Key معتبر نمی‌باشد",
        404 => "متد نامشخص است",
        407 => "دسترسی به اطلاعات مورد نظر مجاز نیست",
        409 => "سرور قادر به پاسخگویی نیست",
        411 => "دریافت‌کننده نامعتبر است",
        412 => "فرستنده (شماره خط) نامعتبر است",
        413 => "پیام خالی است و یا طول پیام بیش از حد مجاز است",
        414 => "تعداد رکوردها بیش از حد مجاز است",
        415 => "اندیس شروع بزرگ‌تر از کل تعداد شماره است",
        416 => "IP سرویس‌دهنده با تنظیمات امنیتی مطابقت ندارد",
        417 => "تاریخ ارسال اشتباه است",
        418 => "اعتبار حساب کاربری کافی نیست",
        422 => "داده‌ها به دلیل وجود کاراکتر نامناسب قابل پردازش نیست",
        424 => "الگوی مورد نظر پیدا نشد",
        426 => "استفاده از این متد نیازمند سرویس پیشرفته است",
        431 => "ساختار کد صحیح نبود",
        432 => "پارامتر کد در متن پیام پیدا نشد",
        _ => "خطای سرویس پیامکی"
    };
}
