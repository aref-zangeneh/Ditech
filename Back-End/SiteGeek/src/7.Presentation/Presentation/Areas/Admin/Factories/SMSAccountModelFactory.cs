using Application.Messages.Interfaces;
using Domain.Entities.Messages;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Settings.Messages;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the sms account model factory implementation
    /// </summary>
    public partial class SMSAccountModelFactory : ISMSAccountModelFactory
    {
        #region Fields

        private readonly SMSAccountSettings _smsAccountSettings;
        private readonly ISMSAccountService _smsAccountService;

        #endregion

        #region Ctor

        public SMSAccountModelFactory(ISMSAccountService smsAccountService, SMSAccountSettings smsAccountSettings)
        {
            _smsAccountService = smsAccountService;
            _smsAccountSettings = smsAccountSettings;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare sms account search model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account search model
        /// </returns>
        public virtual Task<SMSAccountSearchModel> PrepareSMSAccountSearchModelAsync(SMSAccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged sms account list model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account list model
        /// </returns>
        public virtual async Task<SMSAccountListModel> PrepareSMSAccountListModelAsync(SMSAccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get sms accounts
            var smsAccounts = (await _smsAccountService.GetAllSMSAccountsAsync()).ToPagedList(searchModel);

            //prepare grid model
            var model = new SMSAccountListModel().PrepareToGrid(searchModel, smsAccounts, () =>
            {
                return smsAccounts.Select(smsAccount =>
                {
                    //fill in model values from the entity
                    var smsAccountModel = smsAccount.ToModel<SMSAccountModel>();
                    smsAccountModel.OperatorName = smsAccount.OperatorName;
                    smsAccountModel.SenderNumber = smsAccount.SenderNumber;
                    smsAccountModel.Token = smsAccount.Token;
                    smsAccountModel.IsDefault = smsAccount.IsDefault;
                    //fill in additional values (not existing in the entity)
                    smsAccountModel.IsDefaultSMSAccount = smsAccount.Id == _smsAccountSettings.DefaultSMSAccountId;

                    return smsAccountModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare sms account model
        /// </summary>
        /// <param name="model">SMS account model</param>
        /// <param name="smsAccount">SMS account</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account model
        /// </returns>
        public virtual Task<SMSAccountModel> PrepareSMSAccountModelAsync(SMSAccountModel model,
            SMSAccount smsAccount, bool excludeProperties = false)
        {
            //fill in model values from the entity
            if (smsAccount != null)
            {
                model ??= smsAccount.ToModel<SMSAccountModel>();
                model.IsDefaultSMSAccount = smsAccount.Id == _smsAccountSettings.DefaultSMSAccountId;
            }
            //set default values for the new model
            //if (smsAccount == null)
            //    model.Port = 25;

            return Task.FromResult(model);
        }

        #endregion
    }
}