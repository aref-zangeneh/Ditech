using Domain.Entities.Catalog;
using Domain.Entities.Festival;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Models.Festivals;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the sms account model factory
    /// </summary>
    public partial interface IProductFestivalModelFactory
    {
        /// <summary>
        /// Prepare sms account search model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account search model
        /// </returns>
        Task<FestivalProductSearchModel> PrepareFestivalSearchModelAsync(FestivalProductSearchModel searchModel);

        /// <summary>
        /// Prepare paged sms account list model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account list model
        /// </returns>
        Task<FestivalListModel> PrepareFestivalListModelAsync(FestivalProductSearchModel searchModel);

        /// <summary>
        /// Prepare sms account model
        /// </summary>
        /// <param name="model">SMS account model</param>
        /// <param name="festival">SMS account</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account model
        /// </returns>
        Task<FestivalModel> PrepareFestivalModelAsync(FestivalModel model, Festival festival
            , bool excludeProperties = false);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        Task<FestivalListModel> PrepareFestivalProductModelAsync(FestivalProductSearchModel searchModel);

        /// <summary>
        /// Prepares FestivalItems
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<FestivalItemListModel> PrepareFestivalItemListModelAsync(FestivalProductSearchModel searchModel);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<AddGiftProductListModel> PrepareAddFestivalItemListModelAsync(AddFestivalProductSearchModel searchModel);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<AddFestivalProductSearchModel> PrepareAddFestivalProductSearchModelAsync(AddFestivalProductSearchModel searchModel);

        /// <summary>
        /// Prepare Festival Item Name
        /// </summary>
        /// <param name="festivalItem"></param>
        /// <param name="product"></param>
        /// <param name="attributeCombination"></param>
        /// <returns></returns>
        Task<string> GenerateFestivalItemName(FestivalItem festivalItem, Product product, ProductAttributeCombination attributeCombination);
    }
}