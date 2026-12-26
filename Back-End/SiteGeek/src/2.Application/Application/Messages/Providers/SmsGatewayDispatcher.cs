using Application.Logging;
using Application.Messages.Interfaces;
using Domain.Entities.Logging.Enums;
using Domain.Entities.Messages;
using Domain.Entities.Messages.Enums;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

public class SmsGatewayDispatcher : ISmsGatewayDispatcher
{
    private readonly IEnumerable<ISmsGatewayProvider> _providers;
    private readonly ISMSAccountService _smsAccountService;
    private readonly ISmsProviderConfigService _configService;
    private readonly IQueuedSMSService _queuedSmsService;
    private readonly ILogger _logger;

    public SmsGatewayDispatcher(
        IEnumerable<ISmsGatewayProvider> providers,
        ISMSAccountService smsAccountService,
        ISmsProviderConfigService configService,
        IQueuedSMSService queuedSmsService,
        ILogger logger)
    {
        _providers = providers;
        _smsAccountService = smsAccountService;
        _configService = configService;
        _queuedSmsService = queuedSmsService;
        _logger = logger;
    }

    public string NormalizeIranMobile(string rawPhone)
    {
        var digits = SmsProviderConfig.NormalizeDigits(rawPhone);
        if (string.IsNullOrWhiteSpace(digits))
            return string.Empty;

        // Strip spaces, hyphens, parentheses
        var clean = new string(digits.Where(c => char.IsDigit(c) || c == '+').ToArray());
        if (clean.StartsWith("+98"))
            clean = "0" + clean[3..];
        else if (clean.StartsWith("0098"))
            clean = "0" + clean[4..];
        else if (clean.StartsWith("98") && clean.Length == 12)
            clean = "0" + clean[2..];
        else if (clean.StartsWith("9") && clean.Length == 10)
            clean = "0" + clean;

        return clean;
    }

    public bool IsValidIranMobile(string phone)
    {
        var norm = NormalizeIranMobile(phone);
        return norm.Length == 11 && norm.StartsWith("09") && norm.All(char.IsDigit);
    }

    public async Task<SmsSendResult> SendAsync(
        int smsAccountId,
        string senderLineNumber,
        string receptor,
        string message,
        bool isTemplateMode = false,
        string templateIdOrName = null,
        List<KeyValuePair<string, string>> templateParameters = null,
        QueuedSMS queuedSms = null,
        bool recordInQueueIfNotProvided = false,
        CancellationToken cancellationToken = default)
    {
        var account = smsAccountId > 0
            ? await _smsAccountService.GetSMSAccountByIdAsync(smsAccountId)
            : await _smsAccountService.GetIsDefaultSMSAccount();

        if (account == null)
        {
            return new SmsSendResult
            {
                Success = false,
                Receptor = receptor ?? string.Empty,
                Message = "هیچ حساب پیامکی فعالی در سیستم یافت نشد. لطفاً ابتدا از بخش «حساب‌های پیامکی» یک ارائه‌دهنده تعریف کنید."
            };
        }

        return await DispatchInternalAsync(
            account,
            senderLineNumber,
            receptor,
            message,
            isTemplateMode,
            templateIdOrName,
            templateParameters,
            queuedSms,
            recordInQueueIfNotProvided,
            cancellationToken);
    }

    public async Task<SmsSendResult> SendDirectAsync(
        SMSAccount account,
        string senderLineNumber,
        string receptor,
        string message,
        QueuedSMS queuedSms = null,
        CancellationToken cancellationToken = default)
    {
        if (account == null)
            account = await _smsAccountService.GetIsDefaultSMSAccount();

        if (account == null)
        {
            return new SmsSendResult
            {
                Success = false,
                Receptor = receptor ?? string.Empty,
                Message = "حساب پیامکی معتبر یافت نشد."
            };
        }

        return await DispatchInternalAsync(
            account,
            senderLineNumber,
            receptor,
            message,
            isTemplateMode: false,
            templateIdOrName: null,
            templateParameters: null,
            queuedSms: queuedSms,
            recordInQueueIfNotProvided: false,
            cancellationToken: cancellationToken);
    }

    private async Task<SmsSendResult> DispatchInternalAsync(
        SMSAccount account,
        string senderLineNumber,
        string receptor,
        string message,
        bool isTemplateMode,
        string templateIdOrName,
        List<KeyValuePair<string, string>> templateParameters,
        QueuedSMS queuedSms,
        bool recordInQueueIfNotProvided,
        CancellationToken cancellationToken)
    {
        var config = await _configService.GetConfigAsync(account);
        if (config == null)
        {
            return new SmsSendResult
            {
                Success = false,
                Receptor = receptor ?? string.Empty,
                Message = "تنظیمات ارائه‌دهنده پیامک بارگذاری نشد."
            };
        }

        if (!config.IsEnabled)
        {
            return new SmsSendResult
            {
                Success = false,
                ProviderType = config.ProviderType,
                ProviderDisplayName = config.DisplayName,
                Receptor = receptor ?? string.Empty,
                Message = $"سرویس پیامکی «{config.DisplayName}» در حال حاضر غیرفعال است."
            };
        }

        var normalizedMobile = NormalizeIranMobile(receptor);
        if (!IsValidIranMobile(normalizedMobile))
        {
            return new SmsSendResult
            {
                Success = false,
                ProviderType = config.ProviderType,
                ProviderDisplayName = config.DisplayName,
                Receptor = receptor ?? string.Empty,
                Message = $"شماره موبایل «{receptor}» معتبر نیست (فرمت صحیح: 09123456789)."
            };
        }

        // If a specific line was requested, validate it belongs to the account (or is active) if configured lines exist
        var effectiveSender = config.ResolveSenderNumber(senderLineNumber, account.SenderNumber);
        if (!string.IsNullOrWhiteSpace(senderLineNumber) && config.SenderLines.Count > 0)
        {
            var reqNorm = SmsProviderConfig.NormalizeDigits(senderLineNumber);
            var matchedLine = config.SenderLines.FirstOrDefault(l =>
                SmsProviderConfig.NormalizeDigits(l.Number).Equals(reqNorm, StringComparison.OrdinalIgnoreCase));
            if (matchedLine != null && !matchedLine.IsActive)
            {
                return new SmsSendResult
                {
                    Success = false,
                    ProviderType = config.ProviderType,
                    ProviderDisplayName = config.DisplayName,
                    SenderNumber = reqNorm,
                    Receptor = normalizedMobile,
                    Message = $"شماره خط «{reqNorm}» در تنظیمات سرویس «{config.DisplayName}» غیرفعال شده است."
                };
            }
        }

        var provider = ResolveProvider(config.ProviderType);
        if (provider == null)
        {
            return new SmsSendResult
            {
                Success = false,
                ProviderType = config.ProviderType,
                ProviderDisplayName = config.DisplayName,
                Receptor = normalizedMobile,
                Message = $"درایور ارائه‌دهنده پیامک «{config.ProviderType}» ثبت نشده است."
            };
        }

        var sendRequest = new SmsSendRequest
        {
            Account = account,
            Config = config,
            SenderNumber = effectiveSender,
            Receptors = new List<string> { normalizedMobile },
            Message = message ?? string.Empty,
            IsTemplateMode = isTemplateMode,
            TemplateIdOrName = templateIdOrName ?? string.Empty,
            TemplateParameters = templateParameters ?? new List<KeyValuePair<string, string>>(),
            LocalId = queuedSms != null && queuedSms.Id > 0 ? queuedSms.Id.ToString() : string.Empty
        };

        var result = await provider.SendAsync(sendRequest, cancellationToken);
        result.ProviderDisplayName = string.IsNullOrWhiteSpace(config.DisplayName) ? account.OperatorName : config.DisplayName;
        result.SenderNumber = effectiveSender;
        result.Receptor = normalizedMobile;

        // Audit/update QueuedSMS
        if (queuedSms != null)
        {
            queuedSms.SMSAccountId = account.Id;
            if (!string.IsNullOrWhiteSpace(effectiveSender))
                queuedSms.From = effectiveSender;
            queuedSms.SentTries++;
            queuedSms.ReferenceId = result.ReferenceId;
            queuedSms.StatusId = result.StatusCode;
            if (result.Success)
                queuedSms.SentOnUtc = DateTime.UtcNow;
            await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
        }
        else if (recordInQueueIfNotProvided)
        {
            var bodySummary = isTemplateMode
                ? $"[الگو: {templateIdOrName}] " + string.Join(" | ", (templateParameters ?? new()).Select(kv => string.IsNullOrWhiteSpace(kv.Key) ? kv.Value : $"{kv.Key}={kv.Value}"))
                : (message ?? string.Empty);

            await _queuedSmsService.InsertQueuedSMSAsync(new QueuedSMS
            {
                Priority = QueuedEmailPriority.High,
                From = string.IsNullOrWhiteSpace(effectiveSender) ? account.OperatorName : effectiveSender,
                To = normalizedMobile,
                Body = bodySummary.Trim(),
                SMSAccountId = account.Id,
                SentTries = 1,
                SentOnUtc = result.Success ? DateTime.UtcNow : null,
                ReferenceId = result.ReferenceId,
                StatusId = result.StatusCode,
                CreatedOnUtc = DateTime.UtcNow
            });
        }

        if (!result.Success)
        {
            await _logger.InsertLogAsync(
                LogLevel.Warning,
                $"SMS send failed ({config.ProviderType} / line={effectiveSender} -> {normalizedMobile})",
                $"{result.Message}\nRaw: {result.RawResponse}");
        }

        return result;
    }

    public async Task<SmsCreditResult> CheckCreditAsync(int smsAccountId, CancellationToken cancellationToken = default)
    {
        var account = await _smsAccountService.GetSMSAccountByIdAsync(smsAccountId);
        if (account == null)
        {
            return new SmsCreditResult
            {
                Success = false,
                Message = "حساب پیامکی مورد نظر یافت نشد."
            };
        }

        var config = await _configService.GetConfigAsync(account);
        var provider = ResolveProvider(config.ProviderType);
        if (provider == null)
        {
            return new SmsCreditResult
            {
                Success = false,
                ProviderType = config.ProviderType,
                Message = $"درایور ارائه‌دهنده «{config.ProviderType}» ثبت نشده است."
            };
        }

        return await provider.GetCreditAsync(config, cancellationToken);
    }

    public async Task<SmsDeliveryStatusResult> GetDeliveryStatusAsync(QueuedSMS queuedSms, CancellationToken cancellationToken = default)
    {
        if (queuedSms == null || queuedSms.ReferenceId <= 0)
            return new SmsDeliveryStatusResult { Success = false };

        var account = await _smsAccountService.GetSMSAccountByIdAsync(queuedSms.SMSAccountId);
        if (account == null)
            return new SmsDeliveryStatusResult { Success = false };

        var config = await _configService.GetConfigAsync(account);
        var provider = ResolveProvider(config.ProviderType);
        if (provider == null)
            return new SmsDeliveryStatusResult { Success = false };

        return await provider.GetStatusAsync(config, queuedSms.ReferenceId, cancellationToken);
    }

    private ISmsGatewayProvider ResolveProvider(string providerType)
    {
        var norm = SmsProviderTypes.Normalize(providerType);
        return _providers.FirstOrDefault(p => p.ProviderType.Equals(norm, StringComparison.OrdinalIgnoreCase));
    }
}
