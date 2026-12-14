using Application.Authentication.Interfaces;
using Application.Configuration;
using Application.Security;
using Framework.Mvc;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.ExternalAuthentication;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Customers;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class ExternalAuthenticationController : BaseAdminController
    {
        #region Fields

        private readonly ExternalAuthenticationSettings _externalAuthenticationSettings;
        private readonly IMultiFactorAuthenticationService _multiFactorAuthenticationService;
        private readonly IEventPublisher _eventPublisher;
        private readonly IExternalAuthenticationMethodModelFactory _externalAuthenticationMethodModelFactory;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;

        #endregion

        #region Ctor

        public ExternalAuthenticationController(ExternalAuthenticationSettings externalAuthenticationSettings,
            IMultiFactorAuthenticationService multiFactorAuthenticationService,
            IEventPublisher eventPublisher,
            IExternalAuthenticationMethodModelFactory externalAuthenticationMethodModelFactory,
            IPermissionService permissionService,
            ISettingService settingService)
        {
            _externalAuthenticationSettings = externalAuthenticationSettings;
            _multiFactorAuthenticationService = multiFactorAuthenticationService;
            _eventPublisher = eventPublisher;
            _externalAuthenticationMethodModelFactory = externalAuthenticationMethodModelFactory;
            _permissionService = permissionService;
            _settingService = settingService;
        }

        #endregion

        #region Methods

        public virtual async Task<IActionResult> Methods()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageExternalAuthenticationMethods))
                return AccessDeniedView();

            return RedirectToAction("ExternalMethods", "Authentication");
        }

        [HttpPost]
        public virtual async Task<IActionResult> Methods(ExternalAuthenticationMethodSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageExternalAuthenticationMethods))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _externalAuthenticationMethodModelFactory.PrepareExternalAuthenticationMethodListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> MethodUpdate(ExternalAuthenticationMethodModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageExternalAuthenticationMethods))
                return AccessDeniedView();

            var method = _multiFactorAuthenticationService.GetBySystemName(model.SystemName);


            if (!model.IsActive)
            {
                //mark as disabled
                _externalAuthenticationSettings.ActiveAuthenticationMethodSystemNames.Remove(model.SystemName);
                await _settingService.SaveSettingAsync(_externalAuthenticationSettings);
            }

            if (model.IsActive)
            {
                //mark as active (avoid duplicates)
                if (!_externalAuthenticationSettings.ActiveAuthenticationMethodSystemNames
                    .Contains(model.SystemName, StringComparer.OrdinalIgnoreCase))
                {
                    _externalAuthenticationSettings.ActiveAuthenticationMethodSystemNames.Add(model.SystemName);
                    await _settingService.SaveSettingAsync(_externalAuthenticationSettings);
                }
            }

            return new NullJsonResult();
        }

        #endregion
    }
}