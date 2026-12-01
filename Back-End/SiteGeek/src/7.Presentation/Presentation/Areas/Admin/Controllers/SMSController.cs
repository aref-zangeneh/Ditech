using Application.Common.Interfaces;
using Application.Configuration;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using Framework.Controllers;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Defaults;
using SharedKernel.Exceptions;
using SharedKernel.Helpers;
using SharedKernel.Settings.Messages;

namespace Presentation.Areas.Admin.Controllers
{
    public class SMSController : BaseAdminController
    {
        private readonly SMSAccountSettings _smsAccountSettings;
        private readonly ISMSAccountService _smsAccountService;
        private readonly ISMSTemplateService _sMSTemplateService;
        private readonly IPermissionService _permissionService;
        private readonly ISMSAccountModelFactory _smsAccountModelFactory;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly ISMSSender _smsSender;
        private readonly IWorkflowSMSService _workflowSMSService;
        private readonly IRepository<Order> _repository;
        //        private readonly IStaticCacheManager _staticCacheManager;
        public SMSController(ISMSAccountService smsAccountServices, IPermissionService permissionService,
            ISMSAccountModelFactory smsAccountModelFactory, ICustomerActivityService customerActivityService,
            ILocalizationService localizationService, INotificationService notificationService,
            IGenericAttributeService genericAttributeService, IWorkContext workContext, IStaticCacheManager staticCacheManager,
            SMSAccountSettings smsAccountSettings, ISettingService settingService, IStoreContext storeContext, ISMSSender smsSender, IWorkflowSMSService workflowSMSService, IRepository<Order> repository, ISMSTemplateService sMSTemplateService)
        {
            _smsAccountService = smsAccountServices;
            _permissionService = permissionService;
            _smsAccountModelFactory = smsAccountModelFactory;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _smsAccountSettings = smsAccountSettings;
            _settingService = settingService;
            _storeContext = storeContext;
            _smsSender = smsSender;
            _workflowSMSService = workflowSMSService;
            _repository = repository;
            _sMSTemplateService = sMSTemplateService;
            //_staticCacheManager = staticCacheManager;
        }

        public async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            //var model = await _smsAccountSettings.GetAllSMSAccountsAsync();
            //if (model == null)
            var model = await _smsAccountModelFactory.PrepareSMSAccountSearchModelAsync(new SMSAccountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(SMSAccountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _smsAccountModelFactory.PrepareSMSAccountListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            //prepare model
            var model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(new SMSAccountModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Create(SMSAccountModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var smsAccount = model.ToEntity<SMSAccount>();

                #region Old set as default method
                //if (smsAccount.IsDefault)
                //{
                //    var allData = await _smsAccountService.GetAllSMSAccountsAsync();
                //    foreach (var item in allData)
                //    {
                //        var all = await _smsAccountService.GetSMSAccountByIdAsync(item.Id);
                //        all.IsDefault = false;
                //        await _smsAccountService.UpdateSMSAccountAsync(all);
                //    }
                //}
                #endregion

                await SetAsDefault(model.Id);

                await _smsAccountService.InsertSMSAccountAsync(smsAccount);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewSMSAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewSMSAccount"), smsAccount.Id), smsAccount);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.SMSAccounts.Added"));

                return continueEditing ? RedirectToAction("Edit", new { id = smsAccount.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(model, null, true);
            //await _staticCacheManager.ClearAsync();
            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id, bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            //try to get an sms account with the specified id
            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (smsAccount == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(null, smsAccount);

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

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Edit(SMSAccountModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            //try to get an sms account with the specified id
            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(model.Id);
            if (smsAccount == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                smsAccount = model.ToEntity(smsAccount);

                #region Old set as default method
                //if (smsAccount.IsDefault)
                //{
                //    var allData = await _smsAccountService.GetAllSMSAccountsAsync();
                //    foreach (var item in allData)
                //    {
                //        var all = await _smsAccountService.GetSMSAccountByIdAsync(item.Id);
                //        all.IsDefault = false;
                //        await _smsAccountService.UpdateSMSAccountAsync(all);
                //    }
                //}
                #endregion

                await SetAsDefault(model.Id);

                await _smsAccountService.UpdateSMSAccountAsync(smsAccount);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditSMSAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditSMSAccount"), smsAccount.Id), smsAccount);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.SMSAccounts.Updated"));

                return continueEditing ? RedirectToAction("Edit", new { id = smsAccount.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(model, smsAccount, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }


        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageEmailAccounts))
                return AccessDeniedView();

            //try to get an email account with the specified id
            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (smsAccount == null)
                return RedirectToAction("List");

            try
            {
                var useInTemplate = await _sMSTemplateService.GetSMSTemplatesBySMSAccountIdAsync(id);
                if (useInTemplate.Any())
                {
                    var isDefaultAccount = await _smsAccountService.GetIsDefaultSMSAccount();
                    foreach (var item in useInTemplate)
                    {
                        item.SMSAccountId = isDefaultAccount.Id;
                        await _sMSTemplateService.UpdateSMSTemplateAsync(item);
                    }
                }

                var result = await _smsAccountService.DeleteSMSAccountAsync(smsAccount);
                if (result.Item1)
                {
                    //activity log
                    await _customerActivityService.InsertActivityAsync("DeleteSMSAccount",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteSMSAccount"), smsAccount.Id), smsAccount);

                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync(result.Item2));

                    return RedirectToAction("List");
                }
                else
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync(result.Item2));
                    return RedirectToAction("Edit", new { id = smsAccount.Id });
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("Edit", new { id = smsAccount.Id });
            }
        }

        public virtual async Task<IActionResult> MarkAsDefaultSMS(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();
            await SetAsDefault(id);
            return RedirectToAction("List");
        }

        public virtual async Task SetAsDefault(int id)
        {
            var defaultSMSAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (defaultSMSAccount == null)
                return;

            _smsAccountSettings.DefaultSMSAccountId = defaultSMSAccount.Id;
            await _settingService.SaveSettingAsync(_smsAccountSettings);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("sendtestsms")]
        public virtual async Task<IActionResult> SendTestSMS(SMSAccountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            //try to get an sms account with the specified id
            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(model.Id);
            if (smsAccount == null)
                return RedirectToAction("List");

            if (!CommonHelper.IsValidPhoneNumber(model.SendTestSMSTo))
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Common.WrongSMS"));
                return View(model);
            }

            try
            {
                if (string.IsNullOrWhiteSpace(model.SendTestSMSTo))
                    throw new SiteGeekException("Enter test sms number");

                //var body = "SMS works fine.";
                //string receptor = "";
                //await _smsSender.SendSMSAsync(smsAccount, receptor, body);
                await TestWorkflowSMSService();

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.SMSAccounts.SendTestSMS.Success"));
            }
            catch (Exception exc)
            {
                _notificationService.ErrorNotification(exc.Message);
            }

            //prepare model
            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(model, smsAccount, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public async Task TestWorkflowSMSService()
        {
            var order = await _repository.GetByIdAsync(1);
            await _workflowSMSService.SendOrderCancelledCustomerNotificationAsync(order);
        }
    }
}
