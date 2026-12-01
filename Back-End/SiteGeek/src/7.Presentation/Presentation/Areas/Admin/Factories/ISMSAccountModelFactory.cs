using Domain.Entities.Messages;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the sms account model factory
    /// </summary>
    public partial interface ISMSAccountModelFactory
    {
        /// <summary>
        /// Prepare sms account search model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account search model
        /// </returns>
        Task<SMSAccountSearchModel> PrepareSMSAccountSearchModelAsync(SMSAccountSearchModel searchModel);

        /// <summary>
        /// Prepare paged sms account list model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account list model
        /// </returns>
        Task<SMSAccountListModel> PrepareSMSAccountListModelAsync(SMSAccountSearchModel searchModel);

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
        Task<SMSAccountModel> PrepareSMSAccountModelAsync(SMSAccountModel model,
            SMSAccount smsAccount, bool excludeProperties = false);
    }
}