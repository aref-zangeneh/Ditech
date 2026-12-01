using Application.Common.Interfaces;
using Application.Directory.Interfaces;
using Application.ExportImport;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Stores;
using Domain;
using Domain.Defaults;
using Domain.Entities.Directory;
using Domain.Interfaces.Infrastructure;
using Framework.Controllers;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Models.Directory;
using SharedKernel;
using SharedKernel.Exceptions;
using SharedKernel.Helpers;
using SharedKernel.Settings.Vendor;
using System.Text;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class StateProvinceController : BaseAdminController
    {
        #region Fields

        private readonly IAddressService _addressService;
        private readonly IStateProvinceModelFactory _stateProvinceModelFactory;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly IExportManager _exportManager;
        private readonly IImportManager _importManager;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ICityService _cityService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IStoreService _storeService;
        private readonly IZoneService _zoneService;
        private readonly IWorkContext _workContext;
        private readonly VendorSettings _vendorSettings;
        private readonly IStaticCacheManager _staticCacheManager;

        #endregion

        #region Ctor

        public StateProvinceController(IAddressService addressService,
            IStateProvinceModelFactory stateProvinceModelFactory,
            IStateProvinceService stateProvinceService,
            ICustomerActivityService customerActivityService,
            IExportManager exportManager,
            IImportManager importManager,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ICityService cityService,
            IStoreMappingService storeMappingService,
            IStoreService storeService, IZoneService zoneService, IWorkContext workContext, VendorSettings vendorSettings, IStaticCacheManager staticCacheManager)
        {
            _addressService = addressService;
            _stateProvinceModelFactory = stateProvinceModelFactory;
            _stateProvinceService = stateProvinceService;
            _customerActivityService = customerActivityService;
            _exportManager = exportManager;
            _importManager = importManager;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _cityService = cityService;
            _storeMappingService = storeMappingService;
            _storeService = storeService;
            _zoneService = zoneService;
            _workContext = workContext;
            _vendorSettings = vendorSettings;
            _staticCacheManager = staticCacheManager;
        }

        #endregion

        #region Utilities

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(StateProvince stateProvince, StateProvinceModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(stateProvince,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        protected virtual async Task UpdateLocalesAsync(Zone zone, ZoneModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(zone,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(City city, CityModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(city,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveStoreMappingsAsync(StateProvince stateProvince, StateProvinceModel model)
        {
            stateProvince.LimitedToStores = model.SelectedStoreIds.Any();
            await _stateProvinceService.UpdateStateProvinceAsync(stateProvince);

            var existingStoreMappings = await _storeMappingService.GetStoreMappingsAsync(stateProvince);
            var allStores = await _storeService.GetAllStoresAsync();
            foreach (var store in allStores)
            {
                if (model.SelectedStoreIds.Contains(store.Id))
                {
                    //new store
                    if (existingStoreMappings.Count(sm => sm.StoreId == store.Id) == 0)
                        await _storeMappingService.InsertStoreMappingAsync(stateProvince, store.Id);
                }
                else
                {
                    //remove store
                    var storeMappingToDelete = existingStoreMappings.FirstOrDefault(sm => sm.StoreId == store.Id);
                    if (storeMappingToDelete != null)
                        await _storeMappingService.DeleteStoreMappingAsync(storeMappingToDelete);
                }
            }
        }

        #endregion

        #region Countries

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareStateProvinceSearchModelAsync(new StateProvinceSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> StateProvinceList(StateProvinceSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareStateProvinceListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareStateProvinceModelAsync(new StateProvinceModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Create(StateProvinceModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var stateProvince = model.ToEntity<StateProvince>();
                await _stateProvinceService.InsertStateProvinceAsync(stateProvince);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewStateProvince",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewStateProvince"), stateProvince.Id), stateProvince);

                //locales
                await UpdateLocalesAsync(stateProvince, model);

                //Stores
                await SaveStoreMappingsAsync(stateProvince, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Countries.Added"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = stateProvince.Id });
            }

            //prepare model
            model = await _stateProvinceModelFactory.PrepareStateProvinceModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(id);
            if (stateProvince == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareStateProvinceModelAsync(null, stateProvince);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(StateProvinceModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(model.Id);
            if (stateProvince == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                stateProvince = model.ToEntity(stateProvince);
                await _stateProvinceService.UpdateStateProvinceAsync(stateProvince);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditStateProvince",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditStateProvince"), stateProvince.Id), stateProvince);

                //locales
                await UpdateLocalesAsync(stateProvince, model);

                //stores
                await SaveStoreMappingsAsync(stateProvince, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Countries.Updated"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = stateProvince.Id });
            }

            //prepare model
            model = await _stateProvinceModelFactory.PrepareStateProvinceModelAsync(model, stateProvince, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(id);
            if (stateProvince == null)
                return RedirectToAction("List");

            try
            {
                if (await _addressService.GetAddressTotalByStateProvinceIdAsync(stateProvince.Id) > 0)
                    throw new SiteGeekException("The stateProvince can't be deleted. It has associated addresses");

                await _stateProvinceService.DeleteStateProvinceAsync(stateProvince);

                //activity log
                await _customerActivityService.InsertActivityAsync("DeleteStateProvince",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteStateProvince"), stateProvince.Id), stateProvince);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Countries.Deleted"));

                return RedirectToAction("List");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("Edit", new { id = stateProvince.Id });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> PublishSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            if (selectedIds == null)
                return Json(new { Result = true });

            var countries = await _stateProvinceService.GetCountriesByIdsAsync(selectedIds.ToArray());
            foreach (var stateProvince in countries)
            {
                stateProvince.Published = true;
                await _stateProvinceService.UpdateStateProvinceAsync(stateProvince);
            }

            return Json(new { Result = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> UnpublishSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            if (selectedIds == null)
                return Json(new { Result = true });

            var countries = await _stateProvinceService.GetCountriesByIdsAsync(selectedIds.ToArray());
            foreach (var stateProvince in countries)
            {
                stateProvince.Published = false;
                await _stateProvinceService.UpdateStateProvinceAsync(stateProvince);
            }

            return Json(new { Result = true });
        }

        #endregion

        #region States / provinces

        [HttpPost]
        public virtual async Task<IActionResult> States(CitySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return await AccessDeniedDataTablesJson();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(searchModel.StateProvinceId)
                ?? throw new ArgumentException("No stateProvince found with the specified id");

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareCityListModelAsync(searchModel, stateProvince);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateCity(int stateProvinceId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(stateProvinceId);
            if (stateProvince == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareCityModelAsync(new CityModel(), stateProvince, null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> CreateCity(CityModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(model.StateProvinceId);
            if (stateProvince == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                var sp = model.ToEntity<City>();

                await _cityService.InsertCityAsync(sp);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewCity",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewCity"), sp.Id), sp);

                await UpdateLocalesAsync(sp, model);

                ViewBag.RefreshPage = true;

                return continueEditing ? RedirectToAction("EditCity", new { id = sp.Id }) : RedirectToAction("Edit", new { id = model.StateProvinceId });
            }

            //prepare model
            model = await _stateProvinceModelFactory.PrepareCityModelAsync(model, stateProvince, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateZone(ZoneModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var city = await _cityService.GetCityByIdAsync(model.CityId);
            if (city == null)
                return RedirectToAction("EditCity", new { id = model.CityId });

            if (ModelState.IsValid)
            {
                var sp = model.ToEntity<Zone>();

                await _zoneService.InsertZoneAsync(sp);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewZone",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewZone"), sp.Id), sp);

                //await UpdateLocalesAsync(sp, model);

                ViewBag.RefreshPage = true;

                return RedirectToAction("EditCity", new { id = sp.Id });
            }

            //prepare model
            //model = await _stateProvinceModelFactory.PrepareCityModelAsync(model, city, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> ZoneCreatePopup(int cityId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var city = await _cityService.GetCityByIdAsync(cityId);
            if (city == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareZoneModelAsync(new ZoneModel(), city, null);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ZoneCreatePopup(ZoneModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var city = await _cityService.GetCityByIdAsync(model.CityId);
            if (city == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                var sp = model.ToEntity<Zone>();

                await _zoneService.InsertZoneAsync(sp);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewZone",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewZone"), sp.Id), sp);

                await UpdateLocalesAsync(sp, model);

                var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.ZonesByCityCacheKey, model.CityId, 2, false);
                await _staticCacheManager.RemoveAsync(cacheKey);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _stateProvinceModelFactory.PrepareZoneModelAsync(model, city, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> EditCity(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a state with the specified id
            var city = await _cityService.GetCityByIdAsync(id);
            if (city == null)
                return RedirectToAction("List");

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(city.StateProvinceId);
            if (stateProvince == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _stateProvinceModelFactory.PrepareCityModelAsync(null, stateProvince, city);
            model.ZoneSearchModel = new ZoneSearchModel();
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> EditCity(CityModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a state with the specified id
            var state = await _cityService.GetCityByIdAsync(model.Id);
            if (state == null)
                return RedirectToAction("List");

            //try to get a stateProvince with the specified id
            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(state.StateProvinceId);
            if (stateProvince == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                state = model.ToEntity(state);
                await _cityService.UpdateCityAsync(state);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditCity",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditCity"), state.Id), state);

                await UpdateLocalesAsync(state, model);

                ViewBag.RefreshPage = true;

                model.ZoneSearchModel = new ZoneSearchModel();
                return continueEditing ? RedirectToAction("EditCity", new { id = model.Id }) : RedirectToAction("Edit", new { id = model.StateProvinceId });
            }

            //prepare model
            model = await _stateProvinceModelFactory.PrepareCityModelAsync(model, stateProvince, state, true);
            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> StateDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a state with the specified id
            var state = await _cityService.GetCityByIdAsync(id)
                ?? throw new ArgumentException("No state found with the specified id");

            if (await _addressService.GetAddressTotalByCityIdAsync(state.Id) > 0)
            {
                return ErrorJson(await _localizationService.GetResourceAsync("admin.configuration.citys.CantDeleteWithAddresses"));
            }

            //int stateProvinceId = state.StateProvinceId;
            await _cityService.DeleteCityAsync(state);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteCity",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteCity"), state.Id), state);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> GetStatesByStateProvinceId(string stateProvinceId, bool? addSelectStateItem, bool? addAsterisk)
        {
            //permission validation is not required here

            // This action method gets called via an ajax request
            if (string.IsNullOrEmpty(stateProvinceId))
                throw new ArgumentNullException(nameof(stateProvinceId));

            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(Convert.ToInt32(stateProvinceId));
            var states = stateProvince != null ? (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id, showHidden: true)).ToList() : new List<City>();
            var result = (from s in states
                          select new { id = s.Id, name = s.Name }).ToList();
            if (addAsterisk.HasValue && addAsterisk.Value)
            {
                //asterisk
                result.Insert(0, new { id = 0, name = "*" });
            }
            else
            {
                if (stateProvince == null)
                {
                    //stateProvince is not selected ("choose stateProvince" item)
                    if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                    }
                    else
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                }
                else
                {
                    //some stateProvince is selected
                    if (!result.Any())
                    {
                        //stateProvince does not have states
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                    else
                    {
                        //stateProvince has some states
                        if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                        {
                            result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                        }
                    }
                }
            }

            return Json(result);
        }


        public virtual async Task<IActionResult> GetZonessByCityId(string cityId, bool? addSelectStateItem, bool? addAsterisk)
        {
            //permission validation is not required here

            // This action method gets called via an ajax request
            if (string.IsNullOrEmpty(cityId))
                throw new ArgumentNullException(nameof(cityId));

            var city = await _cityService.GetCityByIdAsync(Convert.ToInt32(cityId));
            var zones = city != null ? (await _zoneService.GetZonesByCityIdAsync(city.Id, showHidden: true)).ToList() : new List<Zone>();
            var result = (from s in zones
                          select new { id = s.Id, name = s.Name }).ToList();
            if (addAsterisk.HasValue && addAsterisk.Value)
            {
                //asterisk
                result.Insert(0, new { id = 0, name = "*" });
            }
            else
            {
                if (city == null)
                {
                    //stateProvince is not selected ("choose stateProvince" item)
                    if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectZone") });
                    }
                    else
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                }
                else
                {
                    //some stateProvince is selected
                    if (!result.Any())
                    {
                        //stateProvince does not have states
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                    else
                    {
                        //stateProvince has some states
                        if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                        {
                            result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectZone") });
                        }
                    }
                }
            }

            return Json(result);
        }


        public virtual async Task<IActionResult> GetZonesByCityId(string cityId, bool? addSelectCityItem, bool? addAsterisk)
        {
            //permission validation is not required here

            if (string.IsNullOrEmpty(cityId))
                throw new ArgumentNullException(nameof(cityId));

            var city = await _cityService.GetCityByIdAsync(Convert.ToInt32(cityId));
            var citys = city != null ? (await _zoneService.GetZonesByCityIdAsync(city.Id)).ToList() : new List<Zone>();
            var result = (from s in citys
                          select new { id = s.Id, name = s.Name }).ToList();
            if (addAsterisk.HasValue && addAsterisk.Value)
            {
                //asterisk
                result.Insert(0, new { id = 0, name = "*" });
            }
            else
            {
                if (city == null)
                {
                    //stateProvince is not selected ("choose stateProvince" item)
                    if (addSelectCityItem.HasValue && addSelectCityItem.Value)
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectCity") });
                    }
                    else
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                }
                else
                {
                    //some stateProvince is selected
                    if (!result.Any())
                    {
                        //stateProvince does not have states
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                    else
                    {
                        //stateProvince has some states
                        if (addSelectCityItem.HasValue && addSelectCityItem.Value)
                        {
                            result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                        }
                    }
                }
            }

            return Json(result);
        }

        [HttpPost, ActionName("ExportZoneToExcel")]
        [FormValueRequired("exportzonetoexcel-all")]
        public virtual async Task<IActionResult> ExportZoneExcelAll(ProductSearchModel model, int cityId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var categoryIds = new List<int> { model.SearchCategoryId };
            //include subcategories
            var zones = await _zoneService.GetZonesByCityIdAsync(cityId);

            try
            {
                var bytes = await _exportManager.ExportZoneToXlsxAsync(zones);

                return File(bytes, MimeTypes.TextXlsx, "zones.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("List");
            }
        }

        public virtual async Task<IActionResult> UpdatetOrInsertExcelZone(IFormFile importpriceexcelfile, int currentCityId)
        {
            var errorMessage = new List<string>();
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            if (await _workContext.GetCurrentVendorAsync() != null && !_vendorSettings.AllowVendorsToImportProducts)
                //a vendor can not import products
                return AccessDeniedView();

            try
            {
                if (importpriceexcelfile != null && importpriceexcelfile.Length > 0)
                {
                    var result = await _importManager.UpdateZonesFromXlsxAsync
                        (importpriceexcelfile.OpenReadStream(), currentCityId);

                    foreach (var item in result)
                    {
                        errorMessage.Add(item.Trim());
                    }
                }
                else
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Common.UploadFile"));

                    return RedirectToAction("List");
                }

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Price.Updated"));
                if (errorMessage.Count > 0)
                {
                    string errorString = string.Join(",", errorMessage);
                    _notificationService.ErrorNotification(
                        $"{await _localizationService.GetResourceAsync("Admin.Products.Excel.Price.ProductExceptions")}" +
                        $" : {errorString}");
                }
                return RedirectToAction("EditCity", new { id = currentCityId });
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("EditCity", new { id = currentCityId });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportZoneExcelSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            var zones = new List<Zone>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                zones.AddRange(await _zoneService.GetZonesByIdsAsync(ids));
            }

            try
            {
                var bytes = await _exportManager.ExportZoneToXlsxAsync(zones);

                return File(bytes, MimeTypes.TextXlsx, "zones.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        #endregion

        #region Export / import

        public virtual async Task<IActionResult> ExportCsv()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            var fileName = $"states_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}_{CommonHelper.GenerateRandomDigitCode(4)}.csv";

            var states = await _cityService.GetCitiesAsync(true);
            var result = await _exportManager.ExportStatesToTxtAsync(states);

            return File(Encoding.UTF8.GetBytes(result), MimeTypes.TextCsv, fileName);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ImportCsv(IFormFile importcsvfile)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            try
            {
                if (importcsvfile != null && importcsvfile.Length > 0)
                {
                    var count = await _importManager.ImportStatesFromTxtAsync(importcsvfile.OpenReadStream());

                    _notificationService.SuccessNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Configuration.Countries.ImportSuccess"), count));

                    return RedirectToAction("List");
                }

                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Common.UploadFile"));

                return RedirectToAction("List");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ListZone(ZoneSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return await AccessDeniedDataTablesJson();

            //try to get a city with the city id
            var city = await _cityService.GetCityByIdAsync(searchModel.CityId)
                ?? throw new ArgumentException("No city found with the city id");

            ////prepare model
            var model = await _stateProvinceModelFactory.PrepareZoneListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UpdateZone(ZoneModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            var zone = await _zoneService.GetZoneByIdAsync(model.Id);
            if (zone == null)
                return RedirectToAction("ListZone");

            zone.Name = model.Name;
            await _zoneService.UpdateZoneAsync(zone);

            var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.ZonesByCityCacheKey, zone.CityId, 2, false);
            await _staticCacheManager.RemoveAsync(cacheKey);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteZone(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            //try to get a stateProvince with the specified id
            var zone = await _zoneService.GetZoneByIdAsync(id);
            if (zone == null)
                return RedirectToAction("ListZone");

            try
            {
                //if (await _addressService.GetAddressTotalByStateProvinceIdAsync(zone.Id) > 0)
                //    throw new SiteGeekException("The stateProvince can't be deleted. It has associated addresses");

                await _zoneService.DeleteZoneAsync(zone);

                var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.ZonesByCityCacheKey, zone.CityId, 2, false);
                await _staticCacheManager.RemoveAsync(cacheKey);

                //activity log
                await _customerActivityService.InsertActivityAsync("DeleteZone",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteZone"), zone.Id), zone);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Zone.Deleted"));

                return new NullJsonResult();
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("EditZone", new { id = zone.Id });
            }
        }


        #endregion
    }
}