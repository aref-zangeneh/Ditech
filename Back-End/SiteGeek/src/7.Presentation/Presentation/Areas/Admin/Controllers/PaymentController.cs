using Application.Common.Interfaces;
using Application.Configuration;
using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Payments.Interfaces;
using Application.Security;
using Domain;
using Framework.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Directory;
using Presentation.Areas.Admin.Models.Payments;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Payment;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class PaymentController : BaseAdminController
    {
        #region Fields

        private readonly IStateProvinceService _statePrevinceService;
        private readonly ICityService _cityService;
        private readonly IEventPublisher _eventPublisher;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPaymentModelFactory _paymentModelFactory;
        private readonly IPaymentMethodManager _paymentMethodManager;
        private readonly IPaymentMethod _paymentMethod;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly PaymentSettings _paymentSettings;
        private readonly IStateProvinceModelFactory _stateProvinceModelFactory;

        #endregion

        #region Ctor

        public PaymentController(IStateProvinceService countryService,
            IEventPublisher eventPublisher,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPaymentModelFactory paymentModelFactory,
            IPaymentMethodManager paymentMethodManager,
            IPermissionService permissionService,
            ISettingService settingService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            PaymentSettings paymentSettings,
            ICityService cityService,
            IStateProvinceModelFactory stateProvinceModelFactory,
            IPaymentMethod paymentMethod)
        {
            _statePrevinceService = countryService;
            _eventPublisher = eventPublisher;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _paymentModelFactory = paymentModelFactory;
            _paymentMethodManager = paymentMethodManager;
            _permissionService = permissionService;
            _settingService = settingService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _paymentSettings = paymentSettings;
            _cityService = cityService;
            _stateProvinceModelFactory = stateProvinceModelFactory;
            _paymentMethod = paymentMethod;
        }

        #endregion

        #region Methods  

        public virtual IActionResult PaymentMethods()
        {
            return RedirectToAction("Methods");
        }

        public virtual async Task<IActionResult> Methods(bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            //prepare model
            var model = await _paymentModelFactory.PreparePaymentMethodsModelAsync(new PaymentMethodsModel());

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
        public virtual async Task<IActionResult> Methods(PaymentMethodSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _paymentModelFactory.PreparePaymentMethodListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> MethodUpdate(PaymentMethodModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var pm = await _paymentMethodManager.LoadPaymentMethodBySystemNameAsync(model.SystemName);
            if (!model.IsActive)
            {
                //mark as disabled
                _paymentSettings.ActivePaymentMethodSystemNames.Remove(model.SystemName);
                await _settingService.SaveSettingAsync(_paymentSettings);
            }

            else
            {
                if (model.IsActive)
                {
                    //mark as active
                    _paymentSettings.ActivePaymentMethodSystemNames.Add(model.SystemName);
                    await _settingService.SaveSettingAsync(_paymentSettings);
                }
            }

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> MethodRestrictions(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            //prepare model
            var item = new PaymentMethodsModel()
            {
                StatePrevinceId = id
            };
            var model = await _paymentModelFactory.PreparePaymentMethodsModelAsync(item);

            return View(model);
        }

        [IgnoreAntiforgeryToken]
        [RequestFormLimits(ValueCountLimit = 2048)]
        [HttpPost, ActionName("MethodRestrictions")]
        public virtual async Task<IActionResult> MethodRestrictionsSave(PaymentMethodsModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var paymentMethods = await _paymentMethodManager.LoadAllPaymentMethodsAsync();
            var cities = await _cityService.GetCitiesAsync(showHidden: true);

            foreach (var pm in paymentMethods)
            {
                var systemName = _paymentMethodManager.GetPaymentMethodSystemName(pm);
                var formKey = "restrict_" + systemName;
                var cityIdsToRestrict = (!StringValues.IsNullOrEmpty(form[formKey])
                        ? form[formKey].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList()
                        : new List<string>())
                    .Select(x => Convert.ToInt32(x)).ToList();

                var newCityIds = new List<int>();
                foreach (var c in cities)
                {
                    if (cityIdsToRestrict.Contains(c.Id))
                    {
                        newCityIds.Add(c.Id);
                    }
                }

                var settingKey = string.Format(SiteGeekPaymentDefaults.RestrictedCountriesSettingName, systemName);

                var currentCity = await _settingService.GetSettingByKeyAsync<string>(settingKey);
                var currentCityIds = Array.ConvertAll(currentCity.Split(','), s => int.Parse(s == "" ? "0" : s));

                var oldCities = await _cityService.GetCitiesAsync();
                var newCities = await _cityService.GetCitiesByIdsAsync(newCityIds.ToArray());

                foreach (var oldItem in oldCities)
                {
                    foreach (var newItem in newCities.Where(x => x.StateProvinceId != oldItem.StateProvinceId))
                    {
                        newCityIds.Add(oldItem.Id);
                    }
                }

                // Save restricted cities logic here (implement as needed in your integrated system)
                // await _paymentMethodManager.SaveRestrictedCitiesAsync(pm, newCityIds);
            }

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Payment.MethodRestrictions.Updated"));

            return RedirectToAction("MethodRestrictions");
        }

        public virtual async Task<IActionResult> MethodRestrictionStatePrevinces()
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

        #endregion
    }
}