using Domain.Entities.Messages;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the sms account model factory
    /// </summary>
    public partial interface ISMSTemplateModelFactory
    {
        /// <summary>
        /// Prepare sms account search model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account search model
        /// </returns>
        Task<SMSTemplateSearchModel> PrepareSMSTemplateSearchModelAsync(SMSTemplateSearchModel searchModel);

        /// <summary>
        /// Prepare paged sms account list model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account list model
        /// </returns>
        Task<SMSTemplateListModel> PrepareSMSTemplateListModelAsync(SMSTemplateSearchModel searchModel);
        Task<SMSTemplateModel> PrepareSMSTemplateModelAsync(SMSTemplateModel model,
            SMSTemplate smsTemplate, bool excludeProperties = false);
    }
}