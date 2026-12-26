using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Stores;
using Domain.Entities.Messages;
using Framework.Extensions;
using Framework.Factories;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Settings.Catalog;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the message template model factory implementation
    /// </summary>
    public partial class SMSTemplateModelFactory : ISMSTemplateModelFactory
    {
        #region Fields

        private readonly CatalogSettings _catalogSettings;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly ISMSTemplateService _smsTemplateService;
        private readonly IMessageTokenProvider _messageTokenProvider;
        private readonly IStoreMappingSupportedModelFactory _storeMappingSupportedModelFactory;
        private readonly IStoreService _storeService;
        private readonly ISMSAccountService _sMSAccountService;

        #endregion

        #region Ctor

        public SMSTemplateModelFactory(CatalogSettings catalogSettings,
            IBaseAdminModelFactory baseAdminModelFactory,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            ISMSTemplateService smsTemplateService,
            IMessageTokenProvider messageTokenProvider,
            IStoreMappingSupportedModelFactory storeMappingSupportedModelFactory,
            IStoreService storeService, ISMSAccountService sMSAccountService)
        {
            _catalogSettings = catalogSettings;
            _baseAdminModelFactory = baseAdminModelFactory;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _smsTemplateService = smsTemplateService;
            _messageTokenProvider = messageTokenProvider;
            _storeMappingSupportedModelFactory = storeMappingSupportedModelFactory;
            _storeService = storeService;
            _sMSAccountService = sMSAccountService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare message template search model
        /// </summary>
        /// <param name="searchModel">Message template search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the message template search model
        /// </returns>
        public virtual async Task<SMSTemplateSearchModel> PrepareSMSTemplateSearchModelAsync(SMSTemplateSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare available stores
            await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

            searchModel.HideStoresList = _catalogSettings.IgnoreStoreLimitations || searchModel.AvailableStores.SelectionIsNotPossible();

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// Prepare paged message template list model
        /// </summary>
        /// <param name="searchModel">Message template search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the message template list model
        /// </returns>
        public virtual async Task<SMSTemplateListModel> PrepareSMSTemplateListModelAsync(SMSTemplateSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get sms accounts
            var smsTemplates = (await _smsTemplateService.GetAllSMSTemplatesAsync()).ToPagedList(searchModel);
            var smsAccounts = (await _sMSAccountService.GetAllSMSAccountsAsync())
                .ToDictionary(account => account.Id, account => account.OperatorName);

            //prepare grid model
            var model = new SMSTemplateListModel().PrepareToGrid(searchModel, smsTemplates, () =>
            {
                return smsTemplates.Select(smsTemplate =>
                {
                    //fill in model values from the entity
                    var smsTemplateModels = smsTemplate.ToModel<SMSTemplateModel>();
                    smsTemplateModels.Body = smsTemplate.Body;
                    smsTemplateModels.IsActive = smsTemplate.IsActive;
                    smsTemplateModels.Name = smsTemplate.Name;
                    smsTemplateModels.SMSAccountId = smsTemplate.SMSAccountId;
                    smsTemplateModels.SMSAccountName = smsTemplate.SMSAccountId == 0
                        ? "پیش‌فرض سیستم"
                        : (smsAccounts.ContainsKey(smsTemplate.SMSAccountId) ? smsAccounts[smsTemplate.SMSAccountId] : "حذف‌شده");
                    //commentModel.StoreName = storeNames.ContainsKey(blogComment.StoreId) ? storeNames[blogComment.StoreId] : "Deleted";
                    //fill in additional values (not existing in the entity)
                    //smsAccountModel.IsDefaultSMSAccount = smsAccount.Id == _smsAccountSettings.DefaultSMSAccountId;

                    return smsTemplateModels;
                });
            });

            return model;
        }

        public async Task<SMSTemplateModel> PrepareSMSTemplateModelAsync(SMSTemplateModel model, SMSTemplate smsTemplate, bool excludeProperties = false)
        {
            //fill in model values from the entity
            if (smsTemplate != null)
            {
                model ??= smsTemplate.ToModel<SMSTemplateModel>();
            }
            //set default values for the new model
            //if (smsAccount == null)
            //    model.Port = 25;

            var allowedTokens = string.Join(", ", await _messageTokenProvider.GetListOfAllowedTokensAsync(_messageTokenProvider.GetTokenGroups(smsTemplate)));
            model.AllowedTokens = $"{allowedTokens}{Environment.NewLine}{Environment.NewLine}" +
                $"{await _localizationService.GetResourceAsync("Admin.ContentManagement.SMSTemplates.Tokens.ConditionalStatement")}{Environment.NewLine}";
            return model;
        }

        #endregion
    }
}