using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Domain.Entities.Directory;
using Framework.Factories;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Directory;
using SharedKernel.Extensions.Data;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the stateProvince model factory implementation
    /// </summary>
    public partial class StateProvinceModelFactory : IStateProvinceModelFactory
    {
        #region Fields

        private readonly IStateProvinceService _stateProvinceService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly IStoreMappingSupportedModelFactory _storeMappingSupportedModelFactory;
        private readonly ICityService _cityService;
        private readonly IZoneService _zoneService;

        #endregion

        #region Ctor

        public StateProvinceModelFactory(IStateProvinceService stateProvinceService,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IStoreMappingSupportedModelFactory storeMappingSupportedModelFactory,
            ICityService cityService, IZoneService zoneService)
        {
            _stateProvinceService = stateProvinceService;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _storeMappingSupportedModelFactory = storeMappingSupportedModelFactory;
            _cityService = cityService;
            _zoneService = zoneService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare state and province search model
        /// </summary>
        /// <param name="searchModel">State and province search model</param>
        /// <param name="stateProvince">StateProvince</param>
        /// <returns>State and province search model</returns>
        protected virtual CitySearchModel PrepareCitySearchModel(CitySearchModel searchModel, StateProvince stateProvince)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (stateProvince == null)
                throw new ArgumentNullException(nameof(stateProvince));

            searchModel.StateProvinceId = stateProvince.Id;

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare stateProvince search model
        /// </summary>
        /// <param name="searchModel">StateProvince search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the stateProvince search model
        /// </returns>
        public virtual Task<StateProvinceSearchModel> PrepareStateProvinceSearchModelAsync(StateProvinceSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged stateProvince list model
        /// </summary>
        /// <param name="searchModel">StateProvince search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the stateProvince list model
        /// </returns>
        public virtual async Task<StateProvinceListModel> PrepareStateProvinceListModelAsync(StateProvinceSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get countries
            var countries = (await _stateProvinceService.GetAllStateProvinceAsync(showHidden: true)).ToPagedList(searchModel);

            //prepare list model
            var model = await new StateProvinceListModel().PrepareToGridAsync(searchModel, countries, () =>
            {
                //fill in model values from the entity
                return countries.SelectAwait(async stateProvince =>
                {
                    var stateProvinceModel = stateProvince.ToModel<StateProvinceModel>();

                    stateProvinceModel.NumberOfStates = (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id))?.Count ?? 0;

                    return stateProvinceModel;
                });
            });

            return model;
        }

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
        public virtual async Task<StateProvinceModel> PrepareStateProvinceModelAsync(StateProvinceModel model, StateProvince stateProvince, bool excludeProperties = false)
        {
            Action<StateProvinceLocalizedModel, int> localizedModelConfiguration = null;

            if (stateProvince != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = stateProvince.ToModel<StateProvinceModel>();
                    model.NumberOfStates = (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id))?.Count ?? 0;
                }

                //prepare nested search model
                PrepareCitySearchModel(model.CitySearchModel, stateProvince);

                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(stateProvince, entity => entity.Name, languageId, false, false);
                };
            }

            //set default values for the new model
            if (stateProvince == null)
            {
                model.Published = true;
                model.AllowsBilling = true;
                model.AllowsShipping = true;
            }

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            //prepare available stores
            await _storeMappingSupportedModelFactory.PrepareModelStoresAsync(model, stateProvince, excludeProperties);

            return model;
        }

        /// <summary>
        /// Prepare paged state and province list model
        /// </summary>
        /// <param name="searchModel">State and province search model</param>
        /// <param name="stateProvince">StateProvince</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the state and province list model
        /// </returns>
        public virtual async Task<CityListModel> PrepareCityListModelAsync(CitySearchModel searchModel, StateProvince stateProvince)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (stateProvince == null)
                throw new ArgumentNullException(nameof(stateProvince));

            //get comments
            var states = (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id, showHidden: true)).ToPagedList(searchModel);

            //prepare list model
            var model = new CityListModel().PrepareToGrid(searchModel, states, () =>
            {
                //fill in model values from the entity
                return states.Select(state => state.ToModel<CityModel>());
            });

            return model;
        }

        public virtual async Task<ZoneListModel> PrepareZoneListModelAsync(ZoneSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var zones = (await _zoneService.GetZonesByCityIdAsync(searchModel.CityId)).ToPagedList(searchModel);

            //prepare grid model
            var model = new ZoneListModel().PrepareToGrid(searchModel, zones, () =>
            {
                return zones.Select(festival =>
                {
                    //fill in model values from the entity
                    var festivalModel = festival.ToModel<ZoneModel>();
                    return festivalModel;
                });
            });

            return model;
        }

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
        public virtual async Task<CityModel> PrepareCityModelAsync(CityModel model,
            StateProvince stateProvince, City state, bool excludeProperties = false)
        {
            Action<CityLocalizedModel, int> localizedModelConfiguration = null;

            if (state != null)
            {
                //fill in model values from the entity
                model ??= state.ToModel<CityModel>();

                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(state, entity => entity.Name, languageId, false, false);
                };
            }

            model.StateProvinceId = stateProvince.Id;

            //set default values for the new model
            if (state == null)
                model.Published = true;

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            return model;
        }

        public virtual async Task<ZoneModel> PrepareZoneModelAsync(ZoneModel model,
    City city, Zone zone, bool excludeProperties = false)
        {
            Action<ZoneLocalizedModel, int> localizedModelConfiguration = null;

            if (zone != null)
            {
                //fill in model values from the entity
                model ??= zone.ToModel<ZoneModel>();

                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(zone, entity => entity.Name, languageId, false, false);
                };
            }

            model.CityId = city.Id;

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            return model;
        }

        #endregion
    }
}