using Application.Common.Interfaces;
using Application.Configuration;
using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Shipping;
using Application.StorePickupPoints;
using Domain;
using Domain.Entities.Common;
using Domain.Entities.Shipping;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Primitives;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Shipping;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Shipping;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class ShippingController : BaseAdminController
    {
        #region Fields

        private readonly IAddressService _addressService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly IDateRangeService _dateRangeService;
        private readonly IEventPublisher _eventPublisher;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IStorePickupPointService _storePickupPointService;
        private readonly IPickupPointProvider _pickupPointProvider;
        private readonly ISettingService _settingService;
        private readonly IShippingModelFactory _shippingModelFactory;
        private readonly IShippingService _shippingService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly ShippingSettings _shippingSettings;
        private readonly IShippingByWeightByTotalService _shippingByWeightByTotalService;
        private readonly FixedByWeightByTotalSettings _fixedByWeightByTotalSettings;

        #endregion

        #region Ctor

        public ShippingController(IAddressService addressService,
            IStateProvinceService stateProvinceService,
            ICustomerActivityService customerActivityService,
            IDateRangeService dateRangeService,
            IEventPublisher eventPublisher,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IStorePickupPointService storePickupPointService,
            ISettingService settingService,
            IShippingModelFactory shippingModelFactory,
            IShippingService shippingService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            ShippingSettings shippingSettings,
            IShippingByWeightByTotalService shippingByWeightByTotalService,
            FixedByWeightByTotalSettings fixedByWeightByTotalSettings)
        {
            _addressService = addressService;
            _stateProvinceService = stateProvinceService;
            _customerActivityService = customerActivityService;
            _dateRangeService = dateRangeService;
            _eventPublisher = eventPublisher;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _storePickupPointService = storePickupPointService;
            _settingService = settingService;
            _shippingModelFactory = shippingModelFactory;
            _shippingService = shippingService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _shippingSettings = shippingSettings;
            _shippingByWeightByTotalService = shippingByWeightByTotalService;
            _fixedByWeightByTotalSettings = fixedByWeightByTotalSettings;
        }

        #endregion

        #region Utilities

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(ShippingMethod shippingMethod, ShippingMethodModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(shippingMethod, x => x.Name, localized.Name, localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(shippingMethod, x => x.Description, localized.Description, localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(DeliveryDate deliveryDate, DeliveryDateModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(deliveryDate, x => x.Name, localized.Name, localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(ProductAvailabilityRange productAvailabilityRange, ProductAvailabilityRangeModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(productAvailabilityRange, x => x.Name, localized.Name, localized.LanguageId);
            }
        }

        #endregion

        #region Shipping rate computation methods

        public virtual async Task<IActionResult> Providers(bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingProviderSearchModelAsync(new ShippingProviderSearchModel());

            //show configuration tour
            if (showtour)
            {
                var hideCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.HideConfigurationStepsAttribute);

                var closeCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.CloseConfigurationStepsAttribute);

                if (!hideCard && !closeCard)
                    ViewBag.ShowTour = true;
            }

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Providers(ShippingProviderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingProviderListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProviderUpdate(ShippingProviderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (!model.IsActive)
            {
                _shippingSettings.ActiveShippingRateComputationMethodSystemNames.RemoveAll(
                    x => string.Equals(x, model.SystemName, StringComparison.OrdinalIgnoreCase));
                await _settingService.SaveSettingAsync(_shippingSettings);
            }
            else if (!_shippingSettings.ActiveShippingRateComputationMethodSystemNames.Contains(model.SystemName, StringComparer.OrdinalIgnoreCase))
            {
                _shippingSettings.ActiveShippingRateComputationMethodSystemNames.Add(model.SystemName);
                await _settingService.SaveSettingAsync(_shippingSettings);
            }

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ConfigureFixedByWeightByTotal()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            var methods = await _shippingService.GetAllShippingMethodsAsync();
            var states = await _stateProvinceService.GetAllStateProvinceAsync(showHidden: true);
            var warehouses = await _shippingService.GetAllWarehousesAsync();
            var records = await _shippingByWeightByTotalService.GetAllAsync();

            var methodDict = methods.ToDictionary(m => m.Id, m => m.Name);
            var stateDict = states.ToDictionary(s => s.Id, s => s.Name);
            var whDict = warehouses.ToDictionary(w => w.Id, w => w.Name);

            var vm = new FixedByWeightByTotalAdminViewModel
            {
                ShippingByWeightByTotalEnabled = _fixedByWeightByTotalSettings.ShippingByWeightByTotalEnabled,
                LimitMethodsToCreated = _fixedByWeightByTotalSettings.LimitMethodsToCreated,
                AvailableShippingMethods = methods.Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() }).ToList(),
                AvailableStateProvinces = new List<SelectListItem> { new SelectListItem { Text = "همه استان‌ها", Value = "0" } }
                    .Concat(states.Select(s => new SelectListItem { Text = s.Name, Value = s.Id.ToString() })).ToList(),
                AvailableWarehouses = new List<SelectListItem> { new SelectListItem { Text = "همه انبارها", Value = "0" } }
                    .Concat(warehouses.Select(w => new SelectListItem { Text = w.Name, Value = w.Id.ToString() })).ToList()
            };

            foreach (var m in methods)
            {
                vm.FixedRates.Add(new FixedShippingMethodRateRow
                {
                    ShippingMethodId = m.Id,
                    ShippingMethodName = m.Name,
                    Rate = await _settingService.GetSettingByKeyAsync<decimal>(string.Format(FixedByWeightByTotalDefaults.FixedRateSettingsKey, m.Id)),
                    TransitDays = await _settingService.GetSettingByKeyAsync<int?>(string.Format(FixedByWeightByTotalDefaults.TransitDaysSettingsKey, m.Id))
                });
            }

            foreach (var rec in records)
            {
                vm.WeightRates.Add(new WeightByTotalRateRow
                {
                    Id = rec.Id,
                    ShippingMethodName = methodDict.TryGetValue(rec.ShippingMethodId, out var mn) ? mn : $"#{rec.ShippingMethodId}",
                    StateProvinceName = rec.StateProvinceId > 0 && stateDict.TryGetValue(rec.StateProvinceId, out var sn) ? sn : "همه استان‌ها",
                    WarehouseName = rec.WarehouseId > 0 && whDict.TryGetValue(rec.WarehouseId, out var wn) ? wn : "همه انبارها",
                    Zip = string.IsNullOrWhiteSpace(rec.Zip) ? "—" : rec.Zip,
                    WeightFrom = rec.WeightFrom,
                    WeightTo = rec.WeightTo,
                    OrderSubtotalFrom = rec.OrderSubtotalFrom,
                    OrderSubtotalTo = rec.OrderSubtotalTo,
                    AdditionalFixedCost = rec.AdditionalFixedCost,
                    PercentageRateOfSubtotal = rec.PercentageRateOfSubtotal,
                    RatePerWeightUnit = rec.RatePerWeightUnit,
                    TransitDays = rec.TransitDays
                });
            }

            return View(vm);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ConfigureFixedByWeightByTotal(bool shippingByWeightByTotalEnabled, bool limitMethodsToCreated)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            _fixedByWeightByTotalSettings.ShippingByWeightByTotalEnabled = shippingByWeightByTotalEnabled;
            _fixedByWeightByTotalSettings.LimitMethodsToCreated = limitMethodsToCreated;
            await _settingService.SaveSettingAsync(_fixedByWeightByTotalSettings);

            _notificationService.SuccessNotification("تنظیمات روش محاسبه هزینه ارسال با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(ConfigureFixedByWeightByTotal));
        }

        [HttpPost]
        public virtual async Task<IActionResult> SaveFixedRate(int shippingMethodId, decimal rate, int? transitDays)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            await _settingService.SetSettingAsync(string.Format(FixedByWeightByTotalDefaults.FixedRateSettingsKey, shippingMethodId), rate);
            await _settingService.SetSettingAsync(string.Format(FixedByWeightByTotalDefaults.TransitDaysSettingsKey, shippingMethodId), transitDays);

            _notificationService.SuccessNotification("نرخ ثابت ارسال با موفقیت به‌روزرسانی شد.");
            return RedirectToAction(nameof(ConfigureFixedByWeightByTotal));
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddWeightRate(
            int shippingMethodId,
            int stateProvinceId,
            int warehouseId,
            string zip,
            decimal weightFrom,
            decimal weightTo,
            decimal orderSubtotalFrom,
            decimal orderSubtotalTo,
            decimal additionalFixedCost,
            decimal ratePerWeightUnit,
            decimal percentageRateOfSubtotal,
            int? transitDays)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            await _shippingByWeightByTotalService.InsertShippingByWeightRecordAsync(new ShippingByWeightByTotalRecord
            {
                StoreId = 0,
                ShippingMethodId = shippingMethodId,
                StateProvinceId = stateProvinceId,
                WarehouseId = warehouseId,
                Zip = (zip ?? string.Empty).Trim(),
                WeightFrom = weightFrom,
                WeightTo = weightTo,
                OrderSubtotalFrom = orderSubtotalFrom,
                OrderSubtotalTo = orderSubtotalTo,
                AdditionalFixedCost = additionalFixedCost,
                RatePerWeightUnit = ratePerWeightUnit,
                PercentageRateOfSubtotal = percentageRateOfSubtotal,
                TransitDays = transitDays
            });

            _notificationService.SuccessNotification("قانون نرخ ارسال جدید با موفقیت اضافه شد.");
            return RedirectToAction(nameof(ConfigureFixedByWeightByTotal));
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteWeightRate(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            var rec = await _shippingByWeightByTotalService.GetByIdAsync(id);
            if (rec != null)
            {
                await _shippingByWeightByTotalService.DeleteShippingByWeightRecordAsync(rec);
                _notificationService.SuccessNotification("قانون نرخ ارسال حذف شد.");
            }
            return RedirectToAction(nameof(ConfigureFixedByWeightByTotal));
        }

        #endregion

        #region Pickup point providers

        public virtual async Task<IActionResult> PickupPointProviders()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PreparePickupPointProviderSearchModelAsync(new PickupPointProviderSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PickupPointProviders(PickupPointProviderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PreparePickupPointProviderListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PickupPointProviderUpdate(PickupPointProviderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (!model.IsActive)
            {
                _shippingSettings.ActivePickupPointProviderSystemNames.RemoveAll(
                    x => string.Equals(x, model.SystemName, StringComparison.OrdinalIgnoreCase));
                await _settingService.SaveSettingAsync(_shippingSettings);
            }
            else if (!_shippingSettings.ActivePickupPointProviderSystemNames.Contains(model.SystemName, StringComparer.OrdinalIgnoreCase))
            {
                _shippingSettings.ActivePickupPointProviderSystemNames.Add(model.SystemName);
                await _settingService.SaveSettingAsync(_shippingSettings);
            }

            return new NullJsonResult();
        }

        #endregion

        #region Shipping methods

        public virtual async Task<IActionResult> Methods()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingMethodSearchModelAsync(new ShippingMethodSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Methods(ShippingMethodSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingMethodListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateMethod()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingMethodModelAsync(new ShippingMethodModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateMethod(ShippingMethodModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var sm = model.ToEntity<ShippingMethod>();
                await _shippingService.InsertShippingMethodAsync(sm);

                //locales
                await UpdateLocalesAsync(sm, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Methods.Added"));
                return continueEditing ? RedirectToAction("EditMethod", new { id = sm.Id }) : RedirectToAction("Methods");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareShippingMethodModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> EditMethod(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a shipping method with the specified id
            var shippingMethod = await _shippingService.GetShippingMethodByIdAsync(id);
            if (shippingMethod == null)
                return RedirectToAction("Methods");

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingMethodModelAsync(null, shippingMethod);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditMethod(ShippingMethodModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a shipping method with the specified id
            var shippingMethod = await _shippingService.GetShippingMethodByIdAsync(model.Id);
            if (shippingMethod == null)
                return RedirectToAction("Methods");

            if (ModelState.IsValid)
            {
                shippingMethod = model.ToEntity(shippingMethod);
                await _shippingService.UpdateShippingMethodAsync(shippingMethod);

                //locales
                await UpdateLocalesAsync(shippingMethod, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Methods.Updated"));

                return continueEditing ? RedirectToAction("EditMethod", shippingMethod.Id) : RedirectToAction("Methods");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareShippingMethodModelAsync(model, shippingMethod, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteMethod(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a shipping method with the specified id
            var shippingMethod = await _shippingService.GetShippingMethodByIdAsync(id);
            if (shippingMethod == null)
                return RedirectToAction("Methods");

            await _shippingService.DeleteShippingMethodAsync(shippingMethod);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Methods.Deleted"));

            return RedirectToAction("Methods");
        }

        #endregion

        #region Dates and ranges

        public virtual async Task<IActionResult> DatesAndRanges()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareDatesRangesSearchModelAsync(new DatesRangesSearchModel());

            return View(model);
        }

        #endregion

        #region Delivery dates

        [HttpPost]
        public virtual async Task<IActionResult> DeliveryDates(DeliveryDateSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PrepareDeliveryDateListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateDeliveryDate()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareDeliveryDateModelAsync(new DeliveryDateModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateDeliveryDate(DeliveryDateModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var deliveryDate = model.ToEntity<DeliveryDate>();
                await _dateRangeService.InsertDeliveryDateAsync(deliveryDate);

                //locales
                await UpdateLocalesAsync(deliveryDate, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.DeliveryDates.Added"));

                return continueEditing ? RedirectToAction("EditDeliveryDate", new { id = deliveryDate.Id }) : RedirectToAction("DatesAndRanges");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareDeliveryDateModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> EditDeliveryDate(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a delivery date with the specified id
            var deliveryDate = await _dateRangeService.GetDeliveryDateByIdAsync(id);
            if (deliveryDate == null)
                return RedirectToAction("DatesAndRanges");

            //prepare model
            var model = await _shippingModelFactory.PrepareDeliveryDateModelAsync(null, deliveryDate);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditDeliveryDate(DeliveryDateModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a delivery date with the specified id
            var deliveryDate = await _dateRangeService.GetDeliveryDateByIdAsync(model.Id);
            if (deliveryDate == null)
                return RedirectToAction("DatesAndRanges");

            if (ModelState.IsValid)
            {
                deliveryDate = model.ToEntity(deliveryDate);
                await _dateRangeService.UpdateDeliveryDateAsync(deliveryDate);

                //locales
                await UpdateLocalesAsync(deliveryDate, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.DeliveryDates.Updated"));

                return continueEditing ? RedirectToAction("EditDeliveryDate", deliveryDate.Id) : RedirectToAction("DatesAndRanges");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareDeliveryDateModelAsync(model, deliveryDate, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteDeliveryDate(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a delivery date with the specified id
            var deliveryDate = await _dateRangeService.GetDeliveryDateByIdAsync(id);
            if (deliveryDate == null)
                return RedirectToAction("DatesAndRanges");

            await _dateRangeService.DeleteDeliveryDateAsync(deliveryDate);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.DeliveryDates.Deleted"));

            return RedirectToAction("DatesAndRanges");
        }

        #endregion

        #region Product availability ranges

        [HttpPost]
        public virtual async Task<IActionResult> ProductAvailabilityRanges(ProductAvailabilityRangeSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PrepareProductAvailabilityRangeListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateProductAvailabilityRange()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareProductAvailabilityRangeModelAsync(new ProductAvailabilityRangeModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateProductAvailabilityRange(ProductAvailabilityRangeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var productAvailabilityRange = model.ToEntity<ProductAvailabilityRange>();
                await _dateRangeService.InsertProductAvailabilityRangeAsync(productAvailabilityRange);

                //locales
                await UpdateLocalesAsync(productAvailabilityRange, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.ProductAvailabilityRanges.Added"));

                return continueEditing ? RedirectToAction("EditProductAvailabilityRange", new { id = productAvailabilityRange.Id }) : RedirectToAction("DatesAndRanges");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareProductAvailabilityRangeModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> EditProductAvailabilityRange(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a product availability range with the specified id
            var productAvailabilityRange = await _dateRangeService.GetProductAvailabilityRangeByIdAsync(id);
            if (productAvailabilityRange == null)
                return RedirectToAction("DatesAndRanges");

            //prepare model
            var model = await _shippingModelFactory.PrepareProductAvailabilityRangeModelAsync(null, productAvailabilityRange);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditProductAvailabilityRange(ProductAvailabilityRangeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a product availability range with the specified id
            var productAvailabilityRange = await _dateRangeService.GetProductAvailabilityRangeByIdAsync(model.Id);
            if (productAvailabilityRange == null)
                return RedirectToAction("DatesAndRanges");

            if (ModelState.IsValid)
            {
                productAvailabilityRange = model.ToEntity(productAvailabilityRange);
                await _dateRangeService.UpdateProductAvailabilityRangeAsync(productAvailabilityRange);

                //locales
                await UpdateLocalesAsync(productAvailabilityRange, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.ProductAvailabilityRanges.Updated"));

                return continueEditing ? RedirectToAction("EditProductAvailabilityRange", productAvailabilityRange.Id) : RedirectToAction("DatesAndRanges");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareProductAvailabilityRangeModelAsync(model, productAvailabilityRange, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteProductAvailabilityRange(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a product availability range with the specified id
            var productAvailabilityRange = await _dateRangeService.GetProductAvailabilityRangeByIdAsync(id);
            if (productAvailabilityRange == null)
                return RedirectToAction("DatesAndRanges");

            await _dateRangeService.DeleteProductAvailabilityRangeAsync(productAvailabilityRange);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.ProductAvailabilityRanges.Deleted"));

            return RedirectToAction("DatesAndRanges");
        }

        #endregion

        #region Warehouses

        public virtual async Task<IActionResult> Warehouses()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareWarehouseSearchModelAsync(new WarehouseSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Warehouses(WarehouseSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _shippingModelFactory.PrepareWarehouseListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateWarehouse()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareWarehouseModelAsync(new WarehouseModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateWarehouse(WarehouseModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var address = model.Address.ToEntity<Address>();
                address.CreatedOnUtc = DateTime.UtcNow;
                await _addressService.InsertAddressAsync(address);

                //fill entity from model
                var warehouse = model.ToEntity<Warehouse>();
                warehouse.AddressId = address.Id;

                await _shippingService.InsertWarehouseAsync(warehouse);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewWarehouse",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewWarehouse"), warehouse.Id), warehouse);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Warehouses.Added"));

                return continueEditing ? RedirectToAction("EditWarehouse", new { id = warehouse.Id }) : RedirectToAction("Warehouses");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareWarehouseModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> EditWarehouse(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a warehouse with the specified id
            var warehouse = await _shippingService.GetWarehouseByIdAsync(id);
            if (warehouse == null)
                return RedirectToAction("Warehouses");

            //prepare model
            var model = await _shippingModelFactory.PrepareWarehouseModelAsync(null, warehouse);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditWarehouse(WarehouseModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a warehouse with the specified id
            var warehouse = await _shippingService.GetWarehouseByIdAsync(model.Id);
            if (warehouse == null)
                return RedirectToAction("Warehouses");

            if (ModelState.IsValid)
            {
                var address = await _addressService.GetAddressByIdAsync(warehouse.AddressId) ??
                    new Address
                    {
                        CreatedOnUtc = DateTime.UtcNow
                    };
                address = model.Address.ToEntity(address);
                if (address.Id > 0)
                    await _addressService.UpdateAddressAsync(address);
                else
                    await _addressService.InsertAddressAsync(address);

                //fill entity from model
                warehouse = model.ToEntity(warehouse);

                warehouse.AddressId = address.Id;

                await _shippingService.UpdateWarehouseAsync(warehouse);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditWarehouse",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditWarehouse"), warehouse.Id), warehouse);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Warehouses.Updated"));

                return continueEditing ? RedirectToAction("EditWarehouse", warehouse.Id) : RedirectToAction("Warehouses");
            }

            //prepare model
            model = await _shippingModelFactory.PrepareWarehouseModelAsync(model, warehouse, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteWarehouse(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //try to get a warehouse with the specified id
            var warehouse = await _shippingService.GetWarehouseByIdAsync(id);
            if (warehouse == null)
                return RedirectToAction("Warehouses");

            await _shippingService.DeleteWarehouseAsync(warehouse);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteWarehouse",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteWarehouse"), warehouse.Id), warehouse);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.warehouses.Deleted"));

            return RedirectToAction("Warehouses");
        }

        #endregion

        #region Restrictions

        public virtual async Task<IActionResult> Restrictions()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _shippingModelFactory.PrepareShippingMethodRestrictionModelAsync(new ShippingMethodRestrictionModel());

            return View(model);
        }

        //we ignore this filter for increase RequestFormLimits
        [IgnoreAntiforgeryToken]
        //we use 2048 value because in some cases default value (1024) is too small for this action
        [RequestFormLimits(ValueCountLimit = 2048)]
        [HttpPost, ActionName("Restrictions")]
        public virtual async Task<IActionResult> RestrictionSave(ShippingMethodRestrictionModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageShippingSettings))
                return AccessDeniedView();

            var countries = await _stateProvinceService.GetAllStateProvinceAsync(showHidden: true);
            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();

            foreach (var shippingMethod in shippingMethods)
            {
                var formKey = "restrict_" + shippingMethod.Id;
                var stateProvinceIdsToRestrict = !StringValues.IsNullOrEmpty(form[formKey])
                    ? form[formKey].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList()
                    : new List<int>();

                foreach (var stateProvince in countries)
                {
                    var restrict = stateProvinceIdsToRestrict.Contains(stateProvince.Id);
                    var shippingMethodStateProvinceMappings =
                        await _shippingService.GetShippingMethodStateProvinceMappingAsync(shippingMethod.Id, stateProvince.Id);

                    if (restrict)
                    {
                        if (shippingMethodStateProvinceMappings.Any())
                            continue;

                        await _shippingService.InsertShippingMethodStateProvinceMappingAsync(new ShippingMethodStateProvinceMapping { StateProvinceId = stateProvince.Id, ShippingMethodId = shippingMethod.Id });
                        await _shippingService.UpdateShippingMethodAsync(shippingMethod);
                    }
                    else
                    {
                        if (!shippingMethodStateProvinceMappings.Any())
                            continue;

                        await _shippingService.DeleteShippingMethodStateProvinceMappingAsync(shippingMethodStateProvinceMappings.FirstOrDefault());
                        await _shippingService.UpdateShippingMethodAsync(shippingMethod);
                    }
                }
            }

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Shipping.Restrictions.Updated"));

            return RedirectToAction("Restrictions");
        }

        #endregion
    }
}