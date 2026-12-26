using Application.Messages.Interfaces;
using Domain.Defaults;
using Domain.Entities.Configuration;
using Domain.Entities.Messages;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Settings.Messages;

namespace Application.Messages.Providers;

public class SmsProviderConfigService : ISmsProviderConfigService
{
    private readonly IRepository<Setting> _settingRepository;
    private readonly ISMSAccountService _smsAccountService;
    private readonly IStaticCacheManager _cacheManager;

    public SmsProviderConfigService(
        IRepository<Setting> settingRepository,
        ISMSAccountService smsAccountService,
        IStaticCacheManager cacheManager)
    {
        _settingRepository = settingRepository;
        _smsAccountService = smsAccountService;
        _cacheManager = cacheManager;
    }

    public async Task<SmsProviderConfig> GetConfigByAccountIdAsync(int smsAccountId)
    {
        if (smsAccountId <= 0)
            return null;

        var account = await _smsAccountService.GetSMSAccountByIdAsync(smsAccountId);
        if (account == null)
            return null;

        return await GetConfigAsync(account);
    }

    public async Task<SmsProviderConfig> GetConfigAsync(SMSAccount account)
    {
        if (account == null)
            return null;

        var key = SmsProviderConfig.GetSettingKey(account.Id).ToLowerInvariant();
        var setting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == key && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        var parsed = SmsProviderConfig.Deserialize(setting?.Value);
        if (parsed != null)
        {
            parsed.SmsAccountId = account.Id;
            if (string.IsNullOrWhiteSpace(parsed.DisplayName))
                parsed.DisplayName = account.OperatorName;

            if (parsed.SenderLines.Count == 0 && !string.IsNullOrWhiteSpace(account.SenderNumber))
            {
                parsed.SenderLines.Add(new SmsSenderLine
                {
                    Number = account.SenderNumber.Trim(),
                    Label = "خط پیش‌فرض",
                    LineType = SmsLineTypes.Service,
                    IsDefault = true,
                    IsActive = true
                });
            }

            parsed.EnsureConsistentDefaults();
            return parsed;
        }

        // Legacy fallback: build structured config from classic SMSAccount columns
        var inferredType = SmsProviderTypes.Normalize(account.OperatorName);
        var fallback = new SmsProviderConfig
        {
            SmsAccountId = account.Id,
            ProviderType = inferredType,
            DisplayName = string.IsNullOrWhiteSpace(account.OperatorName)
                ? SmsProviderTypes.GetPersianName(inferredType)
                : account.OperatorName,
            IsEnabled = true,
            SandboxMode = false,
            Settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["BaseUrl"] = SmsProviderSchemaRegistry.GetByType(inferredType).DefaultBaseUrl,
                ["TimeoutSeconds"] = "15"
            },
            SenderLines = new List<SmsSenderLine>()
        };

        if (!string.IsNullOrWhiteSpace(account.Token))
        {
            if (inferredType == SmsProviderTypes.Melipayamak)
            {
                fallback.Settings["ApiMode"] = "ConsoleApi";
                fallback.Settings["ApiToken"] = account.Token;
            }
            else
            {
                fallback.Settings["ApiKey"] = account.Token;
            }
        }

        if (!string.IsNullOrWhiteSpace(account.SenderNumber))
        {
            fallback.SenderLines.Add(new SmsSenderLine
            {
                Number = account.SenderNumber.Trim(),
                Label = "خط پیش‌فرض",
                LineType = SmsLineTypes.Service,
                IsDefault = true,
                IsActive = true
            });
        }

        fallback.EnsureConsistentDefaults();
        return fallback;
    }

    public async Task SaveConfigAsync(SMSAccount account, SmsProviderConfig config)
    {
        if (account == null)
            throw new ArgumentNullException(nameof(account));
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        config.SmsAccountId = account.Id;
        config.EnsureConsistentDefaults();

        var key = SmsProviderConfig.GetSettingKey(account.Id).ToLowerInvariant();
        var json = SmsProviderConfig.Serialize(config);

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == key && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = key,
                Value = json,
                StoreId = 0,
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);
        }
        else
        {
            existing.Value = json;
            existing.UpdatedOnUtc = DateTime.UtcNow;
            await _settingRepository.UpdateAsync(existing, publishEvent: false);
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Setting>.Prefix);
    }

    public async Task DeleteConfigAsync(int smsAccountId)
    {
        if (smsAccountId <= 0)
            return;

        var key = SmsProviderConfig.GetSettingKey(smsAccountId).ToLowerInvariant();
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == key && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing != null)
        {
            await _settingRepository.DeleteAsync(existing, publishEvent: false);
            await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Setting>.Prefix);
        }
    }

    public async Task<string> GetTemplateSenderLineAsync(int smsTemplateId)
    {
        if (smsTemplateId <= 0)
            return string.Empty;

        var key = SmsProviderConfig.GetTemplateSenderLineKey(smsTemplateId).ToLowerInvariant();
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == key && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return (existing?.Value ?? string.Empty).Trim();
    }

    public async Task SaveTemplateSenderLineAsync(int smsTemplateId, string senderLineNumber)
    {
        if (smsTemplateId <= 0)
            return;

        var key = SmsProviderConfig.GetTemplateSenderLineKey(smsTemplateId).ToLowerInvariant();
        var val = SmsProviderConfig.NormalizeDigits(senderLineNumber);

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == key && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (string.IsNullOrWhiteSpace(val))
        {
            if (existing != null)
                await _settingRepository.DeleteAsync(existing, publishEvent: false);
        }
        else if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = key,
                Value = val,
                StoreId = 0,
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);
        }
        else
        {
            existing.Value = val;
            existing.UpdatedOnUtc = DateTime.UtcNow;
            await _settingRepository.UpdateAsync(existing, publishEvent: false);
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Setting>.Prefix);
    }
}
