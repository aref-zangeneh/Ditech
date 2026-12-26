using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

/// <summary>
/// Official SMS.ir REST API v1 provider implementation:
/// - Auth Header: X-API-KEY
/// - Bulk/Simple: POST /v1/send/bulk   { lineNumber, messageText, mobiles[] }
/// - Verify/OTP:  POST /v1/send/verify { mobile, templateId, parameters[{ name, value }] }
/// - Credit:      GET  /v1/credit
/// - Status:      GET  /v1/send/{messageId}
/// </summary>
public class SmsIrSmsProvider : ISmsGatewayProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SmsIrSmsProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string ProviderType => SmsProviderTypes.SmsIr;

    public async Task<SmsSendResult> SendAsync(SmsSendRequest request, CancellationToken cancellationToken = default)
    {
        var cfg = request.Config ?? new SmsProviderConfig { ProviderType = ProviderType };
        var apiKey = cfg.GetSetting("ApiKey", request.Account?.Token ?? string.Empty);
        var baseUrl = cfg.GetSetting("BaseUrl", "https://api.sms.ir").TrimEnd('/');
        var receptors = (request.Receptors ?? new List<string>()).Where(r => !string.IsNullOrWhiteSpace(r)).ToList();

        var result = new SmsSendResult
        {
            ProviderType = ProviderType,
            ProviderDisplayName = cfg.DisplayName,
            SenderNumber = request.SenderNumber ?? string.Empty,
            Receptor = string.Join(",", receptors)
        };

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            result.Message = "کلید API سرویس SMS.ir (X-API-KEY) تنظیم نشده است.";
            return result;
        }

        if (receptors.Count == 0)
        {
            result.Message = "شماره گیرنده برای ارسال پیامک مشخص نشده است.";
            return result;
        }

        string endpoint;
        object payload;

        if (request.IsTemplateMode)
        {
            var rawTplId = !string.IsNullOrWhiteSpace(request.TemplateIdOrName)
                ? SmsProviderConfig.NormalizeDigits(request.TemplateIdOrName)
                : SmsProviderConfig.NormalizeDigits(cfg.GetSetting("DefaultTemplateId"));

            if (!int.TryParse(rawTplId, out var templateId) || templateId <= 0)
            {
                result.Message = "در ارسال سریع SMS.ir (verify)، شناسه عددی قالب (templateId) معتبر الزامی است.";
                return result;
            }

            var defaultParamName = cfg.GetSetting("DefaultParameterName", "Code");
            var paramList = new List<object>();
            if (request.TemplateParameters != null && request.TemplateParameters.Count > 0)
            {
                var idx = 1;
                foreach (var kv in request.TemplateParameters)
                {
                    if (string.IsNullOrWhiteSpace(kv.Value)) continue;
                    var pName = string.IsNullOrWhiteSpace(kv.Key)
                        ? (idx == 1 ? defaultParamName : $"Param{idx}")
                        : kv.Key.Trim();
                    paramList.Add(new { name = pName, value = kv.Value.Trim() });
                    idx++;
                }
            }
            else if (!string.IsNullOrWhiteSpace(request.Message))
            {
                paramList.Add(new { name = defaultParamName, value = request.Message.Trim() });
            }

            if (paramList.Count == 0)
            {
                result.Message = "در ارسال سریع SMS.ir حداقل یک پارامتر برای قالب باید ارسال شود.";
                return result;
            }

            endpoint = $"{baseUrl}/v1/send/verify";
            payload = new
            {
                mobile = receptors[0],
                templateId,
                parameters = paramList
            };
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                result.Message = "متن پیامک نمی‌تواند خالی باشد.";
                return result;
            }

            var cleanLine = SmsProviderConfig.NormalizeDigits(request.SenderNumber);
            if (!long.TryParse(cleanLine, out var lineNumber) || lineNumber <= 0)
            {
                result.Message = $"شماره خط ارسال‌کننده «{request.SenderNumber}» برای SMS.ir باید عددی معتبر باشد.";
                return result;
            }

            endpoint = $"{baseUrl}/v1/send/bulk";
            payload = new
            {
                lineNumber,
                messageText = request.Message,
                mobiles = receptors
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
            result.Message = $"ارسال شبیه‌سازی‌شده (Sandbox) از طریق SMS.ir با خط «{request.SenderNumber}» با موفقیت ثبت شد.";
            result.RawResponse = "{\"status\":1,\"message\":\"موفق (Sandbox)\"}";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(cfg.GetTimeoutSeconds());

            using var httpReq = new HttpRequestMessage(HttpMethod.Post, endpoint);
            httpReq.Headers.Add("X-API-KEY", apiKey);
            httpReq.Headers.Add("Accept", "application/json");
            httpReq.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            using var resp = await client.SendAsync(httpReq, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var apiStatus = json?["status"]?.Value<int?>() ?? (int)resp.StatusCode;
            var apiMsg = json?["message"]?.Value<string>() ?? string.Empty;
            result.StatusCode = apiStatus;

            if (resp.IsSuccessStatusCode && apiStatus == 1)
            {
                result.Success = true;
                var data = json?["data"];
                long refId = 0;
                if (data is JObject dObj)
                {
                    refId = dObj["messageId"]?.Value<long?>() ?? 0;
                    if (refId == 0 && dObj["messageIds"] is JArray idsArr && idsArr.Count > 0)
                        refId = idsArr[0]?.Value<long?>() ?? 0;
                    result.Cost = dObj["cost"]?.Value<decimal?>();
                }

                result.ReferenceId = refId;
                result.StatusText = string.IsNullOrWhiteSpace(apiMsg) ? "موفق" : apiMsg;
                result.Message = $"پیامک با موفقیت از طریق SMS.ir ارسال شد (کد پیگیری: {result.ReferenceId}).";
            }
            else
            {
                result.Success = false;
                result.StatusText = TranslateSmsIrCode(apiStatus);
                result.Message = string.IsNullOrWhiteSpace(apiMsg)
                    ? $"خطای SMS.ir (کد {apiStatus}): {result.StatusText}"
                    : $"خطای SMS.ir (کد {apiStatus}): {apiMsg}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.StatusCode = 500;
            result.Message = $"خطا در ارتباط با وب‌سرویس SMS.ir: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsCreditResult> GetCreditAsync(SmsProviderConfig config, CancellationToken cancellationToken = default)
    {
        var apiKey = config?.GetSetting("ApiKey") ?? string.Empty;
        var baseUrl = (config?.GetSetting("BaseUrl", "https://api.sms.ir") ?? "https://api.sms.ir").TrimEnd('/');

        var result = new SmsCreditResult { ProviderType = ProviderType, Unit = "پیامک / اعتبار" };
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            result.Message = "کلید API سرویس SMS.ir وارد نشده است.";
            return result;
        }

        if (config.SandboxMode)
        {
            result.Success = true;
            result.IsSandbox = true;
            result.Balance = 850.5m;
            result.Message = "اتصال در حالت آزمایشی (Sandbox) برقرار است. اعتبار شبیه‌سازی‌شده: 850.5 پیامک";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.GetTimeoutSeconds());

            using var httpReq = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/v1/credit");
            httpReq.Headers.Add("X-API-KEY", apiKey);
            httpReq.Headers.Add("Accept", "application/json");

            using var resp = await client.SendAsync(httpReq, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            var status = json?["status"]?.Value<int?>() ?? (int)resp.StatusCode;
            if (resp.IsSuccessStatusCode && status == 1)
            {
                var bal = json?["data"]?.Value<decimal?>();
                result.Success = true;
                result.Balance = bal;
                result.Message = bal.HasValue
                    ? $"اتصال به SMS.ir برقرار است. اعتبار باقیمانده: {bal.Value:N2}"
                    : "اتصال به SMS.ir با موفقیت تأیید شد.";
            }
            else
            {
                var msg = json?["message"]?.Value<string>();
                result.Success = false;
                result.Message = $"خطا در استعلام اعتبار SMS.ir (کد {status}): {(string.IsNullOrWhiteSpace(msg) ? TranslateSmsIrCode(status) : msg)}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در اتصال به سرور SMS.ir: {ex.Message}";
        }

        return result;
    }

    public async Task<SmsDeliveryStatusResult> GetStatusAsync(SmsProviderConfig config, long referenceId, CancellationToken cancellationToken = default)
    {
        var apiKey = config?.GetSetting("ApiKey") ?? string.Empty;
        var baseUrl = (config?.GetSetting("BaseUrl", "https://api.sms.ir") ?? "https://api.sms.ir").TrimEnd('/');
        var result = new SmsDeliveryStatusResult();

        if (string.IsNullOrWhiteSpace(apiKey) || referenceId <= 0)
            return result;

        if (config.SandboxMode)
        {
            result.Success = true;
            result.StatusCode = 1;
            result.StatusText = "رسیده به گوشی (Sandbox)";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.GetTimeoutSeconds());
            using var httpReq = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/v1/send/{referenceId}");
            httpReq.Headers.Add("X-API-KEY", apiKey);
            httpReq.Headers.Add("Accept", "application/json");

            using var resp = await client.SendAsync(httpReq, cancellationToken);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken);
            result.RawResponse = body;

            var json = TryParseObject(body);
            if (resp.IsSuccessStatusCode && json?["status"]?.Value<int?>() == 1)
            {
                var dState = json?["data"]?["deliveryState"]?.Value<int?>();
                result.Success = true;
                result.StatusCode = dState;
                result.StatusText = dState switch
                {
                    1 => "رسیده به گوشی",
                    2 => "نرسیده به گوشی",
                    3 => "رسیده به مخابرات",
                    4 => "نرسیده به مخابرات",
                    5 => "رسیده به اپراتور",
                    6 => "ناموفق",
                    7 => "لیست سیاه",
                    _ => "نامشخص"
                };
            }
        }
        catch
        {
            result.Success = false;
        }

        return result;
    }

    private static JObject TryParseObject(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JObject.Parse(json); } catch { return null; }
    }

    private static string TranslateSmsIrCode(int code) => code switch
    {
        1 => "موفق",
        0 => "خطای نامشخص سرور SMS.ir",
        10 => "کلید وب‌سرویس (X-API-KEY) معتبر نیست",
        11 => "کلید وب‌سرویس غیرفعال است",
        12 => "کلید وب‌سرویس محدود به IP دیگری است",
        13 => "حساب کاربری غیرفعال است",
        14 => "حساب کاربری در حالت تعلیق است",
        15 => "تعداد درخواست‌ها بیش از حد مجاز است",
        16 => "شماره خط ارسال‌کننده معتبر نیست",
        102 => "اعتبار حساب کاربری کافی نیست",
        103 => "درخواست فاقد متن مناسب است",
        104 => "شماره موبایل گیرنده معتبر نیست",
        105 => "تعداد موبایل‌ها بیش از حد مجاز (۱۰۰ شماره) است",
        113 => "قالب مورد نظر یافت نشد",
        114 => "پارامتر ارسال‌شده بیش از حد مجاز است",
        _ => "خطای وب‌سرویس SMS.ir"
    };
}
