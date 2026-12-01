using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.ExportImport;
using Application.Gdpr;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Orders.Interfaces;
using Application.Security;
using Application.Stores;
using Application.Tax.Interfaces;
using Domain;
using Domain.Entities.Discounts;
using Domain.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.CustomerClub;
using Presentation.Areas.Admin.Models.Settings;
using SharedKernel.Extensions.Events;
using SharedKernel.Helpers;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Gdpr;
using SharedKernel.Settings.Messages;
using SharedKernel.Settings.Tax;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class CustomerClubController : BaseAdminController
    {
        #region Fields

        private readonly CustomerSettings _customerSettings;
        private readonly DateTimeSettings _dateTimeSettings;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerAttributeParser _customerAttributeParser;
        private readonly ICustomerClubModelFactory _customerClubModelFactory;
        private readonly ICustomerRegistrationService _customerRegistrationService;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        //private readonly INewsLetterSubscriptionService _newsLetterSubscriptionService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IStoreService _storeService;
        private readonly ITaxService _taxService;
        private readonly IWorkContext _workContext;
        private readonly TaxSettings _taxSettings;
        private readonly IWorkflowSMSService _workflowSMSService;
        private readonly ICustomerClubService _customerClubService;
        private readonly ISettingService _settingService;


        #endregion

        #region Ctor

        public CustomerClubController(CustomerSettings customerSettings,
            DateTimeSettings dateTimeSettings,
            EmailAccountSettings emailAccountSettings,
            GdprSettings gdprSettings,
            IAddressAttributeParser addressAttributeParser,
            IAddressService addressService,
            ICustomerActivityService customerActivityService,
            ICustomerAttributeParser customerAttributeParser,
            ICustomerAttributeService customerAttributeService,
            ICustomerClubModelFactory customerClubModelFactory,
            ICustomerRegistrationService customerRegistrationService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            IEmailAccountService emailAccountService,
            IEventPublisher eventPublisher,
            IExportManager exportManager,
            IGdprService gdprService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            //INewsLetterSubscriptionService newsLetterSubscriptionService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IQueuedEmailService queuedEmailService,
            IRewardPointService rewardPointService,
            IStoreContext storeContext,
            IStoreService storeService,
            ITaxService taxService,
            IWorkContext workContext,
            IWorkflowMessageService workflowMessageService,
            TaxSettings taxSettings,
            IWorkflowSMSService workflowSMSService,
            IGiftCardModelFactory giftCardModelFactory,
            IGiftCardService giftCardService,
            IStaticCacheManager staticCacheManager,
            ICustomerClubService customerClubService,
            ISettingService settingService)
        {
            _customerSettings = customerSettings;
            _dateTimeSettings = dateTimeSettings;
            _customerActivityService = customerActivityService;
            _customerAttributeParser = customerAttributeParser;
            _customerRegistrationService = customerRegistrationService;
            _customerClubModelFactory = customerClubModelFactory;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            //_newsLetterSubscriptionService = newsLetterSubscriptionService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _storeService = storeService;
            _taxService = taxService;
            _workContext = workContext;
            _taxSettings = taxSettings;
            _workflowSMSService = workflowSMSService;
            _customerClubService = customerClubService;
            _settingService = settingService;
        }

        #endregion

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return AccessDeniedView();

            //prepare model
            var model = await _customerClubModelFactory.PrepareCustomerClubSearchModelAsync(new CustomerClubSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CustomerClubList(CustomerClubSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ApproveCustomerClub))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _customerClubModelFactory.PrepareCustomerClubListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();
            var model = await _customerClubModelFactory.PrepareCustomerClubMainSettingsModelAsync();

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClubConfiguration))
            {
                model.CustomerClubProductIdShow = true;
                model.LoyalRoleSystemNameShow = true;
                model.RegisterPointShow = true;
            }
            return View(model);
        }


        [HttpPost]
        public virtual async Task<IActionResult> Configure(CustomerClubMainSettingsModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();
            await _settingService.SetSettingAsync("customerclub.active", model.Active);
            await _settingService.SetSettingAsync("customerclub.product.sample.id", model.CustomerClubProductId);
            await _settingService.SetSettingAsync("customerclub.product.loyalcustomerid", model.LoyalRoleSystemName);
            await _settingService.SetSettingAsync("customerclub.registerpoint", model.RegisterPoint);
            return View(model);
        }

        public virtual async Task<IActionResult> GetAllLevels()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _customerClubModelFactory.PrepareCustomerClubLevelsModelAsync();
            return Json(model);
        }

        [HttpPost, ActionName("EditCustomerClubLevel")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EditCustomerClubLevel([FromBody] CustomerClubLevelModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClubConfiguration))
                return await AccessDeniedDataTablesJson();

            var customerClubLevel = await _customerClubService.GetCustomerClubLevelByIdAsync(model.Id);

            if (customerClubLevel == null)
                return Json(new BadRequestResult());

            customerClubLevel.Name = model.Name;
            customerClubLevel.PointsFrom = model.PointsFrom;
            customerClubLevel.PointsTo = model.PointsTo;

            await _customerClubService.UpdateCustomerClubLevelAsync(customerClubLevel);

            return Json(model);
        }

        [HttpPost, ActionName("AddPriceRange")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> AddNewPriceRange([FromBody] StoreInformationSettingsModel.CustomerClubPriceRangeItem model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();
            var discountItem = new CustomerClubDiscountRange();
            discountItem.DiscountPercentage = model.Percentage;
            discountItem.From = model.From;
            discountItem.To = model.To;
            discountItem.MaxDiscount = model.MaxDiscount;
            discountItem.CustomerClubLevelId = model.LevelId;
            await _customerClubService.InsertCustomerClubDiscountRange(discountItem);
            return Json(model);
        }



        [HttpPost, ActionName("ResetCustomerClubPoints")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> ResetCustomerClubPointsByLevelId(int levelId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();

            var customerClubRecords = await _customerClubService.SearchCustomerClubAsync("", new int[] { }, new int[] { }, isNotSystem: true);
            var customerClulbItems = await _customerClubService.GetCustomerClubItemsByCustomerClubIds(customerClubRecords.Select(c => c.Id).ToArray());
            var customerClubItemPoints = customerClulbItems.Select(cci => cci.ReceivedPoints);
            var customerClubLevel = await _customerClubService.GetCustomerClubLevelByIdAsync(levelId);

            try
            {
                var points = 0;
                foreach (var customerClub in customerClubRecords)
                {
                    var customer = await _customerService.GetCustomerByIdAsync(customerClub.CustomerId);
                    points += await _customerClubService.CalculateCustomerClubPoints(customerClub.CustomerId);
                    if (points <= customerClubLevel.PointsTo && points >= customerClubLevel.PointsFrom)
                    {
                        await _customerClubService.AddCustomerclubSystemRecord(customer, points * -1);
                    }
                    points = 0;
                }
                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.CustomerClub.Points.Reset"));
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }

            return RedirectToAction("Configure");
        }

        [HttpPost, ActionName("ResetAllCustomerClubPoints")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> ResetAllCustomerClubPoints()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();

            var customerClubRecords = await _customerClubService.SearchCustomerClubAsync("", new int[] { }, new int[] { }, isNotSystem: true);
            var customerClulbItems = await _customerClubService.GetCustomerClubItemsByCustomerClubIds(customerClubRecords.Select(c => c.Id).ToArray());
            var customerClubItemPoints = customerClulbItems.Select(cci => cci.ReceivedPoints);
            var customerClubLevels = await _customerClubService.GetAllCustomerClubLevels();
            try
            {
                var points = 0;
                foreach (var customerClub in customerClubRecords)
                {
                    var customer = await _customerService.GetCustomerByIdAsync(customerClub.CustomerId);
                    foreach (var ccLevel in customerClubLevels)
                    {
                        points += await _customerClubService.CalculateCustomerClubPoints(customerClub.CustomerId);
                        if (points <= ccLevel.PointsTo && points >= ccLevel.PointsFrom)
                        {
                            await _customerClubService.AddCustomerclubSystemRecord(customer, points * -1);
                            points = 0;
                        }
                    }
                }
                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.CustomerClub.Points.Reset"));
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }
            return RedirectToAction("Configure");
        }

        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> RemovePriceRange(int Id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
                return await AccessDeniedDataTablesJson();

            await _customerClubService.RemoveCustomerClubDiscountRange(Id);
            return Json("true");
        }

        //public virtual async Task DeleteRange(int rangeId)
        //{
        //    return;
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomerClub))
        //        return await AccessDeniedDataTablesJson();

        //}
        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ApproveCustomerClub))
                return AccessDeniedView();

            //try to get a customer with the specified id
            var customerClub = await _customerClubService.GetCustomerClubByIdAsync(id);
            if (customerClub == null || customerClub.Deleted)
                return RedirectToAction("List");

            //prepare model
            var model = await _customerClubModelFactory.PrepareCustomerClubModelAsync(null, customerClub);

            return View(model);
        }

        //[HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        //[FormValueRequired("save", "save-continue")]
        //public virtual async Task<IActionResult> Edit(CustomerClubModel model, bool continueEditing)
        //{
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ApproveCustomerClub))
        //        return AccessDeniedView();

        //    //try to get a customer with the specified id
        //    var customerClub = await _customerClubService.GetCustomerClubByIdAsync(model.Id);
        //    if (customerClub == null || customerClub.Deleted)
        //        return RedirectToAction("List");

        //    customerClub.IsActive = model.IsActive;

        //    await _customerClubService.UpdateCustomerClubAsync(customerClub);

        //    //prepare model
        //    model = await _customerClubModelFactory.PrepareCustomerClubModelAsync(model,customerClub);

        //    //if we got this far, something failed, redisplay form
        //    return View(model);
        //}


        //public virtual async Task<IActionResult> ActivateCustomerClub(CustomerClubModel model, int id)
        //{
        //    if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ApproveCustomerClub))
        //        return AccessDeniedView();

        //    //try to get a customer with the specified id
        //    var customerClub = await _customerClubService.GetCustomerClubByIdAsync(model.Id);
        //    if (customerClub == null || customerClub.Deleted)
        //        return RedirectToAction("List");

        //    customerClub.IsActive = true;
        //    await _customerClubService.UpdateCustomerClubAsync(customerClub);
        //    model = await _customerClubModelFactory.PrepareCustomerClubModelAsync(model, customerClub);
        //    return View(model);
        //}



    }
}