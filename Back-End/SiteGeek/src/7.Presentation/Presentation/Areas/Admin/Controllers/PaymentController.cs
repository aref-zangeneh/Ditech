using Application.Common.Interfaces;
using Application.Configuration;
using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Payments.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Framework.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Directory;
using Presentation.Areas.Admin.Models.Payments;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Payment;
using System.Text.RegularExpressions;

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
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IRepository<Setting> _settingRepository;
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
            IRepository<Setting> settingRepository,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            PaymentSettings paymentSettings,
            ICityService cityService,
            IStateProvinceModelFactory stateProvinceModelFactory)
        {
            _statePrevinceService = countryService;
            _eventPublisher = eventPublisher;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _paymentModelFactory = paymentModelFactory;
            _paymentMethodManager = paymentMethodManager;
            _permissionService = permissionService;
            _settingService = settingService;
            _settingRepository = settingRepository;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _paymentSettings = paymentSettings;
            _cityService = cityService;
            _stateProvinceModelFactory = stateProvinceModelFactory;
        }

        #endregion

        #region Helpers

        private async Task<List<PaymentMethodConfig>> LoadDynamicMethodsAsync()
        {
            var allSettings = await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false);
            var existing = allSettings.FirstOrDefault();

            if (existing == null || string.IsNullOrWhiteSpace(existing.Value))
            {
                var defaults = PaymentMethodConfig.CreateDefaults();
                await SaveDynamicMethodsAsync(defaults);
                return defaults;
            }

            return PaymentMethodConfig.DeserializeOrDefault(existing.Value)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.Title)
                .ToList();
        }

        private async Task SaveDynamicMethodsAsync(List<PaymentMethodConfig> methods)
        {
            var ordered = methods
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.Title)
                .ToList();
            var json = PaymentMethodConfig.Serialize(ordered);

            var allSettings = await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false);
            var existing = allSettings.FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = PaymentMethodConfig.SettingKey,
                    Value = json,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }
        }

        private static string NormalizeId(string raw, string fallback)
        {
            var cleaned = Regex.Replace((raw ?? string.Empty).Trim().ToLowerInvariant(), @"[^a-z0-9_\-]+", "-").Trim('-');
            return string.IsNullOrWhiteSpace(cleaned) ? fallback : cleaned;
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

            var methods = await LoadDynamicMethodsAsync();
            return View(methods);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Methods(PaymentMethodSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return await AccessDeniedDataTablesJson();

            var model = await _paymentModelFactory.PreparePaymentMethodListModelAsync(searchModel);
            return Json(model);
        }

        public virtual async Task<IActionResult> CreateMethod()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var nextOrder = methods.Count > 0 ? methods.Max(m => m.DisplayOrder) + 1 : 1;

            var model = new PaymentMethodConfig
            {
                IsActive = true,
                IsSandbox = false,
                Category = "online_gateway",
                ProviderType = "zarinpal",
                DisplayOrder = nextOrder,
                CallbackUrl = "/payment/callback",
                IconKey = "bank"
            };
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateMethod(PaymentMethodConfig model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "عنوان روش پرداخت الزامی است.");
                return View(model);
            }

            var methods = await LoadDynamicMethodsAsync();
            var baseId = NormalizeId(string.IsNullOrWhiteSpace(model.Id) ? model.ProviderType : model.Id, $"gateway-{methods.Count + 1}");
            var uniqueId = baseId;
            var suffix = 2;
            while (methods.Any(m => m.Id.Equals(uniqueId, StringComparison.OrdinalIgnoreCase)))
            {
                uniqueId = $"{baseId}-{suffix++}";
            }

            model.Id = uniqueId;
            model.Title = model.Title.Trim();
            model.Description = (model.Description ?? string.Empty).Trim();
            model.SystemName = string.IsNullOrWhiteSpace(model.SystemName)
                ? $"Payments.{char.ToUpperInvariant(uniqueId[0])}{uniqueId[1..]}"
                : model.SystemName.Trim();
            model.MerchantId = (model.MerchantId ?? string.Empty).Trim();
            model.Username = (model.Username ?? string.Empty).Trim();
            model.Password = (model.Password ?? string.Empty).Trim();
            model.CallbackUrl = string.IsNullOrWhiteSpace(model.CallbackUrl) ? $"/payment/callback/{uniqueId}" : model.CallbackUrl.Trim();
            model.IconKey = string.IsNullOrWhiteSpace(model.IconKey) ? model.ProviderType : model.IconKey.Trim();

            if (model.ProviderType == "sandbox")
                model.IsSandbox = true;

            if (model.IsDefault)
            {
                foreach (var m in methods) m.IsDefault = false;
            }

            methods.Add(model);
            await SaveDynamicMethodsAsync(methods);

            _notificationService.SuccessNotification($"روش پرداخت «{model.Title}» با موفقیت اضافه شد.");
            return RedirectToAction(nameof(Methods));
        }

        public virtual async Task<IActionResult> EditMethod(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                _notificationService.ErrorNotification("روش پرداخت مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Methods));
            }

            return View(item);
        }

        [HttpPost]
        public virtual async Task<IActionResult> EditMethod(PaymentMethodConfig model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "عنوان روش پرداخت الزامی است.");
                return View(model);
            }

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(model.Id, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                _notificationService.ErrorNotification("روش پرداخت مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Methods));
            }

            item.Title = model.Title.Trim();
            item.Description = (model.Description ?? string.Empty).Trim();
            item.SystemName = string.IsNullOrWhiteSpace(model.SystemName) ? item.SystemName : model.SystemName.Trim();
            item.Category = string.IsNullOrWhiteSpace(model.Category) ? item.Category : model.Category.Trim();
            item.ProviderType = string.IsNullOrWhiteSpace(model.ProviderType) ? item.ProviderType : model.ProviderType.Trim();
            item.IsActive = model.IsActive;
            item.IsSandbox = item.ProviderType == "sandbox" ? true : model.IsSandbox;
            item.DisplayOrder = model.DisplayOrder;
            item.AdditionalFee = model.AdditionalFee;
            item.MinOrderAmount = model.MinOrderAmount;
            item.MaxOrderAmount = model.MaxOrderAmount;
            item.MerchantId = (model.MerchantId ?? string.Empty).Trim();
            item.Username = (model.Username ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(model.Password))
                item.Password = model.Password.Trim();
            item.CallbackUrl = string.IsNullOrWhiteSpace(model.CallbackUrl) ? item.CallbackUrl : model.CallbackUrl.Trim();
            item.IconKey = string.IsNullOrWhiteSpace(model.IconKey) ? item.ProviderType : model.IconKey.Trim();

            if (model.IsDefault)
            {
                foreach (var m in methods) m.IsDefault = false;
                item.IsDefault = true;
            }
            else
            {
                item.IsDefault = false;
            }

            await SaveDynamicMethodsAsync(methods);

            _notificationService.SuccessNotification($"تنظیمات «{item.Title}» با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Methods));
        }

        [HttpPost]
        public virtual async Task<IActionResult> ToggleMethod(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                await SaveDynamicMethodsAsync(methods);
                _notificationService.SuccessNotification(
                    item.IsActive
                        ? $"روش پرداخت «{item.Title}» فعال شد."
                        : $"روش پرداخت «{item.Title}» غیرفعال شد.");
            }

            return RedirectToAction(nameof(Methods));
        }

        [HttpPost]
        public virtual async Task<IActionResult> ToggleSandboxMode(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (item != null && item.ProviderType != "sandbox")
            {
                item.IsSandbox = !item.IsSandbox;
                await SaveDynamicMethodsAsync(methods);
                _notificationService.SuccessNotification(
                    item.IsSandbox
                        ? $"درگاه «{item.Title}» روی حالت سندباکس (تست) قرار گرفت."
                        : $"درگاه «{item.Title}» روی حالت واقعی (Production) قرار گرفت.");
            }

            return RedirectToAction(nameof(Methods));
        }

        [HttpPost]
        public virtual async Task<IActionResult> SetDefaultMethod(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                foreach (var m in methods) m.IsDefault = false;
                item.IsDefault = true;
                item.IsActive = true;
                await SaveDynamicMethodsAsync(methods);
                _notificationService.SuccessNotification($"«{item.Title}» به‌عنوان روش پرداخت پیش‌فرض فروشگاه انتخاب شد.");
            }

            return RedirectToAction(nameof(Methods));
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteMethod(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                methods.Remove(item);
                await SaveDynamicMethodsAsync(methods);
                _notificationService.SuccessNotification($"روش پرداخت «{item.Title}» با موفقیت حذف شد.");
            }

            return RedirectToAction(nameof(Methods));
        }

        [HttpPost]
        public virtual async Task<IActionResult> MethodUpdate(PaymentMethodModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            if (!model.IsActive)
            {
                _paymentSettings.ActivePaymentMethodSystemNames.Remove(model.SystemName);
                await _settingService.SaveSettingAsync(_paymentSettings);
            }
            else
            {
                if (!_paymentSettings.ActivePaymentMethodSystemNames.Contains(model.SystemName))
                {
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
            }

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Payment.MethodRestrictions.Updated"));

            return RedirectToAction("MethodRestrictions");
        }

        public virtual async Task<IActionResult> MethodRestrictionStatePrevinces()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return AccessDeniedView();

            var model = await _stateProvinceModelFactory.PrepareStateProvinceSearchModelAsync(new StateProvinceSearchModel());
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> StateProvinceList(StateProvinceSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCountries))
                return await AccessDeniedDataTablesJson();

            var model = await _stateProvinceModelFactory.PrepareStateProvinceListModelAsync(searchModel);
            return Json(model);
        }

        #endregion
    }
}
