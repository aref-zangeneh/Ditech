using Domain.Entities.Directory;
using Presentation.Areas.Admin.Models.Directory;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the stateProvince model factory
    /// </summary>
    public partial interface IStateProvinceModelFactory
    {
        /// <summary>
        /// Prepare stateProvince search model
        /// </summary>
        /// <param name="searchModel">StateProvince search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the stateProvince search model
        /// </returns>
        Task<StateProvinceSearchModel> PrepareStateProvinceSearchModelAsync(StateProvinceSearchModel searchModel);

        /// <summary>
        /// Prepare paged stateProvince list model
        /// </summary>
        /// <param name="searchModel">StateProvince search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the stateProvince list model
        /// </returns>
        Task<StateProvinceListModel> PrepareStateProvinceListModelAsync(StateProvinceSearchModel searchModel);

        /// <summary>
        /// Prepare stateProvince model
        /// </summary>
        /// <param name="model">StateProvince model</param>
        /// <param name="stateProvince">StateProvince</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the stateProvince model
        /// </returns>
        Task<StateProvinceModel> PrepareStateProvinceModelAsync(StateProvinceModel model, StateProvince stateProvince, bool excludeProperties = false);

        /// <summary>
        /// Prepare paged state and province list model
        /// </summary>
        /// <param name="searchModel">State and province search model</param>
        /// <param name="stateProvince">StateProvince</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the state and province list model
        /// </returns>
        Task<CityListModel> PrepareCityListModelAsync(CitySearchModel searchModel, StateProvince stateProvince);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<ZoneListModel> PrepareZoneListModelAsync(ZoneSearchModel searchModel);

        /// <summary>
        /// Prepare state and province model
        /// </summary>
        /// <param name="model">State and province model</param>
        /// <param name="stateProvince">StateProvince</param>
        /// <param name="state">State or province</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the state and province model
        /// </returns>
        Task<CityModel> PrepareCityModelAsync(CityModel model,
            StateProvince stateProvince, City state, bool excludeProperties = false);

        /// <summary>
        ///
        /// </summary>
        /// <param name="model"></param>
        /// <param name="city"></param>
        /// <param name="state"></param>
        /// <param name="excludeProperties"></param>
        /// <returns></returns>
        Task<ZoneModel> PrepareZoneModelAsync(ZoneModel model,
            City city, Zone state, bool excludeProperties = false);
    }
}