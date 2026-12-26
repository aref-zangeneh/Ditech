using Domain.Entities.Messages;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

public class SmsSendRequest
{
    public SMSAccount Account { get; set; }
    public SmsProviderConfig Config { get; set; }
    public string SenderNumber { get; set; } = string.Empty;
    public List<string> Receptors { get; set; } = new();
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// When true, sends via provider's fast pattern/OTP/verify endpoint instead of plain text SMS.
    /// </summary>
    public bool IsTemplateMode { get; set; }
    public string TemplateIdOrName { get; set; } = string.Empty;
    public List<KeyValuePair<string, string>> TemplateParameters { get; set; } = new();
    public string LocalId { get; set; } = string.Empty;
}

public class SmsSendResult
{
    public bool Success { get; set; }
    public string ProviderType { get; set; } = string.Empty;
    public string ProviderDisplayName { get; set; } = string.Empty;
    public string SenderNumber { get; set; } = string.Empty;
    public string Receptor { get; set; } = string.Empty;
    public long ReferenceId { get; set; }
    public int StatusCode { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string EndpointCalled { get; set; } = string.Empty;
    public decimal? Cost { get; set; }
    public bool IsSandbox { get; set; }
    public string RawResponse { get; set; } = string.Empty;
}

public class SmsCreditResult
{
    public bool Success { get; set; }
    public string ProviderType { get; set; } = string.Empty;
    public decimal? Balance { get; set; }
    public string Unit { get; set; } = "ریال";
    public string Message { get; set; } = string.Empty;
    public bool IsSandbox { get; set; }
    public string RawResponse { get; set; } = string.Empty;
}

public class SmsDeliveryStatusResult
{
    public bool Success { get; set; }
    public int? StatusCode { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string RawResponse { get; set; } = string.Empty;
}

public interface ISmsGatewayProvider
{
    string ProviderType { get; }
    Task<SmsSendResult> SendAsync(SmsSendRequest request, CancellationToken cancellationToken = default);
    Task<SmsCreditResult> GetCreditAsync(SmsProviderConfig config, CancellationToken cancellationToken = default);
    Task<SmsDeliveryStatusResult> GetStatusAsync(SmsProviderConfig config, long referenceId, CancellationToken cancellationToken = default);
}

public interface ISmsProviderConfigService
{
    Task<SmsProviderConfig> GetConfigAsync(SMSAccount account);
    Task<SmsProviderConfig> GetConfigByAccountIdAsync(int smsAccountId);
    Task SaveConfigAsync(SMSAccount account, SmsProviderConfig config);
    Task DeleteConfigAsync(int smsAccountId);

    Task<string> GetTemplateSenderLineAsync(int smsTemplateId);
    Task SaveTemplateSenderLineAsync(int smsTemplateId, string senderLineNumber);
}

public interface ISmsGatewayDispatcher
{
    Task<SmsSendResult> SendAsync(
        int smsAccountId,
        string senderLineNumber,
        string receptor,
        string message,
        bool isTemplateMode = false,
        string templateIdOrName = null,
        List<KeyValuePair<string, string>> templateParameters = null,
        QueuedSMS queuedSms = null,
        bool recordInQueueIfNotProvided = false,
        CancellationToken cancellationToken = default);

    Task<SmsSendResult> SendDirectAsync(
        SMSAccount account,
        string senderLineNumber,
        string receptor,
        string message,
        QueuedSMS queuedSms = null,
        CancellationToken cancellationToken = default);

    Task<SmsCreditResult> CheckCreditAsync(int smsAccountId, CancellationToken cancellationToken = default);
    Task<SmsDeliveryStatusResult> GetDeliveryStatusAsync(QueuedSMS queuedSms, CancellationToken cancellationToken = default);
    string NormalizeIranMobile(string rawPhone);
    bool IsValidIranMobile(string phone);
}
