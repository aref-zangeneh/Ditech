using Domain.Entities.Guaranties;
using Presentation.Areas.Admin.Models.Guaranties;

namespace Presentation.Areas.Admin.Factories
{
    public interface IGuarantyModelFactory
    {
        /// <summary>
        /// Prepare guaranty search model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty search model
        /// </returns>
        Task<GuarantySearchModel> PrepareGuarantySearchModelAsync(GuarantySearchModel searchModel);

        /// <summary>
        /// Prepare paged guaranty list model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty list model
        /// </returns>
        Task<GuarantyListModel> PrepareParentGuarantyListModelAsync(GuarantySearchModel searchModel);

        /// <summary>
        /// Prepare paged guaranty list model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty list model
        /// </returns>
        Task<GuarantyListModel> PrepareChildGuarantyListModelAsync(GuarantySearchModel searchModel);

        /// <summary>
        /// Prepare guaranty model
        /// </summary>
        /// <param name="model">guaranty model</param>
        /// <param name="guaranty">guaranty</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty model
        /// </returns>
        Task<GuarantyModel> PrepareGuarantyModelAsync(GuarantyModel model,
            Guaranty guaranty);

        Task<GuarantyModel> PrepareGuarantyModelAsync(Guaranty guaranty);
    }
}
