using Application.Configuration;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.OneTimePassword;
using Application.Security;
using Framework;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Models.OneTimePassword;
using SharedKernel.Settings.Authentication;

namespace Presentation.Areas.Admin.Controllers
{
    [Area(AreaNames.ADMIN)]
    public class OneTimePasswordController : BaseAdminController
    {
        private readonly OneTimePasswordSettings _oneTimePasswordSettings;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IOneTimePasswordAuthenticationService _oneTimePasswordAuthenticationService;

        public OneTimePasswordController(
            OneTimePasswordSettings oneTimePasswordSettings,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IOneTimePasswordAuthenticationService oneTimePasswordAuthenticationService)
        {
            _oneTimePasswordSettings = oneTimePasswordSettings;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _oneTimePasswordAuthenticationService = oneTimePasswordAuthenticationService;
        }

        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync("ManageMultifactorAuthenticationMethods"))
                return AccessDeniedView();

            var model = new ConfigurationModel
            {
                APIKey = _oneTimePasswordSettings.APIKey,
                TemplateName = _oneTimePasswordSettings.TemplateName,
                CodeLength = _oneTimePasswordSettings.CodeLength,
                CodeValidationTimeout = _oneTimePasswordSettings.CodeValidationTimeout,
                TestMode = _oneTimePasswordSettings.TestMode,
                TestCode = _oneTimePasswordSettings.TestCode,
                CustomerRegistrationEmailDomain = _oneTimePasswordSettings.CustomerRegistrationEmailDomain
            };

            return View("~/Areas/Admin/Views/OneTimePassword/Configure.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync("ManageMultifactorAuthenticationMethods"))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return await Configure();

            _oneTimePasswordSettings.APIKey = model.APIKey;
            _oneTimePasswordSettings.TemplateName = model.TemplateName;
            _oneTimePasswordSettings.CodeLength = model.CodeLength;
            _oneTimePasswordSettings.CodeValidationTimeout = model.CodeValidationTimeout;
            _oneTimePasswordSettings.TestMode = model.TestMode;
            _oneTimePasswordSettings.TestCode = model.TestCode;
            _oneTimePasswordSettings.CustomerRegistrationEmailDomain = model.CustomerRegistrationEmailDomain;

            await _settingService.SaveSettingAsync(_oneTimePasswordSettings);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        public IActionResult LoginForm(string returnUrl)
        {
            return View("~/Areas/Admin/Views/OneTimePassword/PublicInfo.cshtml", new OneTimePasswordLoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(OneTimePasswordLoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Phone number is required.");
                return View("~/Areas/Admin/Views/OneTimePassword/PublicInfo.cshtml", model);
            }
            await _oneTimePasswordAuthenticationService.SendAuthenticationCodeAsync(model.PhoneNumber);
            model.Step = "verify";
            return View("~/Areas/Admin/Views/OneTimePassword/PublicInfo.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Verify(OneTimePasswordLoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.PhoneNumber) || string.IsNullOrWhiteSpace(model.Code))
            {
                ModelState.AddModelError("Code", "Phone number and code are required.");
                model.Step = "verify";
                return View("~/Areas/Admin/Views/OneTimePassword/PublicInfo.cshtml", model);
            }
            var result = await _oneTimePasswordAuthenticationService.AuthenticateAsync(model.PhoneNumber, model.Code);
            if (result.Succeeded)
            {
                _notificationService.SuccessNotification("Authentication successful.");
                // Redirect to returnUrl or dashboard
                if (!string.IsNullOrEmpty(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("Code", string.Join("; ", result.ErrorMessages));
                model.Step = "verify";
                return View("~/Areas/Admin/Views/OneTimePassword/PublicInfo.cshtml", model);
            }
        }
    }
}