using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Stores;
using Domain.Defaults;
using Domain.Entities.Messages;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using LinqToDB;
using SharedKernel.Helpers;

namespace Application.Messages
{
    public class SMSTemplateService : ISMSTemplateService
    {
        private readonly IRepository<SMSTemplate> _smsAccountRepository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly INotificationService _notificationService;
        private readonly ILocalizationService _localizationService;
        private readonly IRepository<SMSTemplate> _smsTemplateRepository;
        private readonly IStoreMappingService _storeMappingService;
        public SMSTemplateService(IRepository<SMSTemplate> smsAccountRepository,
            IStaticCacheManager staticCacheManager, INotificationService notificationService,
            ILocalizationService localizationService, IRepository<SMSTemplate> smsTemplateRepository, IStoreMappingService storeMappingService)
        {
            _smsAccountRepository = smsAccountRepository;
            _staticCacheManager = staticCacheManager;
            _notificationService = notificationService;
            _localizationService = localizationService;
            _smsTemplateRepository = smsTemplateRepository;
            _storeMappingService = storeMappingService;
        }
        public async Task<Tuple<bool, string>> DeleteSMSTemplateAsync(SMSTemplate smsTemplate)
        {

            if (smsTemplate == null)
                throw new ArgumentNullException(nameof(smsTemplate));

            if ((await GetAllSMSTemplatesAsync()).Count == 1)
            {
                return new Tuple<bool, string>(false, "Admin.contentmanagement.SMSTemplates.AtLeastOneAccountIsRequired");
            }
            //throw new NopException("You cannot delete this sms account. At least one account is required.");


            if ((await GetSMSTemplateByIdAsync(smsTemplate.Id)).IsActive)
            {
                return new Tuple<bool, string>(false, "Admin.contentmanagement.SMSTemplates.ThisAccountIsInUse");
            }
            //throw new NopException("You cannot delete this sms account. This account is in use.");

            await _smsAccountRepository.DeleteAsync(smsTemplate);
            await ClearCacheAsync();
            return new Tuple<bool, string>(true, "Admin.contentmanagement.SMSTemplates.Deleted");
        }

        public async Task<IList<SMSTemplate>> GetAllSMSTemplatesAsync()
        {
            var smsAccounts = await _smsAccountRepository.GetAllAsync(query =>
            {
                return from ea in query
                       orderby ea.Id
                       select ea;
            }, cache => default);

            return smsAccounts;
        }

        public async Task<SMSTemplate> GetSMSTemplateByIdAsync(int smsAccountId)
        {
            return await _smsAccountRepository.GetByIdAsync(smsAccountId, cache => default);
        }

        public virtual async Task InsertSMSTemplateAsync(SMSTemplate smsAccount)
        {
            if (smsAccount == null)
                throw new ArgumentNullException(nameof(smsAccount));

            smsAccount.Name = CommonHelper.EnsureNotNull(smsAccount.Name);
            smsAccount.SMSAccountId = smsAccount.SMSAccountId;
            smsAccount.Body = CommonHelper.EnsureNotNull(smsAccount.Body);
            smsAccount.IsActive = smsAccount.IsActive;
            await ClearCacheAsync();
            await _smsAccountRepository.InsertAsync(smsAccount);
        }

        public virtual async Task UpdateSMSTemplateAsync(SMSTemplate smsAccount)
        {
            if (smsAccount == null)
                throw new ArgumentNullException(nameof(smsAccount));

            smsAccount.Name = CommonHelper.EnsureNotNull(smsAccount.Name);
            smsAccount.SMSAccountId = smsAccount.SMSAccountId;
            smsAccount.Body = CommonHelper.EnsureNotNull(smsAccount.Body);
            smsAccount.IsActive = smsAccount.IsActive;
            await _smsAccountRepository.UpdateAsync(smsAccount);
            await ClearCacheAsync();
        }

        public virtual async Task ClearCacheAsync()
        {
            await _staticCacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<SMSTemplate>.Prefix);
        }

        public virtual async Task<IList<SMSTemplate>> GetSMSTemplatesByNameAsync(string smsTemplateName, int? storeId = null)
        {
            if (string.IsNullOrWhiteSpace(smsTemplateName))
                throw new ArgumentException(nameof(smsTemplateName));

            var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekSMSDefaults.SMSTemplatesByNameCacheKey, smsTemplateName, storeId);

            return await _staticCacheManager.GetAsync(key, async () =>
            {
                //get sms templates with the passed name
                var templates = await _smsTemplateRepository.Table
                    .Where(smsTemplate => smsTemplate.Name.Equals(smsTemplateName))
                    .OrderBy(smsTemplate => smsTemplate.Id)
                    .ToListAsync();

                //filter by the store
                //if (storeId.HasValue && storeId.Value > 0)
                //    templates = await templates.WhereAwait(async smsTemplate => await _storeMappingService.AuthorizeAsync(smsTemplate, storeId.Value)).ToListAsync();

                return templates;
            });
        }

        public async Task<IList<SMSTemplate>> GetSMSTemplatesBySMSAccountIdAsync(int smsAccountId, int? storeId = null)
        {
            var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekSMSDefaults.SMSTemplatesByNameCacheKey, smsAccountId, storeId);

            return await _staticCacheManager.GetAsync(key, async () =>
            {
                //get sms templates with the passed name
                var templates = await _smsTemplateRepository.Table
                    .Where(smsTemplate => smsTemplate.SMSAccountId.Equals(smsAccountId))
                    .OrderBy(smsTemplate => smsTemplate.Id)
                    .ToListAsync();

                //filter by the store
                //if (storeId.HasValue && storeId.Value > 0)
                //    templates = await templates.WhereAwait(async smsTemplate => await _storeMappingService.AuthorizeAsync(smsTemplate, storeId.Value)).ToListAsync();

                return templates;
            });
        }
    }
}
