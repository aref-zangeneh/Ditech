using Application.Logging;
using Application.Security;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;

namespace Presentation.Areas.Admin.Components
{
    /// <summary>
    /// Represents a view component that displays the SiteGeek news
    /// </summary>
    public class EntityLogSectionViewComponent : ViewComponent
    {
        #region Fields

        private readonly IHomeModelFactory _homeModelFactory;
        private readonly IPermissionService _permissionService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly IActivityLogModelFactory _activityLogModelFactory;
        #endregion

        #region Ctor

        public EntityLogSectionViewComponent(IHomeModelFactory homeModelFactory, IPermissionService permissionService, IActivityLogModelFactory activityLogModelFactory, ICustomerActivityService customerActivityService)
        {
            _homeModelFactory = homeModelFactory;
            _permissionService = permissionService;
            _customerActivityService = customerActivityService;
            _activityLogModelFactory = activityLogModelFactory;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke view component
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the view component result
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync(string entityName, int entityValue, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            //if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageActivityLog))
            //    return await AccessDeniedDataTablesJson();

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageActivityLog))
                return Content("");

            var activityLogs = await _customerActivityService.GetAllActivitiesAsync(entityName: entityName, entityId: entityValue, pageSize: pageSize, pageIndex: pageIndex);

            var model = await _activityLogModelFactory.PrepareActivityLogsModelAsync(activityLogs.ToList());

            return View(model);
        }

        #endregion
    }
}