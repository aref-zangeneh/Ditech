using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Application.Security;
using Application.Stores;
using Domain.Entities.Messages;
using Framework.Controllers;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Settings.Messages;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class SMSTemplateController : BaseAdminController
    {
        #region Fields

        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly ISMSTemplateModelFactory _smsTemplateModelFactory;
        private readonly ISMSTemplateService _smsTemplateService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IStoreService _storeService;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly ISMSAccountService _sMSAccountService;

        #endregion Fields

        #region Ctor

        public SMSTemplateController(ICustomerActivityService customerActivityService,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            ISMSTemplateModelFactory messageTemplateModelFactory,
            ISMSTemplateService messageTemplateService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IStoreMappingService storeMappingService,
            IStoreService storeService,
            IWorkflowMessageService workflowMessageService, ISMSAccountService sMSAccountService)
        {
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _smsTemplateModelFactory = messageTemplateModelFactory;
            _smsTemplateService = messageTemplateService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _storeMappingService = storeMappingService;
            _storeService = storeService;
            _workflowMessageService = workflowMessageService;
            _sMSAccountService = sMSAccountService;
        }

        #endregion

        #region Methods

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            //prepare model
            var model = await _smsTemplateModelFactory.PrepareSMSTemplateSearchModelAsync(new SMSTemplateSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(SMSTemplateSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _smsTemplateModelFactory.PrepareSMSTemplateListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            //try to get an sms template with the specified id
            var smsTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(id);
            if (smsTemplate == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _smsTemplateModelFactory.PrepareSMSTemplateModelAsync(null, smsTemplate);
            await PopulateProviderLinesAsync(model, smsTemplate.Id);
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Edit(SMSTemplateModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            //try to get a message template with the specified id
            var smsTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(model.Id);
            if (smsTemplate == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                smsTemplate = model.ToEntity(smsTemplate);

                await _smsTemplateService.UpdateSMSTemplateAsync(smsTemplate);
                var cfgService = HttpContext.RequestServices.GetRequiredService<ISmsProviderConfigService>();
                await cfgService.SaveTemplateSenderLineAsync(smsTemplate.Id, model.SenderLineNumber);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditSMSTemplate",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditSMSTemplate"), smsTemplate.Id), smsTemplate);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.ContentManagement.SMSTemplates.Updated"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = smsTemplate.Id });
            }

            await PopulateProviderLinesAsync(model, smsTemplate.Id);
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            //try to get a message template with the specified id
            var messageTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(id);
            if (messageTemplate == null)
                return RedirectToAction("List");

            var result = await _smsTemplateService.DeleteSMSTemplateAsync(messageTemplate);
            if (!result.Item1)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync(result.Item2));
                return RedirectToAction("List");
            }
            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteSMSTemplate",
                $"قالب پیامک با شناسه {messageTemplate.Id} ({messageTemplate.Name}) حذف شد.", messageTemplate);

            var deletedMsg = await _localizationService.GetResourceAsync("Admin.ContentManagement.SMSTemplates.Deleted");
            if (string.IsNullOrWhiteSpace(deletedMsg) || deletedMsg.Equals("Admin.ContentManagement.SMSTemplates.Deleted", StringComparison.OrdinalIgnoreCase))
                deletedMsg = "قالب پیامک با موفقیت حذف شد.";
            _notificationService.SuccessNotification(deletedMsg);

            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            //prepare model
            var model = await _smsTemplateModelFactory.PrepareSMSTemplateModelAsync(new SMSTemplateModel { IsActive = true }, null);
            await PopulateProviderLinesAsync(model, 0);
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Create(SMSTemplateModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
                return AccessDeniedView();

            if (string.IsNullOrWhiteSpace(model.Name))
                ModelState.AddModelError(nameof(model.Name), "وارد کردن نام قالب پیامک الزامی است.");
            if (string.IsNullOrWhiteSpace(model.Body))
                ModelState.AddModelError(nameof(model.Body), "وارد کردن متن قالب پیامک الزامی است.");

            if (ModelState.IsValid)
            {
                var smsTemplate = model.ToEntity<SMSTemplate>();
                smsTemplate.Name = model.Name.Trim();
                smsTemplate.Body = model.Body.Trim();

                await _smsTemplateService.InsertSMSTemplateAsync(smsTemplate);
                var cfgService = HttpContext.RequestServices.GetRequiredService<ISmsProviderConfigService>();
                await cfgService.SaveTemplateSenderLineAsync(smsTemplate.Id, model.SenderLineNumber);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewSMSTemplate",
                    $"قالب پیامک جدید با شناسه {smsTemplate.Id} ({smsTemplate.Name}) ایجاد شد.", smsTemplate);

                var addedMsg = await _localizationService.GetResourceAsync("Admin.Configuration.SMSTemplate.Added");
                if (string.IsNullOrWhiteSpace(addedMsg) || addedMsg.Equals("Admin.Configuration.SMSTemplate.Added", StringComparison.OrdinalIgnoreCase))
                    addedMsg = "قالب پیامک جدید با موفقیت اضافه شد.";
                _notificationService.SuccessNotification(addedMsg);

                return continueEditing ? RedirectToAction("Edit", new { id = smsTemplate.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _smsTemplateModelFactory.PrepareSMSTemplateModelAsync(model, null, true);
            await PopulateProviderLinesAsync(model, 0);
            return View(model);
        }

        private async Task PopulateProviderLinesAsync(SMSTemplateModel model, int templateId)
        {
            var accounts = await _sMSAccountService.GetAllSMSAccountsAsync();
            var cfgService = HttpContext.RequestServices.GetRequiredService<ISmsProviderConfigService>();

            var items = new List<SelectListItem>();
            var providerLines = new List<object>();

            foreach (var acc in accounts)
            {
                var cfg = await cfgService.GetConfigAsync(acc);
                var title = $"{(string.IsNullOrWhiteSpace(cfg.DisplayName) ? acc.OperatorName : cfg.DisplayName)} ({SmsProviderTypes.GetPersianName(cfg.ProviderType)})";
                items.Add(new SelectListItem { Value = acc.Id.ToString(), Text = title });
                providerLines.Add(new
                {
                    accountId = acc.Id,
                    lines = cfg.GetActiveLines().Select(l => new
                    {
                        number = l.Number,
                        label = string.IsNullOrWhiteSpace(l.Label) ? SmsLineTypes.GetPersianLabel(l.LineType) : l.Label,
                        isDefault = l.IsDefault
                    }).ToList()
                });
            }

            if (items.Count == 0)
            {
                items.Add(new SelectListItem { Value = "0", Text = "— بدون حساب پیامکی (قابل تنظیم پس از تعریف ارائه‌دهنده) —" });
            }
            else if (model.SMSAccountId == 0 && int.TryParse(items[0].Value, out var firstId))
            {
                model.SMSAccountId = firstId;
            }

            model.AvailableSMSAccounts = items;
            model.ProvidersLinesJson = JsonConvert.SerializeObject(providerLines);
            if (templateId > 0 && string.IsNullOrWhiteSpace(model.SenderLineNumber))
                model.SenderLineNumber = await cfgService.GetTemplateSenderLineAsync(templateId);
        }

        //[HttpPost, ActionName("Edit")]
        //[FormValueRequired("message-template-copy")]
        //public virtual async Task<IActionResult> CopyTemplate(SMSTemplateModel model)
        //{
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
        //        return AccessDeniedView();

        //    //try to get a message template with the specified id
        //    var messageTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(model.Id);
        //    if (messageTemplate == null)
        //        return RedirectToAction("List");

        //    try
        //    {
        //        var newSMSTemplate = await _smsTemplateService.CopySMSTemplateAsync(messageTemplate);

        //        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.ContentManagement.SMSTemplates.Copied"));

        //        return RedirectToAction("Edit", new { id = newSMSTemplate.Id });
        //    }
        //    catch (Exception exc)
        //    {
        //        _notificationService.ErrorNotification(exc.Message);
        //        return RedirectToAction("Edit", new { id = model.Id });
        //    }
        //}

        //public virtual async Task<IActionResult> TestTemplate(int id, int languageId = 0)
        //{
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
        //        return AccessDeniedView();

        //    //try to get a message template with the specified id
        //    var messageTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(id);
        //    if (messageTemplate == null)
        //        return RedirectToAction("List");

        //    //prepare model
        //    var model = await _smsTemplateModelFactory
        //        .PrepareTestSMSTemplateModelAsync(new TestSMSTemplateModel(), messageTemplate, languageId);

        //    return View(model);
        //}

        //[HttpPost, ActionName("TestTemplate")]
        //[FormValueRequired("send-test")]
        //public virtual async Task<IActionResult> TestTemplate(TestSMSTemplateModel model, IFormCollection form)
        //{
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates))
        //        return AccessDeniedView();

        //    //try to get a message template with the specified id
        //    var messageTemplate = await _smsTemplateService.GetSMSTemplateByIdAsync(model.Id);
        //    if (messageTemplate == null)
        //        return RedirectToAction("List");

        //    var tokens = new List<Token>();
        //    foreach (var formKey in form.Keys)
        //        if (formKey.StartsWith("token_", StringComparison.InvariantCultureIgnoreCase))
        //        {
        //            var tokenKey = formKey["token_".Length..].Replace("%", string.Empty);
        //            var stringValue = form[formKey].ToString();

        //            //try get non-string value
        //            object tokenValue;
        //            if (bool.TryParse(stringValue, out var boolValue))
        //                tokenValue = boolValue;
        //            else if (int.TryParse(stringValue, out var intValue))
        //                tokenValue = intValue;
        //            else if (decimal.TryParse(stringValue, out var decimalValue))
        //                tokenValue = decimalValue;
        //            else
        //                tokenValue = stringValue;

        //            tokens.Add(new Token(tokenKey, tokenValue));
        //        }

        //    await _workflowMessageService.SendTestEmailAsync(messageTemplate.Id, model.SendTo, tokens, model.LanguageId);

        //    if (ModelState.IsValid)
        //    {
        //        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.ContentManagement.SMSTemplates.Test.Success"));
        //    }

        //    return RedirectToAction("Edit", new { id = messageTemplate.Id });
        //}

        #endregion
    }
}