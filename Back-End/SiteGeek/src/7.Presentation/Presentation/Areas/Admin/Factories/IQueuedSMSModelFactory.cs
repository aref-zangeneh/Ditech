using Domain.Entities.Messages;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the queued email model factory
    /// </summary>
    public partial interface IQueuedSMSModelFactory
    {
        /// <summary>
        /// Prepare queued email search model
        /// </summary>
        /// <param name="searchModel">Queued email search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued email search model
        /// </returns>
        Task<QueuedSMSSearchModel> PrepareQueuedSMSSearchModelAsync(QueuedSMSSearchModel searchModel);

        /// <summary>
        /// Prepare paged queued email list model
        /// </summary>
        /// <param name="searchModel">Queued email search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued email list model
        /// </returns>
        Task<QueuedSMSListModel> PrepareQueuedSMSListModelAsync(QueuedSMSSearchModel searchModel);

        /// <summary>
        /// Prepare queued email model
        /// </summary>
        /// <param name="model">Queued email model</param>
        /// <param name="queuedSMS">Queued email</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued email model
        /// </returns>
        Task<QueuedSMSModel> PrepareQueuedSMSModelAsync(QueuedSMSModel model, QueuedSMS queuedSMS, bool excludeProperties = false);
    }
}