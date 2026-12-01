using Application.Common.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Seo;
using Domain;
using Domain.Entities.Seo;
using Framework.Mvc;
using Framework.Mvc.ModelBinding;
using Framework.Validators;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Controllers
{
    public class UrlRedirectController : BaseAdminController
    {
        private readonly IUrlRecordService _urlRecordService;
        private readonly IPermissionService _permissionService;
        private readonly IUrlRedirectModelFactory _urlRedirectModelFactory;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;

        public UrlRedirectController(IUrlRecordService urlRecordService, IPermissionService permissionService, IUrlRedirectModelFactory urlRedirectModelFactory, ICustomerActivityService customerActivityService, ILocalizationService localizationService, INotificationService notificationService, IGenericAttributeService genericAttributeService, IWorkContext workContext)
        {
            _urlRecordService = urlRecordService;
            _permissionService = permissionService;
            _urlRedirectModelFactory = urlRedirectModelFactory;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
        }

        public async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageUrlRedirect))
                return AccessDeniedView();

            var model = await _urlRedirectModelFactory.PrepareUrlRedirectSearchModelAsync(new UrlRedirectSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(UrlRedirectSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageUrlRedirect))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _urlRedirectModelFactory.PrepareUrlRedirectListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create([Validate] UrlRedirectModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageUrlRedirect))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return ErrorJson(ModelState.SerializeErrors());

            var urlRedirect = model.ToEntity<UrlRedirect>();

            var isAnyUrl = await _urlRecordService.AnyUrlRedirectAsync
                (x => x.OldUrl == model.OldUrl
                || x.OldUrl == model.NewUrl
                || x.NewUrl == model.OldUrl);

            if (isAnyUrl)
            {
                //_notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Configuration.UrlRedirect.IsExistUrl"));
                return ErrorJson(string.Format(await _localizationService.GetResourceAsync("Admin.Configuration.UrlRedirect.IsExistUrl"), model.OldUrl));
            }

            await _urlRecordService.InsertUrlRedirectAsync(urlRedirect);

            //activity log
            await _customerActivityService.InsertActivityAsync("AddNewUrlRedirect",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewUrlRedirect"), urlRedirect.Id), urlRedirect);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.UrlRedirect.Added"));

            return Json(new { Result = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Update([Validate] UrlRedirectModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageUrlRedirect))
                return AccessDeniedView();

            var urlRedirect = await _urlRecordService.GetUrlRedirectByIdAsync(model.Id);
            if (urlRedirect == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                urlRedirect = model.ToEntity(urlRedirect);

                var isAnyUrl = await _urlRecordService.AnyUrlRedirectAsync
                (x => (x.OldUrl == model.OldUrl
                || x.NewUrl == model.NewUrl
                || x.OldUrl == model.NewUrl
                || x.NewUrl == model.OldUrl) && x.Id != model.Id);

                if (isAnyUrl)
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Configuration.UrlRedirect.IsExistUrl"));
                    return View(model);
                }

                await _urlRecordService.UpdateUrlRedirectAsync(urlRedirect);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditUrlRedirect",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditUrlRedirect"), urlRedirect.Id), urlRedirect);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.UrlRedirects.Updated"));

                return new NullJsonResult();
            }

            //prepare model
            model = await _urlRedirectModelFactory.PrepareUrlRedirectModelAsync(model, urlRedirect, true);

            //if we got this far, something failed, redisplay form
            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageUrlRedirect))
                return AccessDeniedView();

            //try to get a gift card with the specified id
            var urlRedirect = await _urlRecordService.GetUrlRedirectByIdAsync(id);
            if (urlRedirect == null)
                return RedirectToAction("List");

            await _urlRecordService.DeleteUrlRedirectAsync(urlRedirect);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteUrlRedirect",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteUrlRedirect"), urlRedirect.NewUrl), urlRedirect);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.UrlRedirect.Deleted"));

            return new NullJsonResult();
        }
    }
}
