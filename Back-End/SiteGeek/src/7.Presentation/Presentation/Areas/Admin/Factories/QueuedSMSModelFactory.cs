using Application.Customers.Interfaces;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Domain.Entities.Messages;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Extensions.Data;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the queued sms model factory implementation
    /// </summary>
    public partial class QueuedSMSModelFactory : IQueuedSMSModelFactory
    {
        #region Fields

        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ISMSAccountService _smsAccountService;
        private readonly ILocalizationService _localizationService;
        private readonly IQueuedSMSService _queuedSMSService;
        private readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public QueuedSMSModelFactory(IDateTimeHelper dateTimeHelper,
            ISMSAccountService smsAccountService,
            ILocalizationService localizationService,
            IQueuedSMSService queuedSMSService,
            ICustomerService customerService)
        {
            _dateTimeHelper = dateTimeHelper;
            _smsAccountService = smsAccountService;
            _localizationService = localizationService;
            _queuedSMSService = queuedSMSService;
            _customerService = customerService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets a friendly sms account name
        /// </summary>
        protected virtual string GetSMSAccountName(SMSAccount smsAccount)
        {
            if (smsAccount == null)
                return string.Empty;

            if (!string.IsNullOrWhiteSpace(smsAccount.OperatorName))
                return smsAccount.SenderNumber + " (" + smsAccount.OperatorName + ")";

            return smsAccount.SenderNumber;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare queued sms search model
        /// </summary>
        /// <param name="searchModel">Queued sms search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued sms search model
        /// </returns>
        public virtual Task<QueuedSMSSearchModel> PrepareQueuedSMSSearchModelAsync(QueuedSMSSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare default search values
            searchModel.SearchMaxSentTries = 10;

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged queued sms list model
        /// </summary>
        /// <param name="searchModel">Queued sms search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued sms list model
        /// </returns>
        public virtual async Task<QueuedSMSListModel> PrepareQueuedSMSListModelAsync(QueuedSMSSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get parameters to filter sms list
            var startDateValue = !searchModel.SearchStartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.SearchStartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.SearchEndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.SearchEndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //get queued sms list
            var queuedSMSs = await _queuedSMSService.SearchSMSsAsync(fromSMS: searchModel.SearchFromSMS,
                toSMS: searchModel.SearchToSMS,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                "",
                pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

            //prepare list model
            var model = await new QueuedSMSListModel().PrepareToGridAsync(searchModel, queuedSMSs, () =>
            {
                return queuedSMSs.SelectAwait(async queuedSMS =>
                {
                    //fill in model values from the entity
                    var queuedSMSModel = queuedSMS.ToModel<QueuedSMSModel>();

                    //little performance optimization: ensure that "Body" is not returned
                    queuedSMSModel.Body = string.Empty;

                    //convert dates to the user time
                    queuedSMSModel.CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(queuedSMS.CreatedOnUtc, DateTimeKind.Utc);

                    //fill in additional values (not existing in the entity)
                    var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(queuedSMS.SMSAccountId);
                    queuedSMSModel.SMSAccountName = GetSMSAccountName(smsAccount);
                    queuedSMSModel.PriorityName = await _localizationService.GetLocalizedEnumAsync(queuedSMS.Priority);

                    //if (queuedSMS.DontSendBeforeDateUtc.HasValue)
                    //{
                    //    queuedSMSModel.DontSendBeforeDate = await _dateTimeHelper
                    //        .ConvertToUserTimeAsync(queuedSMS.DontSendBeforeDateUtc.Value, DateTimeKind.Utc);
                    //}

                    if (queuedSMS.SentOnUtc.HasValue)
                        queuedSMSModel.SentOn = await _dateTimeHelper.ConvertToUserTimeAsync(queuedSMS.SentOnUtc.Value, DateTimeKind.Utc);

                    return queuedSMSModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare queued sms model
        /// </summary>
        /// <param name="model">Queued sms model</param>
        /// <param name="queuedSMS">Queued sms</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued sms model
        /// </returns>
        public virtual async Task<QueuedSMSModel> PrepareQueuedSMSModelAsync(QueuedSMSModel model, QueuedSMS queuedSMS, bool excludeProperties = false)
        {
            if (queuedSMS == null)
                return model;

            //fill in model values from the entity
            model ??= queuedSMS.ToModel<QueuedSMSModel>();

            model.SMSAccountName = GetSMSAccountName(await _smsAccountService.GetSMSAccountByIdAsync(queuedSMS.SMSAccountId));
            model.PriorityName = await _localizationService.GetLocalizedEnumAsync(queuedSMS.Priority);
            model.CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(queuedSMS.CreatedOnUtc, DateTimeKind.Utc);
            if (!string.IsNullOrEmpty(model.From) && model.From != "system")
            {
                var custoemr = await _customerService.GetCustomerByUsernameAsync(model.From);
                if (custoemr != null)
                    model.FromUsername = $"{custoemr.Firstname} {custoemr.Lastname}";
                else model.FromUsername = custoemr.Username;
            }
            else
            {
                model.FromUsername = "system";
            }

            if (queuedSMS.SentOnUtc.HasValue)
                model.SentOn = await _dateTimeHelper.ConvertToUserTimeAsync(queuedSMS.SentOnUtc.Value, DateTimeKind.Utc);
            //if (queuedSMS.DontSendBeforeDateUtc.HasValue)
            //    model.DontSendBeforeDate = await _dateTimeHelper.ConvertToUserTimeAsync(queuedSMS.DontSendBeforeDateUtc.Value, DateTimeKind.Utc);
            //else
            model.SendImmediately = true;

            return model;
        }

        #endregion
    }
}