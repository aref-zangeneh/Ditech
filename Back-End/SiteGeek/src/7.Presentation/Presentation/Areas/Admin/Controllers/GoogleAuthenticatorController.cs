using Application.Authentication.MultiFactor;
using Application.Authentication.MultiFactor.Models;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Security;
using Domain;
using Framework;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Areas.Admin.Controllers
{
    [Area(AreaNames.ADMIN)]
    public class GoogleAuthenticatorController : BaseAdminController
    {
        private readonly GoogleAuthenticatorService _googleAuthenticatorService;
        private readonly GoogleAuthenticatorSettings _googleAuthenticatorSettings;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IWorkContext _workContext;

        public GoogleAuthenticatorController(GoogleAuthenticatorService googleAuthenticatorService,
            GoogleAuthenticatorSettings googleAuthenticatorSettings,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IWorkContext workContext)
        {
            _googleAuthenticatorService = googleAuthenticatorService;
            _googleAuthenticatorSettings = googleAuthenticatorSettings;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _workContext = workContext;
        }

        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync("ManageMultifactorAuthenticationMethods"))
                return AccessDeniedView();

            var model = new ConfigurationModel
            {
                QRPixelsPerModule = _googleAuthenticatorSettings.QRPixelsPerModule,
                BusinessPrefix = _googleAuthenticatorSettings.BusinessPrefix
            };
            // TODO: Add HideSearchBlock if needed
            return View("~/Areas/Admin/Views/GoogleAuthenticator/Configure.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync("ManageMultifactorAuthenticationMethods"))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return await Configure();

            _googleAuthenticatorSettings.QRPixelsPerModule = model.QRPixelsPerModule;
            _googleAuthenticatorSettings.BusinessPrefix = model.BusinessPrefix;
            await _settingService.SaveSettingAsync(_googleAuthenticatorSettings);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        [HttpPost]
        public async Task<IActionResult> GoogleAuthenticatorList(GoogleAuthenticatorSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync("ManageMultifactorAuthenticationMethods"))
                return AccessDeniedView();

            var configurations = await _googleAuthenticatorService.GetPagedConfigurationsAsync(searchModel.Email,
                searchModel.Page - 1, searchModel.PageSize);
            var model = configurations.Select(configuration => new GoogleAuthenticatorModel
            {
                Id = configuration.Id, // Map Id
                Customer = configuration.Customer,
                SecretKey = configuration.SecretKey
            }).ToList();

            return Json(model);
        }

        [HttpPost]
        public async Task<IActionResult> GoogleAuthenticatorDelete(GoogleAuthenticatorModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var configuration = await _googleAuthenticatorService.GetConfigurationByIdAsync(model.Id);
            if (configuration != null)
            {
                await _googleAuthenticatorService.DeleteConfigurationAsync(configuration);
            }
            // TODO: Remove customer attribute if needed
            return Ok();
        }
    }
}