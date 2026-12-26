using Application.Common.Interfaces;
using Application.Configuration;
using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Payments.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Configuration;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Framework.Mvc;
using Microsoft.AspNetCore.Authorization;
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

        private static readonly HashSet<string> AllowedLogoMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/png", "image/jpeg", "image/jpg", "image/webp", "image/svg+xml", "image/gif"
        };
        private const long MaxLogoBytes = 2 * 1024 * 1024; // 2 MB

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
        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<PictureBinary> _pictureBinaryRepository;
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
            IRepository<Picture> pictureRepository,
            IRepository<PictureBinary> pictureBinaryRepository,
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
            _pictureRepository = pictureRepository;
            _pictureBinaryRepository = pictureBinaryRepository;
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

        private async Task<(bool Ok, int? PictureId, string? LogoUrl, string? Error)> TrySaveLogoAsync(IFormFile? logoFile, string slug, string title)
        {
            if (logoFile == null || logoFile.Length == 0)
                return (true, null, null, null);

            if (logoFile.Length > MaxLogoBytes)
                return (false, null, null, "حجم لوگوی درگاه پرداخت نباید بیشتر از ۲ مگابایت باشد.");

            var mimeType = (logoFile.ContentType ?? string.Empty).Trim().ToLowerInvariant();
            if (!AllowedLogoMimeTypes.Contains(mimeType))
                return (false, null, null, "فرمت لوگوی درگاه مجاز نیست. فرمت‌های مجاز: PNG، JPG، WEBP، SVG، GIF.");

            if (mimeType == "image/jpg")
                mimeType = "image/jpeg";

            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                await logoFile.CopyToAsync(ms);
                bytes = ms.ToArray();
            }

            var picture = new Picture
            {
                MimeType = mimeType,
                SeoFilename = $"payment-gateway-{slug}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                AltAttribute = string.IsNullOrWhiteSpace(title) ? "لوگوی درگاه پرداخت" : title.Trim(),
                TitleAttribute = string.IsNullOrWhiteSpace(title) ? "لوگوی درگاه پرداخت" : title.Trim(),
                IsNew = false,
                VirtualPath = string.Empty
            };

            await _pictureRepository.InsertAsync(picture, publishEvent: false);
            await _pictureBinaryRepository.InsertAsync(new PictureBinary
            {
                PictureId = picture.Id,
                BinaryData = bytes
            }, publishEvent: false);

            return (true, picture.Id, $"/api/pictures/{picture.Id}", null);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serves uploaded gateway logos directly from Admin Panel (:5004) for crisp preview thumbnails.
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> Logo(int id)
        {
            if (id <= 0)
                return NotFound();

            var pic = await _pictureRepository.GetByIdAsync(id);
            if (pic == null)
                return NotFound();

            var bin = (await _pictureBinaryRepository.GetAllAsync(q => q.Where(b => b.PictureId == id)))
                .FirstOrDefault();
            if (bin?.BinaryData == null || bin.BinaryData.Length == 0)
                return NotFound();

            return File(bin.BinaryData, string.IsNullOrWhiteSpace(pic.MimeType) ? "image/png" : pic.MimeType);
        }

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

        public virtual async Task<IActionResult> CreateMethod(string? preset = null)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var methods = await LoadDynamicMethodsAsync();
            var nextOrder = methods.Count > 0 ? methods.Max(m => m.DisplayOrder) + 1 : 1;

            var p = (preset ?? string.Empty).Trim().ToLowerInvariant();
            PaymentMethodConfig model = p switch
            {
                "snapppay" => new PaymentMethodConfig
                {
                    Title = "اسنپ‌پی (SnappPay)",
                    Description = "خرید اقساطی در ۴ قسط ماهانه بدون سود و کارمزد از طریق اسنپ‌پی",
                    Category = "installment",
                    ProviderType = "snapppay",
                    IsActive = true,
                    IsSandbox = true,
                    DisplayOrder = nextOrder,
                    BaseUrl = "https://api.snapppay.ir",
                    CallbackUrl = "/payment/callback/snapppay",
                    IconKey = "snapppay",
                    LogoUrl = "/images/checkout/snapppay.png",
                    InstallmentCount = 4,
                    InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه بدون پیش‌پرداخت و سود",
                    BnplPurchaseType = "bnpl",
                    MinOrderAmount = 100000m,
                    MaxOrderAmount = 1000000000m
                },
                "digipay" => new PaymentMethodConfig
                {
                    Title = "دیجی‌پی (DigiPay)",
                    Description = "خرید اعتباری و اقساطی ۴ ماهه بدون چک و ضامن از طریق درگاه دیجی‌پی",
                    Category = "installment",
                    ProviderType = "digipay",
                    IsActive = true,
                    IsSandbox = true,
                    DisplayOrder = nextOrder,
                    BaseUrl = "https://gateway.mydigipay.com",
                    CallbackUrl = "/payment/callback/digipay",
                    IconKey = "digipay",
                    LogoUrl = "/images/checkout/digipay.svg",
                    InstallmentCount = 4,
                    InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه با اعتبار دیجی‌پی",
                    BnplPurchaseType = "bnpl",
                    MinOrderAmount = 100000m,
                    MaxOrderAmount = 1000000000m
                },
                "torobpay" => new PaymentMethodConfig
                {
                    Title = "ترب‌پی (TorobPay)",
                    Description = "خرید اقساطی ۴ قسطه سریع و آسان از طریق سرویس اعتباری ترب‌پی",
                    Category = "installment",
                    ProviderType = "torobpay",
                    IsActive = true,
                    IsSandbox = true,
                    DisplayOrder = nextOrder,
                    BaseUrl = "https://api.torobpay.com",
                    CallbackUrl = "/payment/callback/torobpay",
                    IconKey = "torobpay",
                    LogoUrl = "/images/checkout/torobpay.svg",
                    InstallmentCount = 4,
                    InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه با اعتبار ترب‌پی",
                    BnplPurchaseType = "bnpl",
                    MinOrderAmount = 100000m,
                    MaxOrderAmount = 1000000000m
                },
                "installment" => new PaymentMethodConfig
                {
                    Category = "installment",
                    ProviderType = "snapppay",
                    IsActive = true,
                    IsSandbox = true,
                    DisplayOrder = nextOrder,
                    BaseUrl = "https://api.snapppay.ir",
                    CallbackUrl = "/payment/callback/bnpl",
                    IconKey = "snapppay",
                    InstallmentCount = 4,
                    InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه بدون پیش‌پرداخت",
                    BnplPurchaseType = "bnpl",
                    MinOrderAmount = 100000m,
                    MaxOrderAmount = 1000000000m
                },
                _ => new PaymentMethodConfig
                {
                    IsActive = true,
                    IsSandbox = true,
                    Category = "online_gateway",
                    ProviderType = "zarinpal",
                    DisplayOrder = nextOrder,
                    BaseUrl = "https://payment.zarinpal.com",
                    CallbackUrl = "/payment/callback",
                    IconKey = "bank",
                    InstallmentCount = 1
                }
            };

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateMethod(PaymentMethodConfig model, IFormFile? logoFile)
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

            var (logoOk, picId, uploadedUrl, logoErr) = await TrySaveLogoAsync(logoFile, uniqueId, model.Title);
            if (!logoOk)
            {
                ModelState.AddModelError(string.Empty, logoErr ?? "خطا در آپلود لوگوی درگاه.");
                return View(model);
            }

            model.Id = uniqueId;
            model.Title = model.Title.Trim();
            model.Description = (model.Description ?? string.Empty).Trim();
            model.Category = string.IsNullOrWhiteSpace(model.Category) ? "online_gateway" : model.Category.Trim();
            model.ProviderType = string.IsNullOrWhiteSpace(model.ProviderType) ? "custom" : model.ProviderType.Trim();
            model.SystemName = string.IsNullOrWhiteSpace(model.SystemName)
                ? $"Payments.{char.ToUpperInvariant(uniqueId[0])}{uniqueId[1..]}"
                : model.SystemName.Trim();
            model.MerchantId = (model.MerchantId ?? string.Empty).Trim();
            model.TerminalId = (model.TerminalId ?? string.Empty).Trim();
            model.ApiKey = (model.ApiKey ?? string.Empty).Trim();
            model.ClientId = (model.ClientId ?? string.Empty).Trim();
            model.ClientSecret = (model.ClientSecret ?? string.Empty).Trim();
            model.Username = (model.Username ?? string.Empty).Trim();
            model.Password = (model.Password ?? string.Empty).Trim();
            model.BaseUrl = string.IsNullOrWhiteSpace(model.BaseUrl)
                ? PaymentMethodConfig.GetDefaultBaseUrl(model.ProviderType)
                : model.BaseUrl.Trim();
            model.CallbackUrl = string.IsNullOrWhiteSpace(model.CallbackUrl)
                ? $"/payment/callback/{uniqueId}"
                : model.CallbackUrl.Trim();
            model.IconKey = string.IsNullOrWhiteSpace(model.IconKey) ? model.ProviderType : model.IconKey.Trim();
            model.InstallmentCount = model.Category == "installment" ? Math.Max(2, model.InstallmentCount) : 1;
            model.InstallmentSubtitle = (model.InstallmentSubtitle ?? string.Empty).Trim();
            model.BnplPurchaseType = string.IsNullOrWhiteSpace(model.BnplPurchaseType) ? "bnpl" : model.BnplPurchaseType.Trim();

            if (picId.HasValue && !string.IsNullOrWhiteSpace(uploadedUrl))
            {
                model.LogoPictureId = picId;
                model.LogoUrl = uploadedUrl;
            }
            else if (!string.IsNullOrWhiteSpace(model.LogoUrl))
            {
                model.LogoUrl = model.LogoUrl.Trim();
            }
            else
            {
                model.LogoUrl = PaymentMethodConfig.ResolveBuiltInLogo(model.ProviderType, model.IconKey);
            }

            if (model.ProviderType == "sandbox")
                model.IsSandbox = true;

            if (model.IsDefault)
            {
                foreach (var m in methods) m.IsDefault = false;
            }

            methods.Add(model);
            await SaveDynamicMethodsAsync(methods);

            _notificationService.SuccessNotification($"درگاه / روش پرداخت «{model.Title}» با موفقیت اضافه شد.");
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
        public virtual async Task<IActionResult> EditMethod(PaymentMethodConfig model, IFormFile? logoFile, bool removeLogo = false)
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

            var (logoOk, picId, uploadedUrl, logoErr) = await TrySaveLogoAsync(logoFile, item.Id, model.Title);
            if (!logoOk)
            {
                ModelState.AddModelError(string.Empty, logoErr ?? "خطا در آپلود لوگوی درگاه.");
                model.LogoPictureId = item.LogoPictureId;
                model.LogoUrl = item.LogoUrl;
                return View(model);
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
            item.CommissionPercent = model.CommissionPercent;
            item.MinOrderAmount = model.MinOrderAmount;
            item.MaxOrderAmount = model.MaxOrderAmount;
            item.MerchantId = (model.MerchantId ?? string.Empty).Trim();
            item.TerminalId = (model.TerminalId ?? string.Empty).Trim();
            item.ClientId = (model.ClientId ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(model.ClientSecret))
                item.ClientSecret = model.ClientSecret.Trim();
            if (!string.IsNullOrEmpty(model.ApiKey))
                item.ApiKey = model.ApiKey.Trim();
            item.Username = (model.Username ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(model.Password))
                item.Password = model.Password.Trim();
            item.BaseUrl = string.IsNullOrWhiteSpace(model.BaseUrl)
                ? PaymentMethodConfig.GetDefaultBaseUrl(item.ProviderType)
                : model.BaseUrl.Trim();
            item.CallbackUrl = string.IsNullOrWhiteSpace(model.CallbackUrl) ? item.CallbackUrl : model.CallbackUrl.Trim();
            item.IconKey = string.IsNullOrWhiteSpace(model.IconKey) ? item.ProviderType : model.IconKey.Trim();
            item.InstallmentCount = item.Category == "installment" ? Math.Max(2, model.InstallmentCount) : 1;
            item.InstallmentSubtitle = (model.InstallmentSubtitle ?? string.Empty).Trim();
            item.BnplPurchaseType = string.IsNullOrWhiteSpace(model.BnplPurchaseType) ? "bnpl" : model.BnplPurchaseType.Trim();

            if (picId.HasValue && !string.IsNullOrWhiteSpace(uploadedUrl))
            {
                item.LogoPictureId = picId;
                item.LogoUrl = uploadedUrl;
            }
            else if (removeLogo)
            {
                item.LogoPictureId = null;
                item.LogoUrl = PaymentMethodConfig.ResolveBuiltInLogo(item.ProviderType, item.IconKey);
            }
            else if (!string.IsNullOrWhiteSpace(model.LogoUrl) &&
                     !string.Equals(model.LogoUrl.Trim(), item.LogoUrl, StringComparison.OrdinalIgnoreCase))
            {
                item.LogoPictureId = null;
                item.LogoUrl = model.LogoUrl.Trim();
            }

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

        [RequestFormLimits(ValueCountLimit = 2048)]
        [HttpPost, ActionName("MethodRestrictions")]
        public virtual async Task<IActionResult> MethodRestrictionsSave(PaymentMethodsModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            var dynamicMethods = await LoadDynamicMethodsAsync();
            var legacyMethods = await _paymentMethodManager.LoadAllPaymentMethodsAsync();
            var systemNames = dynamicMethods.Select(m => m.SystemName)
                .Concat(legacyMethods.Select(pm => _paymentMethodManager.GetPaymentMethodSystemName(pm)))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var restrictionsMap = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
            foreach (var systemName in systemNames)
            {
                var formKey = "restrict_" + systemName;
                var ids = (!StringValues.IsNullOrEmpty(form[formKey])
                        ? form[formKey].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        : Array.Empty<string>())
                    .Select(x => int.TryParse(x.Trim(), out var v) ? v : 0)
                    .Where(v => v > 0)
                    .Distinct()
                    .ToList();
                restrictionsMap[systemName] = ids;
            }

            var settingKey = model?.StatePrevinceId > 0
                ? $"{PaymentModelFactory.PaymentRestrictionsSettingKey}.province.{model.StatePrevinceId}"
                : PaymentModelFactory.PaymentRestrictionsSettingKey;
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(restrictionsMap);
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == settingKey && s.StoreId == 0)))
                .FirstOrDefault();
            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = settingKey,
                    Value = json,
                    StoreId = 0,
                    CreatedOnUtc = DateTime.UtcNow
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }

            _notificationService.SuccessNotification("محدودیت‌های روش‌های پرداخت با موفقیت ذخیره شد.");

            return RedirectToAction("MethodRestrictions", new { id = model?.StatePrevinceId ?? 0 });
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
