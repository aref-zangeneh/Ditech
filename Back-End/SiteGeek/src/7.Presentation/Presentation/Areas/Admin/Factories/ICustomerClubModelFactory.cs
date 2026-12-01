using Domain.Entities.Discounts;
using Presentation.Areas.Admin.Models.CustomerClub;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the customer model factory
    /// </summary>
    public partial interface ICustomerClubModelFactory
    {
        /// <summary>
        /// Prepare customer search model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer search model
        /// </returns>
        Task<CustomerClubSearchModel> PrepareCustomerClubSearchModelAsync(CustomerClubSearchModel searchModel);

        /// <summary>
        /// Prepare paged customer list model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer list model
        /// </returns>
        Task<CustomerClubListModel> PrepareCustomerClubListModelAsync(CustomerClubSearchModel searchModel);

        /// <summary>
        /// Prepare customer model
        /// </summary>
        /// <param name="model">Customer model</param>
        /// <param name="customer">Customer</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer model
        /// </returns>
        Task<CustomerClubModel> PrepareCustomerClubModelAsync(CustomerClubModel model, CustomerClub customerClub, bool hidePhonenumber = true);

        /// <summary>
        /// prepare customer club settings model
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task<CustomerClubMainSettingsModel> PrepareCustomerClubMainSettingsModelAsync();

        /// <summary>
        /// prepare customer club levels model
        /// </summary>
        /// <returns>A task that represent an asynchronous operation</returns>
        Task<List<CustomerClubLevelsModel>> PrepareCustomerClubLevelsModelAsync();


        /// <summary>
        /// prepares customer club level model
        /// </summary>
        /// <param name="model"></param>
        /// <param name="customerClubLevel"></param>
        /// <returns></returns>
        Task<CustomerClubLevelModel> PrepareCustomerClubLevelModelAsync(CustomerClubLevelModel model, CustomerClubLevel customerClubLevel);
    }
}