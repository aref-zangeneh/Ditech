using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Application.Security;
using Domain.Entities.Messages;
using Framework.Controllers;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class QueuedSMSController : BaseAdminController
    {
        #region Fields

        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IQueuedSMSModelFactory _queuedSMSModelFactory;
        private readonly IQueuedSMSService _queuedSMSService;

        #endregion

        #region Ctor

        public QueuedSMSController(IDateTimeHelper dateTimeHelper,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IQueuedSMSModelFactory queuedSMSModelFactory,
            IQueuedSMSService queuedSMSService)
        {
            _dateTimeHelper = dateTimeHelper;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _queuedSMSModelFactory = queuedSMSModelFactory;
            _queuedSMSService = queuedSMSService;
        }

        #endregion

        #region Methods

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //prepare model
            var model = await _queuedSMSModelFactory.PrepareQueuedSMSSearchModelAsync(new QueuedSMSSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> QueuedSMSList(QueuedSMSSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _queuedSMSModelFactory.PrepareQueuedSMSListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost, ActionName("List")]
        [FormValueRequired("go-to-sms-by-number")]
        public virtual async Task<IActionResult> GoToSMSByNumber(QueuedSMSSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //try to get a queued sms with the specified id
            var queuedSMS = await _queuedSMSService.GetQueuedSMSByIdAsync(model.GoDirectlyToNumber);
            if (queuedSMS == null)
                return await List();

            return RedirectToAction("Edit", "QueuedSMS", new { id = queuedSMS.Id });
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //try to get a queued sms with the specified id
            var sms = await _queuedSMSService.GetQueuedSMSByIdAsync(id);
            if (sms == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _queuedSMSModelFactory.PrepareQueuedSMSModelAsync(null, sms);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Edit(QueuedSMSModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //try to get a queued sms with the specified id
            var sms = await _queuedSMSService.GetQueuedSMSByIdAsync(model.Id);
            if (sms == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                sms = model.ToEntity(sms);
                await _queuedSMSService.UpdateQueuedSMSAsync(sms);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.System.QueuedSMSs.Updated"));

                return continueEditing ? RedirectToAction("Edit", new { id = sms.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _queuedSMSModelFactory.PrepareQueuedSMSModelAsync(model, sms, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost, ActionName("Edit"), FormValueRequired("requeue")]
        public virtual async Task<IActionResult> Requeue(QueuedSMSModel queuedSMSModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //try to get a queued sms with the specified id
            var queuedSMS = await _queuedSMSService.GetQueuedSMSByIdAsync(queuedSMSModel.Id);
            if (queuedSMS == null)
                return RedirectToAction("List");

            var requeuedSMS = new QueuedSMS
            {
                PriorityId = queuedSMS.PriorityId,
                From = queuedSMS.From,
                To = queuedSMS.To,
                Body = queuedSMS.Body,
                CreatedOnUtc = DateTime.UtcNow,
                SMSAccountId = queuedSMS.SMSAccountId
            };
            await _queuedSMSService.InsertQueuedSMSAsync(requeuedSMS);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.System.QueuedSMSs.Requeued"));

            return RedirectToAction("Edit", new { id = requeuedSMS.Id });
        }

        [HttpPost, ActionName("Edit"), FormValueRequired("sendnow")]
        public virtual async Task<IActionResult> SendNow(QueuedSMSModel queuedSMSModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            var queuedSMS = await _queuedSMSService.GetQueuedSMSByIdAsync(queuedSMSModel.Id);
            if (queuedSMS == null)
                return RedirectToAction("List");

            var dispatcher = HttpContext.RequestServices.GetRequiredService<ISmsGatewayDispatcher>();
            var senderLine = !string.IsNullOrWhiteSpace(queuedSMS.From) && queuedSMS.From.All(c => char.IsDigit(c) || c == '+')
                ? queuedSMS.From
                : null;

            var res = await dispatcher.SendAsync(
                smsAccountId: queuedSMS.SMSAccountId,
                senderLineNumber: senderLine,
                receptor: queuedSMS.To,
                message: queuedSMS.Body,
                queuedSms: queuedSMS);

            if (res.Success)
                _notificationService.SuccessNotification(res.Message);
            else
                _notificationService.ErrorNotification(res.Message);

            return RedirectToAction("Edit", new { id = queuedSMS.Id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            //try to get a queued sms with the specified id
            var sms = await _queuedSMSService.GetQueuedSMSByIdAsync(id);
            if (sms == null)
                return RedirectToAction("List");

            await _queuedSMSService.DeleteQueuedSMSAsync(sms);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.System.QueuedSMSs.Deleted"));

            return RedirectToAction("List");
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return await AccessDeniedDataTablesJson();

            if (selectedIds != null)
                await _queuedSMSService.DeleteQueuedSMSsAsync(await _queuedSMSService.GetQueuedSMSsByIdsAsync(selectedIds.ToArray()));

            return Json(new { Result = true });
        }

        [HttpPost, ActionName("List")]
        [FormValueRequired("delete-all")]
        public virtual async Task<IActionResult> DeleteAll()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageMessageQueue))
                return AccessDeniedView();

            await _queuedSMSService.DeleteAllSMSsAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.System.QueuedSMSs.DeletedAll"));

            return RedirectToAction("List");
        }

        #endregion
    }
}