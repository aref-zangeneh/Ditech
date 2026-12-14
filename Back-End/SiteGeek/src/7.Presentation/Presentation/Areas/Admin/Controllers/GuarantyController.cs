using Application.Configuration;
using Application.Guaranties;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Guaranties;
using Domain.Interfaces.Infrastructure;
using Framework.Controllers;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Guaranties;

namespace Presentation.Areas.Admin.Controllers
{
    public class GuarantyController : BaseAdminController
    {
        private readonly IGuarantyService _guarantyService;
        private readonly IPermissionService _permissionService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IWorkContext _workContext;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IGuarantyModelFactory _guarantyModelFactory;

        public GuarantyController(IGuarantyService guarantyServices, IPermissionService permissionService,
           ICustomerActivityService customerActivityService,
            ILocalizationService localizationService, INotificationService notificationService,
            IWorkContext workContext, IStaticCacheManager staticCacheManager,
            ISettingService settingService, IStoreContext storeContext, IGuarantyModelFactory guarantyModelFactory)
        {
            _guarantyService = guarantyServices;
            _permissionService = permissionService;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _workContext = workContext;
            _settingService = settingService;
            _storeContext = storeContext;
            _guarantyModelFactory = guarantyModelFactory;
            //_staticCacheManager = staticCacheManager;
        }

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            //var model = await _guarantySettings.GetAllGuarantysAsync();
            //if (model == null)
            var model = await _guarantyModelFactory.PrepareGuarantySearchModelAsync(new GuarantySearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(GuarantySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _guarantyModelFactory.PrepareParentGuarantyListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ChildList(GuarantySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _guarantyModelFactory.PrepareChildGuarantyListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            //prepare model
            var model = await _guarantyModelFactory.PrepareGuarantyModelAsync(new GuarantyModel(), null);

            List<SelectListItem> selectListItems = new List<SelectListItem>();
            selectListItems.Add(new SelectListItem()
            {
                Selected = true,
                Text = "",
                Value = null
            });
            foreach (var guarantyItem in await _guarantyService.GetParentGuarantiesAsync())
            {
                selectListItems.Add(new SelectListItem()
                {
                    Text = guarantyItem.Name,
                    Value = guarantyItem.Id.ToString()
                });
            }
            model.ParentCategories = selectListItems;

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Create(GuarantyModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var guaranty = model.ToEntity<Guaranty>();
                guaranty.LogoId = model.LogoId > 0 ? model.LogoId : null;

                await _guarantyService.InsertGuarantyAsync(guaranty);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Guarantys.Added"));

                await _customerActivityService.InsertActivityAsync("CreateGuaranty",
                string.Format(await _localizationService.GetResourceAsync
                ("ActivityLog.CreateGuaranty"), !string.IsNullOrEmpty(guaranty.Name) ? guaranty.Name : "خالی", guaranty.Id), guaranty);

                return continueEditing ? RedirectToAction("Edit", new { id = guaranty.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _guarantyModelFactory.PrepareGuarantyModelAsync(model, null);
            //await _staticCacheManager.ClearAsync();
            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id, bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            //try to get an guaranty with the id
            var guaranty = await _guarantyService.GetGuarantyByIdAsync(id);
            if (guaranty == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _guarantyModelFactory.PrepareGuarantyModelAsync(null, guaranty);

            List<SelectListItem> selectListItems = new List<SelectListItem>();
            selectListItems.Add(new SelectListItem()
            {
                Selected = true,
                Text = "",
                Value = null
            });
            var parentGuaranties = await _guarantyService.GetParentGuarantiesAsync();
            foreach (var guarantyItem in parentGuaranties.Where(c => c.Id != id))
            {
                selectListItems.Add(new SelectListItem()
                {
                    Text = guarantyItem.Name,
                    Value = guarantyItem.Id.ToString()
                });
            }
            model.ParentCategories = selectListItems;

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Edit(GuarantyModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            //try to get an guaranty with the specified id
            var guaranty = await _guarantyService.GetGuarantyByIdAsync(model.Id);
            if (guaranty == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                guaranty = model.ToEntity(guaranty);
                guaranty.LogoId = model.LogoId > 0 ? model.LogoId : null;

                await _guarantyService.UpdateGuarantyAsync(guaranty);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Guarantys.Updated"));

                return continueEditing ? RedirectToAction("Edit", new { id = guaranty.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _guarantyModelFactory.PrepareGuarantyModelAsync(model, guaranty);

            //if we got this far, something failed, redisplay form
            return View(model);
        }


        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageGuaranties))
                return AccessDeniedView();

            //try to get an email account with the specified id
            var guaranty = await _guarantyService.GetGuarantyByIdAsync(id);
            if (guaranty == null)
                return RedirectToAction("List");

            try
            {
                var result = await _guarantyService.DeleteGuarantyAsync(guaranty);
                if (result.Item1)
                {
                    //activity log
                    await _customerActivityService.InsertActivityAsync("DeleteGuaranty",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteGuaranty"), guaranty.Id
                        , !string.IsNullOrEmpty(guaranty.Name) ? guaranty.Name : "بی‌نام"), guaranty);

                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync(result.Item2));

                    return RedirectToAction("List");
                }
                else
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync(result.Item2));
                    return RedirectToAction("Edit", new { id = guaranty.Id });
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("Edit", new { id = guaranty.Id });
            }
        }
    }
}
