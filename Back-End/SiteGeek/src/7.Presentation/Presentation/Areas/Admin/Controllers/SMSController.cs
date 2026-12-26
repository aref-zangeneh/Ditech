using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Application.Security;
using Domain;
using Domain.Entities.Messages;
using Domain.Entities.Messages.Enums;
using Domain.Entities.Orders;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using Framework.Controllers;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Defaults;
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
        private readonly ISmsProviderConfigService _configService;
        private readonly ISmsGatewayDispatcher _dispatcher;
        private readonly ICustomerService _customerService;
        private readonly IQueuedSMSService _queuedSmsService;

        public SMSController(
            ISMSAccountService smsAccountServices,
            IPermissionService permissionService,
            ISMSAccountModelFactory smsAccountModelFactory,
            ICustomerActivityService customerActivityService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            IStaticCacheManager staticCacheManager,
            SMSAccountSettings smsAccountSettings,
            ISettingService settingService,
            IStoreContext storeContext,
            ISMSSender smsSender,
            IWorkflowSMSService workflowSMSService,
            IRepository<Order> repository,
            ISMSTemplateService sMSTemplateService,
            ISmsProviderConfigService configService,
            ISmsGatewayDispatcher dispatcher,
            ICustomerService customerService,
            IQueuedSMSService queuedSmsService)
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
            _configService = configService;
            _dispatcher = dispatcher;
            _customerService = customerService;
            _queuedSmsService = queuedSmsService;
        }

        public async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var model = await _smsAccountModelFactory.PrepareSMSAccountSearchModelAsync(new SMSAccountSearchModel());
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(SMSAccountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return await AccessDeniedDataTablesJson();

            var model = await _smsAccountModelFactory.PrepareSMSAccountListModelAsync(searchModel);
            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(new SMSAccountModel(), null);
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Create(SMSAccountModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var config = BuildConfigFromModel(model);
            var validationErrors = SmsProviderSchemaRegistry.ValidateConfig(config);

            // Clear legacy required validation on Token/SenderNumber since dynamic fields handle them
            ModelState.Remove(nameof(SMSAccountModel.Token));
            ModelState.Remove(nameof(SMSAccountModel.SenderNumber));
            ModelState.Remove(nameof(SMSAccountModel.SendTestSMSTo));

            foreach (var err in validationErrors)
                ModelState.AddModelError(string.Empty, err);

            if (ModelState.IsValid)
            {
                var existingAccounts = await _smsAccountService.GetAllSMSAccountsAsync();
                var shouldBeDefault = model.IsDefaultSMSAccount || existingAccounts.Count == 0;

                var smsAccount = new SMSAccount
                {
                    OperatorName = config.DisplayName,
                    SenderNumber = config.ResolveSenderNumber(),
                    Token = ExtractPrimarySecret(config),
                    IsDefault = shouldBeDefault
                };

                await _smsAccountService.InsertSMSAccountAsync(smsAccount);
                await _configService.SaveConfigAsync(smsAccount, config);

                if (shouldBeDefault)
                    await SetAsDefault(smsAccount.Id);

                await _customerActivityService.InsertActivityAsync("AddNewSMSAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewSMSAccount"), smsAccount.Id), smsAccount);

                _notificationService.SuccessNotification("حساب پیامکی و شماره‌های خط با موفقیت ایجاد شد.");
                return continueEditing ? RedirectToAction("Edit", new { id = smsAccount.Id }) : RedirectToAction("List");
            }

            model.ProviderSettings = config.Settings;
            model.SenderLines = config.SenderLines;
            model.ProviderSettingsJson = JsonConvert.SerializeObject(config.Settings);
            model.SenderLinesJson = JsonConvert.SerializeObject(config.SenderLines);
            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(model, null, true);
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id, bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (smsAccount == null)
                return RedirectToAction("List");

            var model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(null, smsAccount);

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

            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(model.Id);
            if (smsAccount == null)
                return RedirectToAction("List");

            var existingConfig = await _configService.GetConfigAsync(smsAccount);
            var config = BuildConfigFromModel(model, existingConfig);
            var validationErrors = SmsProviderSchemaRegistry.ValidateConfig(config);

            ModelState.Remove(nameof(SMSAccountModel.Token));
            ModelState.Remove(nameof(SMSAccountModel.SenderNumber));
            ModelState.Remove(nameof(SMSAccountModel.SendTestSMSTo));

            foreach (var err in validationErrors)
                ModelState.AddModelError(string.Empty, err);

            if (ModelState.IsValid)
            {
                smsAccount.OperatorName = config.DisplayName;
                smsAccount.SenderNumber = config.ResolveSenderNumber();
                smsAccount.Token = ExtractPrimarySecret(config);
                if (model.IsDefaultSMSAccount)
                    smsAccount.IsDefault = true;

                await _smsAccountService.UpdateSMSAccountAsync(smsAccount);
                await _configService.SaveConfigAsync(smsAccount, config);

                if (model.IsDefaultSMSAccount)
                    await SetAsDefault(smsAccount.Id);

                await _customerActivityService.InsertActivityAsync("EditSMSAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditSMSAccount"), smsAccount.Id), smsAccount);

                _notificationService.SuccessNotification("تنظیمات ارائه‌دهنده پیامک و خطوط ارسال با موفقیت ذخیره شد.");
                return continueEditing ? RedirectToAction("Edit", new { id = smsAccount.Id }) : RedirectToAction("List");
            }

            model.ProviderSettings = config.Settings;
            model.SenderLines = config.SenderLines;
            model.ProviderSettingsJson = JsonConvert.SerializeObject(config.Settings);
            model.SenderLinesJson = JsonConvert.SerializeObject(config.SenderLines);
            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(model, smsAccount, true);
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (smsAccount == null)
                return RedirectToAction("List");

            try
            {
                var useInTemplate = await _sMSTemplateService.GetSMSTemplatesBySMSAccountIdAsync(id);
                if (useInTemplate.Any())
                {
                    var fallbackAccount = (await _smsAccountService.GetAllSMSAccountsAsync())
                        .FirstOrDefault(a => a.Id != id);
                    if (fallbackAccount != null)
                    {
                        foreach (var item in useInTemplate)
                        {
                            item.SMSAccountId = fallbackAccount.Id;
                            await _sMSTemplateService.UpdateSMSTemplateAsync(item);
                        }
                    }
                }

                var result = await _smsAccountService.DeleteSMSAccountAsync(smsAccount);
                if (result.Item1)
                {
                    await _configService.DeleteConfigAsync(id);

                    await _customerActivityService.InsertActivityAsync("DeleteSMSAccount",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteSMSAccount"), smsAccount.Id), smsAccount);

                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync(result.Item2));
                    return RedirectToAction("List");
                }

                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync(result.Item2));
                return RedirectToAction("Edit", new { id = smsAccount.Id });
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
            _notificationService.SuccessNotification("حساب پیامکی پیش‌فرض سیستم با موفقیت تغییر کرد.");
            return RedirectToAction("List");
        }

        [NonAction]
        public virtual async Task SetAsDefault(int id)
        {
            var defaultSMSAccount = await _smsAccountService.GetSMSAccountByIdAsync(id);
            if (defaultSMSAccount == null)
                return;

            var all = await _smsAccountService.GetAllSMSAccountsAsync();
            foreach (var acc in all)
            {
                var shouldBeDefault = acc.Id == id;
                if (acc.IsDefault != shouldBeDefault)
                {
                    acc.IsDefault = shouldBeDefault;
                    await _smsAccountService.UpdateSMSAccountAsync(acc);
                }
            }

            _smsAccountSettings.DefaultSMSAccountId = defaultSMSAccount.Id;
            await _settingService.SaveSettingAsync(_smsAccountSettings);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("sendtestsms")]
        public virtual async Task<IActionResult> SendTestSMS(SMSAccountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return AccessDeniedView();

            var smsAccount = await _smsAccountService.GetSMSAccountByIdAsync(model.Id);
            if (smsAccount == null)
                return RedirectToAction("List");

            var mobile = _dispatcher.NormalizeIranMobile(model.SendTestSMSTo);
            if (!_dispatcher.IsValidIranMobile(mobile))
            {
                _notificationService.ErrorNotification("شماره موبایل گیرنده برای ارسال آزمایشی معتبر نیست (مثال: 09123456789).");
                model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(null, smsAccount);
                return View(model);
            }

            try
            {
                var testBody = string.IsNullOrWhiteSpace(model.SendTestMessage)
                    ? "سلام، این یک پیامک آزمایشی از پنل مدیریت دای‌تک است."
                    : model.SendTestMessage.Trim();

                var tplParams = ParseTemplateParameters(model.SendTestTemplateParams);

                var sendResult = await _dispatcher.SendAsync(
                    smsAccountId: smsAccount.Id,
                    senderLineNumber: model.SendTestFromLine,
                    receptor: mobile,
                    message: testBody,
                    isTemplateMode: model.SendTestUseTemplate,
                    templateIdOrName: model.SendTestTemplateId,
                    templateParameters: tplParams,
                    recordInQueueIfNotProvided: true);

                if (sendResult.Success)
                    _notificationService.SuccessNotification(sendResult.Message);
                else
                    _notificationService.ErrorNotification(sendResult.Message);
            }
            catch (Exception exc)
            {
                _notificationService.ErrorNotification($"خطا در ارسال پیامک آزمایشی: {exc.Message}");
            }

            model = await _smsAccountModelFactory.PrepareSMSAccountModelAsync(null, smsAccount);
            model.SendTestSMSTo = mobile;
            return View(model);
        }

        /// <summary>
        /// Checks live credit/balance and connectivity for an SMS provider account.
        /// </summary>
        [HttpPost]
        [SaveSelectedTab(ignore: true)]
        public virtual async Task<IActionResult> CheckCredit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts))
                return Json(new { success = false, message = "شما مجوز دسترسی به این بخش را ندارید." });

            var result = await _dispatcher.CheckCreditAsync(id);
            return Json(new
            {
                success = result.Success,
                providerType = result.ProviderType,
                balance = result.Balance,
                unit = result.Unit,
                isSandbox = result.IsSandbox,
                message = result.Message
            });
        }

        /// <summary>
        /// Returns all SMS providers with their configured sender lines for cascading UI dropdowns.
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetProvidersWithLines(bool includeDisabled = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.SendMarketingSMS))
            {
                return Forbid();
            }

            var data = await BuildProvidersPayloadAsync(includeDisabled);
            return Json(data);
        }

        /// <summary>
        /// Returns active sender lines for a specific SMS provider account.
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetProviderLines(int accountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSTemplates) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.SendMarketingSMS))
            {
                return Forbid();
            }

            var account = await _smsAccountService.GetSMSAccountByIdAsync(accountId);
            if (account == null)
                return Json(new { success = false, lines = Array.Empty<object>() });

            var cfg = await _configService.GetConfigAsync(account);
            var lines = cfg.GetActiveLines().Select(l => new
            {
                id = l.Id,
                number = l.Number,
                label = string.IsNullOrWhiteSpace(l.Label) ? SmsLineTypes.GetPersianLabel(l.LineType) : l.Label,
                lineType = l.LineType,
                lineTypeTitle = SmsLineTypes.GetPersianLabel(l.LineType),
                isDefault = l.IsDefault
            }).ToList();

            return Json(new
            {
                success = true,
                accountId = account.Id,
                providerType = cfg.ProviderType,
                providerTitle = SmsProviderTypes.GetPersianName(cfg.ProviderType),
                sandboxMode = cfg.SandboxMode,
                lines
            });
        }

        /// <summary>
        /// Dedicated Admin SMS Sending Center (/Admin/SMS/Send) with dynamic Provider & Sender Line selection.
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> Send(int? accountId = null)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.SendMarketingSMS))
            {
                return AccessDeniedView();
            }

            var providers = await BuildProvidersPayloadAsync(includeDisabled: false);
            var defaultAccount = await _smsAccountService.GetIsDefaultSMSAccount();
            var selectedId = accountId ?? defaultAccount?.Id ?? (providers.FirstOrDefault()?.AccountId ?? 0);
            var selectedProvider = providers.FirstOrDefault(p => p.AccountId == selectedId) ?? providers.FirstOrDefault();

            var roles = await _customerService.GetAllCustomerRolesAsync(showHidden: false);
            var roleItems = new List<SelectListItem>
            {
                new() { Value = "0", Text = "— بدون انتخاب نقش (فقط شماره‌های واردشده) —" }
            };
            roleItems.AddRange(roles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name }));

            var model = new SendSmsPageModel
            {
                SelectedSmsAccountId = selectedProvider?.AccountId ?? 0,
                SelectedSenderLineNumber = selectedProvider?.Lines.FirstOrDefault(l => l.IsDefault)?.Number
                    ?? selectedProvider?.Lines.FirstOrDefault()?.Number ?? string.Empty,
                ProvidersJson = JsonConvert.SerializeObject(providers),
                SchemasJson = JsonConvert.SerializeObject(SmsProviderSchemaRegistry.GetAll()),
                AvailableProviders = providers.Select(p => new SelectListItem
                {
                    Value = p.AccountId.ToString(),
                    Text = $"{p.DisplayName} — {p.ProviderPersianTitle} ({p.Lines.Count} خط فعال)" + (p.IsDefault ? " ★ پیش‌فرض" : "") + (p.SandboxMode ? " [Sandbox]" : ""),
                    Selected = p.AccountId == (selectedProvider?.AccountId ?? 0)
                }).ToList(),
                AvailableCustomerRoles = roleItems
            };

            return View(model);
        }

        /// <summary>
        /// Executes SMS dispatch (immediate or queued) from /Admin/SMS/Send using selected Provider & Sender Line.
        /// </summary>
        [HttpPost]
        [SaveSelectedTab(ignore: true)]
        public virtual async Task<IActionResult> SendAjax([FromBody] SendSmsAjaxRequest request)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSMSAccounts) &&
                !await _permissionService.AuthorizeAsync(StandardPermissionProvider.SendMarketingSMS))
            {
                return Json(new { success = false, message = "شما مجوز ارسال پیامک را ندارید." });
            }

            if (request == null)
                return Json(new { success = false, message = "اطلاعات درخواست ارسال پیامک خالی است." });

            var account = await _smsAccountService.GetSMSAccountByIdAsync(request.SmsAccountId);
            if (account == null)
                return Json(new { success = false, message = "لطفاً یک ارائه‌دهنده پیامک معتبر انتخاب کنید." });

            var cfg = await _configService.GetConfigAsync(account);
            if (!cfg.IsEnabled)
                return Json(new { success = false, message = $"سرویس «{cfg.DisplayName}» غیرفعال است." });

            var effectiveLine = cfg.ResolveSenderNumber(request.SenderLineNumber, account.SenderNumber);
            if (string.IsNullOrWhiteSpace(effectiveLine))
                return Json(new { success = false, message = "هیچ شماره خط فعالی برای این ارائه‌دهنده انتخاب یا تعریف نشده است." });

            var isTemplateMode = string.Equals(request.SendMode, "template", StringComparison.OrdinalIgnoreCase);
            if (!isTemplateMode && string.IsNullOrWhiteSpace(request.MessageBody))
                return Json(new { success = false, message = "متن پیامک نمی‌تواند خالی باشد." });

            if (isTemplateMode && string.IsNullOrWhiteSpace(request.TemplateIdOrName))
                return Json(new { success = false, message = "در حالت ارسال الگویی، نام یا شناسه الگو الزامی است." });

            // Collect & normalize recipients from manual input + optional customer role
            var rawPhones = new List<string>();
            if (!string.IsNullOrWhiteSpace(request.ReceptorsRaw))
            {
                var split = request.ReceptorsRaw.Split(new[] { '\r', '\n', ',', '،', ';', '؛', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                rawPhones.AddRange(split);
            }

            if (request.CustomerRoleId > 0)
            {
                var roleCustomers = await _customerService.GetAllCustomersInRoleByRoleId(request.CustomerRoleId);
                foreach (var c in roleCustomers)
                {
                    if (!string.IsNullOrWhiteSpace(c.Phone)) rawPhones.Add(c.Phone);
                    else if (!string.IsNullOrWhiteSpace(c.Username)) rawPhones.Add(c.Username);
                }
            }

            if (rawPhones.Count == 0)
                return Json(new { success = false, message = "لطفاً حداقل یک شماره موبایل گیرنده وارد کنید یا یک نقش کاربری انتخاب نمایید." });

            var validPhones = new List<string>();
            var results = new List<object>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var raw in rawPhones)
            {
                var norm = _dispatcher.NormalizeIranMobile(raw);
                if (string.IsNullOrWhiteSpace(norm)) continue;
                if (!seen.Add(norm)) continue;

                if (!_dispatcher.IsValidIranMobile(norm))
                {
                    results.Add(new
                    {
                        receptor = raw.Trim(),
                        success = false,
                        queued = false,
                        referenceId = 0L,
                        statusText = "شماره نامعتبر",
                        message = $"شماره «{raw.Trim()}» فرمت معتبر موبایل ایران ندارد."
                    });
                }
                else
                {
                    validPhones.Add(norm);
                }
            }

            var tplParams = ParseTemplateParameters(request.TemplateParametersRaw);
            var succeeded = 0;
            var queuedCount = 0;
            var failed = results.Count;

            foreach (var mobile in validPhones)
            {
                if (request.QueueOnly)
                {
                    var bodyForQueue = isTemplateMode
                        ? $"[الگو: {request.TemplateIdOrName}] " + string.Join(" | ", tplParams.Select(kv => string.IsNullOrWhiteSpace(kv.Key) ? kv.Value : $"{kv.Key}={kv.Value}"))
                        : request.MessageBody.Trim();

                    var qItem = new QueuedSMS
                    {
                        Priority = QueuedEmailPriority.High,
                        From = effectiveLine,
                        To = mobile,
                        Body = bodyForQueue,
                        SMSAccountId = account.Id,
                        CreatedOnUtc = DateTime.UtcNow
                    };
                    await _queuedSmsService.InsertQueuedSMSAsync(qItem);
                    queuedCount++;
                    results.Add(new
                    {
                        receptor = mobile,
                        success = true,
                        queued = true,
                        referenceId = (long)qItem.Id,
                        statusText = "ثبت در صف",
                        message = $"در صف پیامک‌ها (شناسه صف #{qItem.Id}) با خط «{effectiveLine}» ثبت شد."
                    });
                }
                else
                {
                    var res = await _dispatcher.SendAsync(
                        smsAccountId: account.Id,
                        senderLineNumber: effectiveLine,
                        receptor: mobile,
                        message: request.MessageBody?.Trim(),
                        isTemplateMode: isTemplateMode,
                        templateIdOrName: request.TemplateIdOrName?.Trim(),
                        templateParameters: tplParams,
                        recordInQueueIfNotProvided: true);

                    if (res.Success) succeeded++;
                    else failed++;

                    results.Add(new
                    {
                        receptor = mobile,
                        success = res.Success,
                        queued = false,
                        referenceId = res.ReferenceId,
                        statusText = res.StatusText,
                        isSandbox = res.IsSandbox,
                        endpointCalled = res.EndpointCalled,
                        message = res.Message
                    });
                }
            }

            var totalProcessed = results.Count;
            var overallMessage = request.QueueOnly
                ? $"{queuedCount} پیامک با خط «{effectiveLine}» ({cfg.DisplayName}) در صف ارسال ثبت شد" + (failed > 0 ? $" و {failed} شماره نامعتبر رد شد." : ".")
                : $"ارسال تکمیل شد: {succeeded} موفق و {failed} ناموفق (ارائه‌دهنده: {cfg.DisplayName} | خط: {effectiveLine}).";

            return Json(new
            {
                success = (succeeded + queuedCount) > 0,
                total = totalProcessed,
                succeeded,
                queued = queuedCount,
                failed,
                providerType = cfg.ProviderType,
                providerTitle = $"{cfg.DisplayName} ({SmsProviderTypes.GetPersianName(cfg.ProviderType)})",
                senderNumber = effectiveLine,
                sandboxMode = cfg.SandboxMode,
                message = overallMessage,
                results
            });
        }

        #region Helpers

        private sealed class ProviderUiItem
        {
            public int AccountId { get; set; }
            public string DisplayName { get; set; } = string.Empty;
            public string ProviderType { get; set; } = string.Empty;
            public string ProviderPersianTitle { get; set; } = string.Empty;
            public bool IsDefault { get; set; }
            public bool IsEnabled { get; set; }
            public bool SandboxMode { get; set; }
            public string DefaultTemplateHint { get; set; } = string.Empty;
            public List<ProviderLineUiItem> Lines { get; set; } = new();
        }

        private sealed class ProviderLineUiItem
        {
            public string Id { get; set; } = string.Empty;
            public string Number { get; set; } = string.Empty;
            public string Label { get; set; } = string.Empty;
            public string LineType { get; set; } = string.Empty;
            public string LineTypeTitle { get; set; } = string.Empty;
            public bool IsDefault { get; set; }
        }

        private async Task<List<ProviderUiItem>> BuildProvidersPayloadAsync(bool includeDisabled)
        {
            var accounts = await _smsAccountService.GetAllSMSAccountsAsync();
            var list = new List<ProviderUiItem>();

            foreach (var acc in accounts)
            {
                var cfg = await _configService.GetConfigAsync(acc);
                if (!includeDisabled && !cfg.IsEnabled)
                    continue;

                var activeLines = cfg.GetActiveLines().Select(l => new ProviderLineUiItem
                {
                    Id = l.Id,
                    Number = l.Number,
                    Label = string.IsNullOrWhiteSpace(l.Label) ? SmsLineTypes.GetPersianLabel(l.LineType) : l.Label,
                    LineType = l.LineType,
                    LineTypeTitle = SmsLineTypes.GetPersianLabel(l.LineType),
                    IsDefault = l.IsDefault
                }).ToList();

                var defaultTpl = cfg.ProviderType switch
                {
                    SmsProviderTypes.Kavenegar => cfg.GetSetting("DefaultVerifyTemplate"),
                    SmsProviderTypes.SmsIr => cfg.GetSetting("DefaultTemplateId"),
                    SmsProviderTypes.Melipayamak => cfg.GetSetting("DefaultBodyId"),
                    _ => string.Empty
                };

                list.Add(new ProviderUiItem
                {
                    AccountId = acc.Id,
                    DisplayName = string.IsNullOrWhiteSpace(cfg.DisplayName) ? acc.OperatorName : cfg.DisplayName,
                    ProviderType = cfg.ProviderType,
                    ProviderPersianTitle = SmsProviderTypes.GetPersianName(cfg.ProviderType),
                    IsDefault = acc.Id == _smsAccountSettings.DefaultSMSAccountId || acc.IsDefault,
                    IsEnabled = cfg.IsEnabled,
                    SandboxMode = cfg.SandboxMode,
                    DefaultTemplateHint = defaultTpl,
                    Lines = activeLines
                });
            }

            return list.OrderByDescending(p => p.IsDefault).ThenBy(p => p.AccountId).ToList();
        }

        private static SmsProviderConfig BuildConfigFromModel(SMSAccountModel model, SmsProviderConfig existing = null)
        {
            var providerType = SmsProviderTypes.Normalize(model.ProviderType);
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(model.ProviderSettingsJson))
            {
                try
                {
                    var parsed = JsonConvert.DeserializeObject<Dictionary<string, string>>(model.ProviderSettingsJson);
                    if (parsed != null)
                    {
                        foreach (var kv in parsed)
                            settings[kv.Key] = (kv.Value ?? string.Empty).Trim();
                    }
                }
                catch
                {
                    // fallback below
                }
            }

            // Preserve existing secret values if left blank during edit of same provider
            if (existing != null && existing.ProviderType.Equals(providerType, StringComparison.OrdinalIgnoreCase))
            {
                foreach (var secretKey in new[] { "ApiKey", "Password", "ApiToken" })
                {
                    if ((!settings.TryGetValue(secretKey, out var cur) || string.IsNullOrWhiteSpace(cur)) &&
                        existing.Settings.TryGetValue(secretKey, out var prev) && !string.IsNullOrWhiteSpace(prev))
                    {
                        settings[secretKey] = prev;
                    }
                }
            }

            // Legacy fallback if Token was posted directly
            if (!string.IsNullOrWhiteSpace(model.Token))
            {
                if (providerType == SmsProviderTypes.Melipayamak)
                {
                    var mode = settings.TryGetValue("ApiMode", out var m) ? m : "ClassicRest";
                    var targetKey = mode.Equals("ConsoleApi", StringComparison.OrdinalIgnoreCase) ? "ApiToken" : "Password";
                    if (!settings.ContainsKey(targetKey) || string.IsNullOrWhiteSpace(settings[targetKey]))
                        settings[targetKey] = model.Token.Trim();
                }
                else if (!settings.ContainsKey("ApiKey") || string.IsNullOrWhiteSpace(settings["ApiKey"]))
                {
                    settings["ApiKey"] = model.Token.Trim();
                }
            }

            var lines = new List<SmsSenderLine>();
            if (!string.IsNullOrWhiteSpace(model.SenderLinesJson))
            {
                try
                {
                    var parsedLines = JsonConvert.DeserializeObject<List<SmsSenderLine>>(model.SenderLinesJson);
                    if (parsedLines != null)
                        lines = parsedLines;
                }
                catch
                {
                    // fallback below
                }
            }

            if (lines.Count == 0 && !string.IsNullOrWhiteSpace(model.SenderNumber))
            {
                lines.Add(new SmsSenderLine
                {
                    Number = model.SenderNumber.Trim(),
                    Label = "خط پیش‌فرض",
                    LineType = SmsLineTypes.Service,
                    IsDefault = true,
                    IsActive = true
                });
            }

            var displayName = !string.IsNullOrWhiteSpace(model.OperatorName)
                ? model.OperatorName.Trim()
                : SmsProviderTypes.GetPersianName(providerType);

            var cfg = new SmsProviderConfig
            {
                SmsAccountId = model.Id,
                ProviderType = providerType,
                DisplayName = displayName,
                IsEnabled = model.IsEnabled,
                SandboxMode = model.SandboxMode,
                Settings = settings,
                SenderLines = lines
            };
            cfg.EnsureConsistentDefaults();
            return cfg;
        }

        private static string ExtractPrimarySecret(SmsProviderConfig cfg)
        {
            if (cfg.ProviderType == SmsProviderTypes.Melipayamak)
            {
                var mode = cfg.GetSetting("ApiMode", "ClassicRest");
                return mode.Equals("ConsoleApi", StringComparison.OrdinalIgnoreCase)
                    ? cfg.GetSetting("ApiToken")
                    : cfg.GetSetting("Password");
            }
            return cfg.GetSetting("ApiKey");
        }

        private static List<KeyValuePair<string, string>> ParseTemplateParameters(string raw)
        {
            var list = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrWhiteSpace(raw))
                return list;

            var parts = raw.Split(new[] { '\r', '\n', ';', '؛', ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;
                var eq = trimmed.IndexOf('=');
                if (eq > 0)
                    list.Add(new KeyValuePair<string, string>(trimmed[..eq].Trim(), trimmed[(eq + 1)..].Trim()));
                else
                    list.Add(new KeyValuePair<string, string>(string.Empty, trimmed));
            }
            return list;
        }

        #endregion
    }
}
