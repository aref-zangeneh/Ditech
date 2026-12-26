using Application.Configuration;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Domain.Defaults;
using Domain.Entities.Messages;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;

namespace Application.Messages;

public class SMSAccountService : ISMSAccountService
{
    private readonly IRepository<SMSAccount> _smsAccountRepository;
    private readonly IStaticCacheManager _staticCacheManager;
    private readonly INotificationService _notificationService;
    private readonly ILocalizationService _localizationService;
    private readonly ISettingService _settingService;
    public SMSAccountService(IRepository<SMSAccount> smsAccountRepository,
        IStaticCacheManager staticCacheManager, INotificationService notificationService,
        ILocalizationService localizationService, ISettingService settingService)
    {
        _smsAccountRepository = smsAccountRepository;
        _staticCacheManager = staticCacheManager;
        _notificationService = notificationService;
        _localizationService = localizationService;
        _settingService = settingService;
    }
    public async Task<Tuple<bool, string>> DeleteSMSAccountAsync(SMSAccount smsAccount)
    {

        if (smsAccount == null)
            throw new ArgumentNullException(nameof(smsAccount));

        if ((await GetAllSMSAccountsAsync()).Count == 1)
        {
            return new Tuple<bool, string>(false, "Admin.Configuration.SMSAccounts.AtLeastOneAccountIsRequired");
        }


        if ((await GetSMSAccountByIdAsync(smsAccount.Id)).IsDefault)
        {
            return new Tuple<bool, string>(false, "Admin.Configuration.SMSAccounts.ThisAccountIsInUse");
        }

        await _smsAccountRepository.DeleteAsync(smsAccount);
        await ClearCacheAsync();
        return new Tuple<bool, string>(true, "Admin.Configuration.SMSAccounts.Deleted");
    }

    public async Task<IList<SMSAccount>> GetAllSMSAccountsAsync()
    {
        var smsAccounts = await _smsAccountRepository.GetAllAsync(query =>
        {
            return from ea in query
                   orderby ea.Id
                   select ea;
        }, cache => default);

        return smsAccounts;
    }

    public async Task<SMSAccount> GetIsDefaultSMSAccount()
    {
        var defaultId = await _settingService
            .GetSettingByKeyAsync<int>("smsaccountsettings.defaultsmsaccountid");

        if (defaultId > 0)
        {
            var bySetting = await GetSMSAccountByIdAsync(defaultId);
            if (bySetting != null)
                return bySetting;
        }

        var all = await GetAllSMSAccountsAsync();
        return all.FirstOrDefault(s => s.IsDefault) ?? all.FirstOrDefault();
    }

    public async Task<SMSAccount> GetSMSAccountByIdAsync(int smsAccountId)
    {
        return await _smsAccountRepository.GetByIdAsync(smsAccountId, cache => default);
    }

    public virtual async Task InsertSMSAccountAsync(SMSAccount smsAccount)
    {
        if (smsAccount == null)
            throw new ArgumentNullException(nameof(smsAccount));

        smsAccount.SenderNumber = CommonHelper.EnsureNotNull(smsAccount.SenderNumber);
        smsAccount.Token = CommonHelper.EnsureNotNull(smsAccount.Token);
        smsAccount.OperatorName = CommonHelper.EnsureNotNull(smsAccount.OperatorName);
        smsAccount.IsDefault = smsAccount.IsDefault;
        await ClearCacheAsync();
        await _smsAccountRepository.InsertAsync(smsAccount);
    }

    public virtual async Task UpdateSMSAccountAsync(SMSAccount smsAccount)
    {
        if (smsAccount == null)
            throw new ArgumentNullException(nameof(smsAccount));

        smsAccount.SenderNumber = CommonHelper.EnsureNotNull(smsAccount.SenderNumber);
        smsAccount.Token = CommonHelper.EnsureNotNull(smsAccount.Token);
        smsAccount.OperatorName = CommonHelper.EnsureNotNull(smsAccount.OperatorName);
        smsAccount.IsDefault = smsAccount.IsDefault;
        await _smsAccountRepository.UpdateAsync(smsAccount);
        await ClearCacheAsync();
    }

    public virtual async Task ClearCacheAsync()
    {
        await _staticCacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<SMSAccount>.Prefix);
    }
}

