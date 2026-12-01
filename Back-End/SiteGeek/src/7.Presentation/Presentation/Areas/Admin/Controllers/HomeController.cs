using Application.Common.Interfaces;
using Application.Configuration;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Orders.Interfaces;
using Application.Security;
using Domain;
using Framework.Models.DataTables;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Common;
using Presentation.Areas.Admin.Models.Home;
using SharedKernel.Defaults;
using SharedKernel.Settings.Common;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class HomeController : BaseAdminController
    {
        #region Fields

        private readonly AdminAreaSettings _adminAreaSettings;
        private readonly ICommonModelFactory _commonModelFactory;
        private readonly IHomeModelFactory _homeModelFactory;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly IGiftCardService _giftCardService;

        #endregion

        #region Ctor

        public HomeController(AdminAreaSettings adminAreaSettings,
            ICommonModelFactory commonModelFactory,
            IHomeModelFactory homeModelFactory,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            IGiftCardService giftCardService)
        {
            _adminAreaSettings = adminAreaSettings;
            _commonModelFactory = commonModelFactory;
            _homeModelFactory = homeModelFactory;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _workContext = workContext;
            _genericAttributeService = genericAttributeService;
            _giftCardService = giftCardService;
        }

        #endregion

        #region Methods
        public virtual async Task<IActionResult> Index()
        {
            var x = _giftCardService.GenerateGiftCardCode();
            //display a warning to a store owner if there are some error
            var hideCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.HideConfigurationStepsAttribute);

            var closeCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.CloseConfigurationStepsAttribute);

            if ((hideCard || closeCard) && await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMaintenance))
            {
                var warnings = await _commonModelFactory.PrepareSystemWarningModelsAsync();
                if (warnings.Any(warning => warning.Level == SystemWarningLevel.Fail ||
                                            warning.Level == SystemWarningLevel.CopyrightRemovalKey ||
                                            warning.Level == SystemWarningLevel.Warning))
                    _notificationService.WarningNotification(
                        string.Format(await _localizationService.GetResourceAsync("Admin.System.Warnings.Errors"),
                        Url.Action("Warnings", "Common")),
                        //do not encode URLs
                        false);
            }

            //progress of localozation 
            var progress = await _genericAttributeService.GetAttributeAsync<string>(await _workContext.GetWorkingLanguageAsync(), SiteGeekCommonDefaults.LanguagePackProgressAttribute);
            if (!string.IsNullOrEmpty(progress))
            {
                var locale = await _localizationService.GetResourceAsync("Admin.Configuration.LanguagePackProgressMessage");
                _notificationService.SuccessNotification(string.Format(locale, progress, ""), false);
                await _genericAttributeService.SaveAttributeAsync(await _workContext.GetWorkingLanguageAsync(), SiteGeekCommonDefaults.LanguagePackProgressAttribute, string.Empty);
            }

            //prepare model
            var model = await _homeModelFactory.PrepareDashboardModelAsync(new DashboardModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SiteGeekNewsHideAdv()
        {
            _adminAreaSettings.HideAdvertisementsOnAdminArea = !_adminAreaSettings.HideAdvertisementsOnAdminArea;
            await _settingService.SaveSettingAsync(_adminAreaSettings);

            return Content("Setting changed");
        }

        public virtual async Task<IActionResult> GetOrderAverage()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PrepareOrderAverageModelAsync(model);
            return PartialView("Table", model);
        }

        public virtual async Task<IActionResult> GetBestsellersBriefReportByAmount()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PrepareBestsellersBriefReportByAmountModelAsync(model);
            return PartialView("Table", model);
        }

        public virtual async Task<IActionResult> GetBestsellersBriefReportByQuantity()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PrepareBestsellersBriefReportByQuantityModelAsync(model);
            return PartialView("Table", model);
        }

        public virtual async Task<IActionResult> GetLatestOrders()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PrepareLatestOrdersModelAsync(model);
            return PartialView("Table", model);
        }

        public virtual async Task<IActionResult> GetOrderIncomplete()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PrepareOrderIncompleteModelAsync(model);
            return PartialView("Table", model);
        }

        public virtual async Task<IActionResult> GetPopularSearchTerm()
        {
            var model = new DataTablesModel();
            model = await _homeModelFactory.PreparePopularSearchTermReportModelAsync(model);
            return PartialView("Table", model);
        }

        #endregion
    }
}