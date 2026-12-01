using Application.Authentication;
using Application.Authentication.Interfaces;
using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Customers;
using Application.Customers.Interfaces;
using Application.Customers.Requests;
using Application.Directory.Interfaces;
using Application.Events.Customers;
using Application.ExportImport;
using Application.Gdpr;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Media.Interfaces;
using Application.Messages.Interfaces;
using Application.OneTimePassword;
using Application.Orders.Interfaces;
using Application.Security;
using Application.Tax.Interfaces;
using Domain;
using Domain.Defaults;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Customers;
using Domain.Entities.Customers.Enums;
using Domain.Entities.Directory;
using Domain.Entities.Gdpr;
using Domain.Entities.Gdpr.Enums;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.Interfaces.Infrastructure;
using Framework;
using Framework.Controllers;
using Framework.Models.Customer;
using Framework.Mvc.Filters;
using Framework.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Presentation.Extensions;
using Presentation.Factories;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Extensions.Events;
using SharedKernel.Helpers;
using SharedKernel.Http.Extensions;
using SharedKernel.Settings;
using SharedKernel.Settings.Common;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Gdpr;
using SharedKernel.Settings.Localization;
using SharedKernel.Settings.Media;
using SharedKernel.Settings.Security;
using SharedKernel.Settings.Tax;

namespace Presentation.Controllers
{
    [AutoValidateAntiforgeryToken]
    public partial class CustomerController : BasePublicController
    {
        #region Fields

        private readonly AddressSettings _addressSettings;
        private readonly CaptchaSettings _captchaSettings;
        private readonly CustomerSettings _customerSettings;
        private readonly DateTimeSettings _dateTimeSettings;
        private readonly IDownloadService _downloadService;
        private readonly GdprSettings _gdprSettings;
        private readonly IAddressAttributeParser _addressAttributeParser;
        private readonly IAddressModelFactory _addressModelFactory;
        private readonly IAddressService _addressService;
        private readonly IAuthenticationService _authenticationService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ICurrencyService _currencyService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerAttributeParser _customerAttributeParser;
        private readonly ICustomerAttributeService _customerAttributeService;
        private readonly ICustomerModelFactory _customerModelFactory;
        private readonly ICustomerRegistrationService _customerRegistrationService;
        private readonly ICustomerService _customerService;
        private readonly IEventPublisher _eventPublisher;
        private readonly IExportManager _exportManager;
        private readonly IExternalAuthenticationService _externalAuthenticationService;
        private readonly IGdprService _gdprService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IGiftCardService _giftCardService;
        private readonly ILocalizationService _localizationService;
        private readonly Application.Logging.ILogger _logger;
        private readonly IMultiFactorAuthenticationService _multiFactorAuthenticationService;
        private readonly INewsLetterSubscriptionService _newsLetterSubscriptionService;
        private readonly INotificationService _notificationService;
        private readonly IOrderService _orderService;
        private readonly IPictureService _pictureService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IProductService _productService;
        private readonly ICityService _cityService;
        private readonly IStoreContext _storeContext;
        private readonly ITaxService _taxService;
        private readonly IWorkContext _workContext;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly LocalizationSettings _localizationSettings;
        private readonly MediaSettings _mediaSettings;
        private readonly MultiFactorAuthenticationSettings _multiFactorAuthenticationSettings;
        private readonly StoreInformationSettings _storeInformationSettings;
        private readonly TaxSettings _taxSettings;
        private readonly IWorkflowSMSService _workflowSMSService;
        private readonly IGiftCardModelFactory _giftCardModelFactory;
        private readonly IOneTimePasswordAuthenticationService _oneTimePasswordAuthenticationService;
        private readonly IEncryptionService _encryptionService;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IZoneService _zoneService;

        #endregion

        #region Ctor

        public CustomerController(AddressSettings addressSettings,
            CaptchaSettings captchaSettings,
            CustomerSettings customerSettings,
            DateTimeSettings dateTimeSettings,
            IDownloadService downloadService,
            GdprSettings gdprSettings,
            IAddressAttributeParser addressAttributeParser,
            IAddressModelFactory addressModelFactory,
            IAddressService addressService,
            IAuthenticationService authenticationService,
            IStateProvinceService stateProvinceService,
            ICurrencyService currencyService,
            ICustomerActivityService customerActivityService,
            ICustomerAttributeParser customerAttributeParser,
            ICustomerAttributeService customerAttributeService,
            ICustomerModelFactory customerModelFactory,
            ICustomerRegistrationService customerRegistrationService,
            ICustomerService customerService,
            IEventPublisher eventPublisher,
            IExportManager exportManager,
            IExternalAuthenticationService externalAuthenticationService,
            IGdprService gdprService,
            IGenericAttributeService genericAttributeService,
            IGiftCardService giftCardService,
            ILocalizationService localizationService,
            Application.Logging.ILogger logger,
            IMultiFactorAuthenticationService multiFactorAuthenticationService,
            INewsLetterSubscriptionService newsLetterSubscriptionService,
            INotificationService notificationService,
            IOrderService orderService,
            IPictureService pictureService,
            IPriceFormatter priceFormatter,
            IProductService productService,
            ICityService cityService,
            IStoreContext storeContext,
            ITaxService taxService,
            IWorkContext workContext,
            IWorkflowMessageService workflowMessageService,
            LocalizationSettings localizationSettings,
            MediaSettings mediaSettings,
            MultiFactorAuthenticationSettings multiFactorAuthenticationSettings,
            StoreInformationSettings storeInformationSettings,
            TaxSettings taxSettings,
            IWorkflowSMSService workflowSMSService,
            IGiftCardModelFactory giftCardModelFactory,
            IOneTimePasswordAuthenticationService oneTimePasswordAuthenticationService,
            IEncryptionService encryptionService,
            IStaticCacheManager staticCacheManager, IZoneService zoneService)
        {
            _addressSettings = addressSettings;
            _captchaSettings = captchaSettings;
            _customerSettings = customerSettings;
            _dateTimeSettings = dateTimeSettings;
            _downloadService = downloadService;
            _gdprSettings = gdprSettings;
            _addressAttributeParser = addressAttributeParser;
            _addressModelFactory = addressModelFactory;
            _addressService = addressService;
            _authenticationService = authenticationService;
            _stateProvinceService = stateProvinceService;
            _currencyService = currencyService;
            _customerActivityService = customerActivityService;
            _customerAttributeParser = customerAttributeParser;
            _customerAttributeService = customerAttributeService;
            _customerModelFactory = customerModelFactory;
            _customerRegistrationService = customerRegistrationService;
            _customerService = customerService;
            _eventPublisher = eventPublisher;
            _exportManager = exportManager;
            _externalAuthenticationService = externalAuthenticationService;
            _gdprService = gdprService;
            _genericAttributeService = genericAttributeService;
            _giftCardService = giftCardService;
            _localizationService = localizationService;
            _logger = logger;
            _multiFactorAuthenticationService = multiFactorAuthenticationService;
            _newsLetterSubscriptionService = newsLetterSubscriptionService;
            _notificationService = notificationService;
            _orderService = orderService;
            _pictureService = pictureService;
            _priceFormatter = priceFormatter;
            _productService = productService;
            _cityService = cityService;
            _storeContext = storeContext;
            _taxService = taxService;
            _workContext = workContext;
            _workflowMessageService = workflowMessageService;
            _localizationSettings = localizationSettings;
            _mediaSettings = mediaSettings;
            _multiFactorAuthenticationSettings = multiFactorAuthenticationSettings;
            _storeInformationSettings = storeInformationSettings;
            _taxSettings = taxSettings;
            _workflowSMSService = workflowSMSService;
            _giftCardModelFactory = giftCardModelFactory;
            _oneTimePasswordAuthenticationService = oneTimePasswordAuthenticationService;
            _encryptionService = encryptionService;
            _staticCacheManager = staticCacheManager;
            _zoneService = zoneService;
        }

        #endregion

        #region Utilities

        protected virtual void ValidateRequiredConsents(List<GdprConsent> consents, IFormCollection form)
        {
            foreach (var consent in consents)
            {
                var controlId = $"consent{consent.Id}";
                var cbConsent = form[controlId];
                if (StringValues.IsNullOrEmpty(cbConsent) || !cbConsent.ToString().Equals("on"))
                {
                    ModelState.AddModelError("", consent.RequiredMessage);
                }
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<string> ParseSelectedProviderAsync(IFormCollection form)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            var multiFactorAuthenticationProviders = _multiFactorAuthenticationService.GetActiveMethods();
            foreach (var provider in multiFactorAuthenticationProviders)
            {
                var controlId = $"provider_{provider.SystemName}";

                var curProvider = form[controlId];
                if (!StringValues.IsNullOrEmpty(curProvider))
                {
                    var selectedProvider = curProvider.ToString();
                    if (!string.IsNullOrEmpty(selectedProvider))
                    {
                        return selectedProvider;
                    }
                }
            }
            return string.Empty;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<string> ParseCustomCustomerAttributesAsync(IFormCollection form)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            var attributesXml = "";
            var attributes = await _customerAttributeService.GetAllCustomerAttributesAsync();
            foreach (var attribute in attributes)
            {
                var controlId = $"{SiteGeekCustomerServicesDefaults.CustomerAttributePrefix}{attribute.Id}";
                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                        {
                            var ctrlAttributes = form[controlId];
                            if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                            {
                                var selectedAttributeId = int.Parse(ctrlAttributes);
                                if (selectedAttributeId > 0)
                                    attributesXml = _customerAttributeParser.AddCustomerAttribute(attributesXml,
                                        attribute, selectedAttributeId.ToString());
                            }
                        }
                        break;
                    case AttributeControlType.Checkboxes:
                        {
                            var cblAttributes = form[controlId];
                            if (!StringValues.IsNullOrEmpty(cblAttributes))
                            {
                                foreach (var item in cblAttributes.ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    var selectedAttributeId = int.Parse(item);
                                    if (selectedAttributeId > 0)
                                        attributesXml = _customerAttributeParser.AddCustomerAttribute(attributesXml,
                                            attribute, selectedAttributeId.ToString());
                                }
                            }
                        }
                        break;
                    case AttributeControlType.ReadonlyCheckboxes:
                        {
                            //load read-only (already server-side selected) values
                            var attributeValues = await _customerAttributeService.GetCustomerAttributeValuesAsync(attribute.Id);
                            foreach (var selectedAttributeId in attributeValues
                                .Where(v => v.IsPreSelected)
                                .Select(v => v.Id)
                                .ToList())
                            {
                                attributesXml = _customerAttributeParser.AddCustomerAttribute(attributesXml,
                                    attribute, selectedAttributeId.ToString());
                            }
                        }
                        break;
                    case AttributeControlType.TextBox:
                    case AttributeControlType.MultilineTextbox:
                        {
                            var ctrlAttributes = form[controlId];
                            if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                            {
                                var enteredText = ctrlAttributes.ToString().Trim();
                                attributesXml = _customerAttributeParser.AddCustomerAttribute(attributesXml,
                                    attribute, enteredText);
                            }
                        }
                        break;
                    case AttributeControlType.Datepicker:
                    case AttributeControlType.ColorSquares:
                    case AttributeControlType.ImageSquares:
                    case AttributeControlType.FileUpload:
                    //not supported customer attributes
                    default:
                        break;
                }
            }

            return attributesXml;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task LogGdprAsync(Customer customer, CustomerInfoModel oldCustomerInfoModel,
            CustomerInfoModel newCustomerInfoModel, IFormCollection form)
        {
            try
            {
                //consents
                var consents = (await _gdprService.GetAllConsentsAsync()).Where(consent => consent.DisplayOnCustomerInfoPage).ToList();
                foreach (var consent in consents)
                {
                    var previousConsentValue = await _gdprService.IsConsentAcceptedAsync(consent.Id, (await _workContext.GetCurrentCustomerAsync()).Id);
                    var controlId = $"consent{consent.Id}";
                    var cbConsent = form[controlId];
                    if (!StringValues.IsNullOrEmpty(cbConsent) && cbConsent.ToString().Equals("on"))
                    {
                        //agree
                        if (!previousConsentValue.HasValue || !previousConsentValue.Value)
                        {
                            await _gdprService.InsertLogAsync(customer, consent.Id, GdprRequestType.ConsentAgree, consent.Message);
                        }
                    }
                    else
                    {
                        //disagree
                        if (!previousConsentValue.HasValue || previousConsentValue.Value)
                        {
                            await _gdprService.InsertLogAsync(customer, consent.Id, GdprRequestType.ConsentDisagree, consent.Message);
                        }
                    }
                }

                //newsletter subscriptions
                if (_gdprSettings.LogNewsletterConsent)
                {
                    if (oldCustomerInfoModel.Newsletter && !newCustomerInfoModel.Newsletter)
                        await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ConsentDisagree, await _localizationService.GetResourceAsync("Gdpr.Consent.Newsletter"));
                    if (!oldCustomerInfoModel.Newsletter && newCustomerInfoModel.Newsletter)
                        await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ConsentAgree, await _localizationService.GetResourceAsync("Gdpr.Consent.Newsletter"));
                }

                //user profile changes
                if (!_gdprSettings.LogUserProfileChanges)
                    return;

                if (oldCustomerInfoModel.Gender != newCustomerInfoModel.Gender)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.Gender")} = {newCustomerInfoModel.Gender}");

                if (oldCustomerInfoModel.FirstName != newCustomerInfoModel.FirstName)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.FirstName")} = {newCustomerInfoModel.FirstName}");

                if (oldCustomerInfoModel.LastName != newCustomerInfoModel.LastName)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.LastName")} = {newCustomerInfoModel.LastName}");

                if (oldCustomerInfoModel.ParseDateOfBirth() != newCustomerInfoModel.ParseDateOfBirth())
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.DateOfBirth")} = {newCustomerInfoModel.ParseDateOfBirth()}");

                if (oldCustomerInfoModel.Email != newCustomerInfoModel.Email)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.Email")} = {newCustomerInfoModel.Email}");

                if (oldCustomerInfoModel.Company != newCustomerInfoModel.Company)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.Company")} = {newCustomerInfoModel.Company}");

                if (oldCustomerInfoModel.StreetAddress != newCustomerInfoModel.StreetAddress)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.StreetAddress")} = {newCustomerInfoModel.StreetAddress}");

                if (oldCustomerInfoModel.StreetAddress2 != newCustomerInfoModel.StreetAddress2)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.StreetAddress2")} = {newCustomerInfoModel.StreetAddress2}");

                if (oldCustomerInfoModel.ZipPostalCode != newCustomerInfoModel.ZipPostalCode)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.ZipPostalCode")} = {newCustomerInfoModel.ZipPostalCode}");

                if (oldCustomerInfoModel.City != newCustomerInfoModel.City)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.City")} = {newCustomerInfoModel.City}");

                if (oldCustomerInfoModel.County != newCustomerInfoModel.County)
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.County")} = {newCustomerInfoModel.County}");

                if (oldCustomerInfoModel.StateProvinceId != newCustomerInfoModel.StateProvinceId)
                {
                    var stateProvinceName = (await _stateProvinceService.GetStateProvinceByIdAsync(newCustomerInfoModel.StateProvinceId))?.Name;
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.StateProvince")} = {stateProvinceName}");
                }

                if (oldCustomerInfoModel.CityId != newCustomerInfoModel.CityId)
                {
                    var cityName = (await _cityService.GetCityByIdAsync(newCustomerInfoModel.CityId))?.Name;
                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ProfileChanged, $"{await _localizationService.GetResourceAsync("Account.Fields.City")} = {cityName}");
                }
            }
            catch (Exception exception)
            {
                await _logger.ErrorAsync(exception.Message, exception, customer);
            }
        }

        #endregion

        #region Methods

        #region Login / logout

        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> Login(bool? checkoutAsGuest)
        {
            var model = await _customerModelFactory.PrepareLoginModelAsync(checkoutAsGuest);

            return View(model);
        }

        [HttpPost]
        [ValidateCaptcha]
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> Login(LoginModel model, string returnUrl, bool captchaValid)
        {
            //validate CAPTCHA
            if (_captchaSettings.Enabled && _captchaSettings.ShowOnLoginPage && !captchaValid)
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Common.WrongCaptchaMessage"));
            }

            if (ModelState.IsValid)
            {
                var customerUserName = model.Username?.Trim();
                var customerEmail = model.Email?.Trim();
                var userNameOrEmail = _customerSettings.UsernamesEnabled ? customerUserName : customerEmail;

                var loginResult = await _customerRegistrationService.ValidateCustomerAsync(userNameOrEmail, model.Password);
                switch (loginResult)
                {
                    case CustomerLoginResults.Successful:
                        {
                            var customer = _customerSettings.UsernamesEnabled
                                ? await _customerService.GetCustomerByUsernameAsync(customerUserName)
                                : await _customerService.GetCustomerByEmailAsync(customerEmail);

                            return await _customerRegistrationService.SignInCustomerAsync(customer, returnUrl, model.RememberMe);
                        }
                    case CustomerLoginResults.MultiFactorAuthenticationRequired:
                        {
                            var customerMultiFactorAuthenticationInfo = new CustomerMultiFactorAuthenticationInfo
                            {
                                UserName = userNameOrEmail,
                                RememberMe = model.RememberMe,
                                ReturnUrl = returnUrl
                            };
                            HttpContext.Session.Set(SiteGeekCustomerDefaults.CustomerMultiFactorAuthenticationInfo, customerMultiFactorAuthenticationInfo);
                            return RedirectToRoute("MultiFactorVerification");
                        }
                    case CustomerLoginResults.CustomerNotExist:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials.CustomerNotExist"));
                        break;
                    case CustomerLoginResults.Deleted:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials.Deleted"));
                        break;
                    case CustomerLoginResults.NotActive:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials.NotActive"));
                        break;
                    case CustomerLoginResults.NotRegistered:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials.NotRegistered"));
                        break;
                    case CustomerLoginResults.LockedOut:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials.LockedOut"));
                        break;
                    case CustomerLoginResults.WrongPassword:
                    default:
                        ModelState.AddModelError("", await _localizationService.GetResourceAsync("Account.Login.WrongCredentials"));
                        break;
                }
            }

            //If we got this far, something failed, redisplay form
            model = await _customerModelFactory.PrepareLoginModelAsync(model.CheckoutAsGuest);
            return View(model);
        }

        /// <summary>
        /// The entry point for injecting a plugin component of type "MultiFactorAuth"
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user verification page for Multi-factor authentication. Served by an authentication provider.
        /// </returns>
        public virtual async Task<IActionResult> MultiFactorVerification()
        {
            if (!_multiFactorAuthenticationService.HasAnyActive())
                return RedirectToRoute("Login");

            var customerMultiFactorAuthenticationInfo = HttpContext.Session.Get<CustomerMultiFactorAuthenticationInfo>(SiteGeekCustomerDefaults.CustomerMultiFactorAuthenticationInfo);
            var userName = customerMultiFactorAuthenticationInfo.UserName;
            if (string.IsNullOrEmpty(userName))
                return RedirectToRoute("HomePage");

            var customer = _customerSettings.UsernamesEnabled ? await _customerService.GetCustomerByUsernameAsync(userName) : await _customerService.GetCustomerByEmailAsync(userName);
            if (customer == null)
                return RedirectToRoute("HomePage");

            var selectedProvider = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute);
            if (string.IsNullOrEmpty(selectedProvider))
                return RedirectToRoute("HomePage");

            var model = new MultiFactorAuthenticationProviderModel();
            model = await _customerModelFactory.PrepareMultiFactorAuthenticationProviderModelAsync(model, selectedProvider, true);

            return View(model);
        }

        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> Logout()
        {
            if (_workContext.OriginalCustomerIfImpersonated != null)
            {
                //activity log
                await _customerActivityService.InsertActivityAsync(_workContext.OriginalCustomerIfImpersonated, "Impersonation.Finished",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.Impersonation.Finished.StoreOwner"),
                        (await _workContext.GetCurrentCustomerAsync()).Email, (await _workContext.GetCurrentCustomerAsync()).Id),
                    await _workContext.GetCurrentCustomerAsync());

                await _customerActivityService.InsertActivityAsync("Impersonation.Finished",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.Impersonation.Finished.Customer"),
                        _workContext.OriginalCustomerIfImpersonated.Email, _workContext.OriginalCustomerIfImpersonated.Id),
                    _workContext.OriginalCustomerIfImpersonated);

                //logout impersonated customer
                await _genericAttributeService
                    .SaveAttributeAsync<int?>(_workContext.OriginalCustomerIfImpersonated, SiteGeekCustomerDefaults.ImpersonatedCustomerIdAttribute, null);

                //redirect back to customer details page (admin area)
                return RedirectToAction("Edit", "Customer", new { id = (await _workContext.GetCurrentCustomerAsync()).Id, area = AreaNames.ADMIN });
            }

            //activity log
            await _customerActivityService.InsertActivityAsync(await _workContext.GetCurrentCustomerAsync(), "PublicStore.Logout",
                await _localizationService.GetResourceAsync("ActivityLog.PublicStore.Logout"), await _workContext.GetCurrentCustomerAsync());

            //standard logout 
            await _authenticationService.SignOutAsync();

            //raise logged out event       
            await _eventPublisher.PublishAsync(new CustomerLoggedOutEvent(await _workContext.GetCurrentCustomerAsync()));

            //EU Cookie
            if (_storeInformationSettings.DisplayEuCookieLawWarning)
            {
                //the cookie law message should not pop up immediately after logout.
                //otherwise, the user will have to click it again...
                //and thus next visitor will not click it... so violation for that cookie law..
                //the only good solution in this case is to store a temporary variable
                //indicating that the EU cookie popup window should not be displayed on the next page open (after logout redirection to homepage)
                //but it'll be displayed for further page loads
                TempData[$"{SiteGeekCookieDefaults.Prefix}{SiteGeekCookieDefaults.IgnoreEuCookieLawWarning}"] = true;
            }

            return RedirectToRoute("Homepage");
        }

        #endregion

        #region Password recovery

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> PasswordRecovery()
        {
            var model = new PasswordRecoveryModel();
            model = await _customerModelFactory.PreparePasswordRecoveryModelAsync(model);
            return View(model);
        }

        [ValidateCaptcha]
        [HttpPost, ActionName("PasswordRecovery")]
        [FormValueRequired("send-email")]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> PasswordRecoverySend(PasswordRecoveryModel model, bool captchaValid)
        {
            // validate CAPTCHA
            if (_captchaSettings.Enabled && _captchaSettings.ShowOnForgotPasswordPage && !captchaValid)
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Common.WrongCaptchaMessage"));
            }

            if (ModelState.IsValid)
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(model.Username);
                if (customer != null && customer.Active && !customer.Deleted)
                {
                    if (!string.IsNullOrEmpty(model.Code) || !model.SendVerificationAgainrecovery)
                    {
                        await ConfirmRecoveryBySMS(model, customer);
                        if (model.Result == "changepassword")
                            return RedirectToRoute("Homepage", null);
                    }
                    else
                    {
                        await RecoveryBySMS(model, customer);
                        model.IsCodeSent = true;
                    }
                }
                else
                {
                    model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.EmailNotFound");
                }
            }

            model = await _customerModelFactory.PreparePasswordRecoveryModelAsync(model);

            return View(model);
        }

        private async Task RecoveryPassword(PasswordRecoveryModel model, Customer customer)
        {
            //save token and current date
            var passwordRecoveryToken = CommonHelper.GenerateRandomDigitCode(6).ToString();
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenAttribute,
               passwordRecoveryToken);

            DateTime? generatedDateTime = DateTime.UtcNow;
            await _genericAttributeService.SaveAttributeAsync(customer,
                SiteGeekCustomerDefaults.PasswordRecoveryTokenDateGeneratedAttribute, generatedDateTime);

            if (CommonHelper.IsValidEmail(model.Username))
            {
                //send email
                await _workflowMessageService.SendCustomerPasswordRecoveryMessageAsync(customer,
                    (await _workContext.GetWorkingLanguageAsync()).Id);
            }
            if (CommonHelper.IsValidMobile(model.Username))
            {
                //send sms
                await _workflowSMSService.SendCustomerPasswordRecoveryMessageAsync(customer);
            }
            model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.EmailHasBeenSent");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="customer"></param>
        /// <returns></returns>
        private async Task RecoveryBySMS(PasswordRecoveryModel model, Customer customer)
        {
            //save token and current date
            var datetime = await _genericAttributeService.GetAttributeAsync<DateTime>(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenDateGeneratedAttribute);
            if (DateTime.UtcNow <= datetime.AddMinutes(3))
            {
                model.Result = await _localizationService.GetResourceAsync("passwordrecovery.wait");
                model.IsCodeSent = true;
                return;
            }
            var passwordRecoveryToken = CommonHelper.GenerateRandomDigitCode(4).ToString();
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PasswordRecoverySMSAttribute,
                passwordRecoveryToken.ToString());
            DateTime? generatedDateTime = DateTime.UtcNow;
            await _genericAttributeService.SaveAttributeAsync(customer,
                SiteGeekCustomerDefaults.PasswordRecoveryTokenDateGeneratedAttribute, generatedDateTime);

            //send sms
            await _workflowSMSService.SendCustomerPasswordRecoverySMSAsync(customer, passwordRecoveryToken.ToString());

            model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.EmailHasBeenSent");
        }

        /// <summary>
        /// Confirm password recovery code by sms
        /// </summary>
        /// <param name="model"></param>
        /// <param name="customer"></param>
        /// <returns></returns>
        private async Task ConfirmRecoveryBySMS(PasswordRecoveryModel model, Customer customer)
        {
            //save token and current date
            var code = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PasswordRecoverySMSAttribute);
            var datetime = await _genericAttributeService.GetAttributeAsync<DateTime>(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenDateGeneratedAttribute);
            if (DateTime.UtcNow > datetime.AddMinutes(3))
            {
                model.Result = await _localizationService.GetResourceAsync("passwordrecovery.expired");
                await RecoveryBySMS(model, customer);
                model.IsCodeSent = true;
                return;
            }
            else
            {
                if (code.Equals(model.Code))
                {
                    var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                    if (await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                    {
                        //Already registered customer. 
                        await _authenticationService.SignOutAsync();

                        //raise logged out event       
                        await _eventPublisher.PublishAsync(new CustomerLoggedOutEvent(await _workContext.GetCurrentCustomerAsync()));

                        //Save a new record
                        await _workContext.SetCurrentCustomerAsync(customer);
                    }
                    var customerPasswords = await _customerService.GetCustomerPasswordsAsync(customer.Id);
                    foreach (var item in customerPasswords)
                    {
                        item.CreatedOnUtc = DateTime.Now.AddYears(-2);
                        await _customerService.UpdateCustomerPasswordAsync(item);
                    }
                    var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerPasswordLifetimeCacheKey, customer);
                    await _staticCacheManager.RemoveAsync(cacheKey);
                    await _authenticationService.SignInAsync(customer, true);
                    model.Result = "changepassword";
                }
            }
        }

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> PasswordRecoveryConfirm(string token, string email, Guid guid)
        {
            //For backward compatibility with previous versions where email was used as a parameter in the URL
            var customer = await _customerService.GetCustomerByEmailAsync(email)
                ?? await _customerService.GetCustomerByGuidAsync(guid);

            if (customer == null)
                return RedirectToRoute("Homepage");

            var model = new PasswordRecoveryConfirmModel { ReturnUrl = Url.RouteUrl("Homepage") };
            if (string.IsNullOrEmpty(await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenAttribute)))
            {
                model.DisablePasswordChanging = true;
                model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.PasswordAlreadyHasBeenChanged");
                return View(model);
            }

            //validate token
            if (!await _customerService.IsPasswordRecoveryTokenValidAsync(customer, token))
            {
                model.DisablePasswordChanging = true;
                model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.WrongToken");
                return View(model);
            }

            //validate token expiration date
            if (await _customerService.IsPasswordRecoveryLinkExpiredAsync(customer))
            {
                model.DisablePasswordChanging = true;
                model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.LinkExpired");
                return View(model);
            }

            return View(model);
        }

        [HttpPost, ActionName("PasswordRecoveryConfirm")]
        [FormValueRequired("set-password")]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> PasswordRecoveryConfirmPOST(string token, string email, Guid guid, PasswordRecoveryConfirmModel model)
        {
            //For backward compatibility with previous versions where email was used as a parameter in the URL
            var customer = await _customerService.GetCustomerByEmailAsync(email)
                ?? await _customerService.GetCustomerByGuidAsync(guid);

            if (customer == null)
                return RedirectToRoute("Homepage");

            model.ReturnUrl = Url.RouteUrl("Homepage");

            //validate token
            if (!await _customerService.IsPasswordRecoveryTokenValidAsync(customer, token))
            {
                model.DisablePasswordChanging = true;
                model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.WrongToken");
                return View(model);
            }

            //validate token expiration date
            if (await _customerService.IsPasswordRecoveryLinkExpiredAsync(customer))
            {
                model.DisablePasswordChanging = true;
                model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.LinkExpired");
                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            var response = await _customerRegistrationService
                .ChangePasswordAsync(new ChangePasswordRequest(customer.Username, false, _customerSettings.DefaultPasswordFormat, model.NewPassword));
            if (!response.Success)
            {
                model.Result = string.Join(';', response.Errors);
                return View(model);
            }

            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenAttribute, "");

            //authenticate customer after changing password
            await _customerRegistrationService.SignInCustomerAsync(customer, null, true);

            model.DisablePasswordChanging = true;
            model.Result = await _localizationService.GetResourceAsync("Account.PasswordRecovery.PasswordHasBeenChanged");
            return View(model);
        }

        #endregion     

        #region Register

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> Register(string returnUrl, RegisterModel registerModel = null)
        {
            //check whether registration is allowed
            if (_customerSettings.UserRegistrationType == UserRegistrationType.Disabled)
                return RedirectToRoute("RegisterResult", new { resultId = (int)UserRegistrationType.Disabled, returnUrl });
            var model = registerModel;
            model = await _customerModelFactory.PrepareRegisterModelAsync(model, false, setDefaultValues: true);

            return View(model);
        }

        public virtual async Task<IActionResult> SetPasswordAsync()
        {
            var model = await _customerModelFactory.PrepareChangePasswordModelAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateCaptcha]
        [ValidateHoneypot]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> Register(RegisterModel model, string returnUrl, bool captchaValid, IFormCollection form)
        {
            //check whether registration is allowed
            if (_customerSettings.UserRegistrationType == UserRegistrationType.Disabled)
                return RedirectToRoute("RegisterResult", new { resultId = (int)UserRegistrationType.Disabled, returnUrl, model.Phonenumber });

            if (await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
            {
                //Already registered customer. 
                await _authenticationService.SignOutAsync();

                //raise logged out event       
                await _eventPublisher.PublishAsync(new CustomerLoggedOutEvent(await _workContext.GetCurrentCustomerAsync()));

                //Save a new record
                await _workContext.SetCurrentCustomerAsync(await _customerService.InsertGuestCustomerAsync());
            }
            var customer = await _workContext.GetCurrentCustomerAsync();
            customer.RegisteredInStoreId = (await _storeContext.GetCurrentStoreAsync()).Id;

            //custom customer attributes
            //var customerAttributesXml = await ParseCustomCustomerAttributesAsync(form);
            //var customerAttributeWarnings = await _customerAttributeParser.GetAttributeWarningsAsync(customerAttributesXml);
            //foreach (var error in customerAttributeWarnings)
            //{
            //    ModelState.AddModelError("", error);
            //}

            //validate CAPTCHA
            if (_captchaSettings.Enabled && _captchaSettings.ShowOnRegistrationPage && !captchaValid)
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Common.WrongCaptchaMessage"));
            }
            var phoneNumber = GetStandardPhoneNumber(model.Phonenumber);

            try
            {
                var oldCustomer = await _customerService.GetCustomerByUsernameAsync(phoneNumber);
                if (oldCustomer != null)
                    return Challenge();
                var otpMethod = _oneTimePasswordAuthenticationService
                        .GetBySystemName("Authentication.OneTimePassword")
                    ?? throw new SiteGeekException("OTP method couldn't be loaded");


                if (!string.IsNullOrEmpty(model.VerificationCode) && model.Phonenumber != null && !model.SendVerificationAgain)
                {
                    model.VerificationSent = true;
                    model.RemainingTime = 120;

                }

                if (model.VerificationSent == null || model.VerificationSent == false || model.SendVerificationAgain)
                {
                    await otpMethod.SendAuthenticationCodeAsync(model.Phonenumber);
                    model.VerificationSent = true;
                    model.Phonenumber = phoneNumber;
                    model.RemainingTime = 120;
                }
                else
                {
                    var authenticationResult = await otpMethod.AuthenticateAsync(phoneNumber, model.VerificationCode);
                    if (authenticationResult.Succeeded)
                    {
                        var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                        var currentCustomerPassword = await _customerService.GetCurrentPasswordAsync(currentCustomer.Id);
                        currentCustomerPassword.CreatedOnUtc = DateTime.Now.AddYears(-2);
                        await _customerService.UpdateCustomerPasswordAsync(currentCustomerPassword);
                        await _authenticationService.SignInAsync(currentCustomer, true);
                        return RedirectToRoute("RegisterResult", new { resultId = 5, returnUrl, phoneNumber });
                    }
                    else
                    {
                        model.SendVerificationAgain = false;
                        model.VerificationSent = true;
                        model.RegistrationWasSuccess = false;
                        return await Register(returnUrl, model);
                    }
                }
                return await Register(returnUrl, model);
            }
            catch (Exception ex)
            {
                await _logger.InsertLogAsync(Domain.Entities.Logging.Enums.LogLevel.Error, ex.Message, ex.StackTrace);
                model.VerificationSent = false;
                return await Register(returnUrl, model);
            }
            #region oldMethod
            //GDPR
            //if (_gdprSettings.GdprEnabled)
            //{
            //    var consents = (await _gdprService
            //        .GetAllConsentsAsync()).Where(consent => consent.DisplayDuringRegistration && consent.IsRequired).ToList();

            //    ValidateRequiredConsents(consents, form);
            //}

            //if (ModelState.IsValid)
            //{
            //model.Username = model.Phonenumber;
            //model.Email = model.Phonenumber + "@Tikakala.com";
            //var customerUserName = model.Username?.Trim();
            //var customerEmail = model.Email?.Trim();
            //var isApproved = _customerSettings.UserRegistrationType == UserRegistrationType.Standard;
            //var registrationRequest = new CustomerRegistrationRequest(customer,
            //    customerEmail,
            //    _customerSettings.UsernamesEnabled ? customerUserName : customerEmail,
            //    model.Password,
            //    _customerSettings.DefaultPasswordFormat,
            //    (await _storeContext.GetCurrentStoreAsync()).Id,
            //    isApproved);

            //var registrationResult = await _customerRegistrationService.RegisterCustomerAsync(registrationRequest);
            //if (registrationResult.Success)
            //{
            //    //properties
            //    if (_dateTimeSettings.AllowCustomersToSetTimeZone)
            //    {
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.TimeZoneIdAttribute, model.TimeZoneId);
            //    }
            //    //VAT number
            //    if (_taxSettings.EuVatEnabled)
            //    {
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.VatNumberAttribute, model.VatNumber);

            //        var (vatNumberStatus, _, vatAddress) = await _taxService.GetVatNumberStatusAsync(model.VatNumber);
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.VatNumberStatusIdAttribute, (int)vatNumberStatus);
            //        //send VAT number admin notification
            //        if (!string.IsNullOrEmpty(model.VatNumber) && _taxSettings.EuVatEmailAdminWhenNewVatSubmitted)
            //            await _workflowMessageService.SendNewVatSubmittedStoreOwnerNotificationAsync(customer, model.VatNumber, vatAddress, _localizationSettings.DefaultAdminLanguageId);
            //    }

            //    //form fields
            //    if (_customerSettings.GenderEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.GenderAttribute, model.Gender);
            //    if (_customerSettings.FirstNameEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FirstNameAttribute, model.FirstName);
            //    if (_customerSettings.LastNameEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.LastNameAttribute, model.LastName);
            //    if (_customerSettings.DateOfBirthEnabled)
            //    {
            //        var dateOfBirth = model.ParseDateOfBirth();
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.DateOfBirthAttribute, dateOfBirth);
            //    }
            //    if (_customerSettings.CompanyEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CompanyAttribute, model.Company);
            //    if (_customerSettings.StreetAddressEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddressAttribute, model.StreetAddress);
            //    if (_customerSettings.StreetAddress2Enabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddress2Attribute, model.StreetAddress2);
            //    if (_customerSettings.ZipPostalCodeEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute, model.ZipPostalCode);
            //    if (_customerSettings.CityEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityAttribute, model.City);
            //    if (_customerSettings.CountyEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CountyAttribute, model.County);
            //    if (_customerSettings.StateProvinceEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StateProvinceIdAttribute, model.StateProvinceId);
            //    if (_customerSettings.StateProvinceEnabled && _customerSettings.CityEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityIdAttribute,
            //            model.CityId);
            //    if (_customerSettings.PhoneEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PhoneAttribute, model.Phone);
            //    if (_customerSettings.FaxEnabled)
            //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FaxAttribute, model.Fax);

            //    //newsletter
            //    if (_customerSettings.NewsletterEnabled)
            //    {
            //        var isNewsletterActive = _customerSettings.UserRegistrationType != UserRegistrationType.EmailValidation;

            //        //save newsletter value
            //        var newsletter = await _newsLetterSubscriptionService.GetNewsLetterSubscriptionByEmailAndStoreIdAsync(customerEmail, (await _storeContext.GetCurrentStoreAsync()).Id);
            //        if (newsletter != null)
            //        {
            //            if (model.Newsletter)
            //            {
            //                newsletter.Active = isNewsletterActive;
            //                await _newsLetterSubscriptionService.UpdateNewsLetterSubscriptionAsync(newsletter);

            //                //GDPR
            //                if (_gdprSettings.GdprEnabled && _gdprSettings.LogNewsletterConsent)
            //                {
            //                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ConsentAgree, await _localizationService.GetResourceAsync("Gdpr.Consent.Newsletter"));
            //                }
            //            }
            //            //else
            //            //{
            //            //When registering, not checking the newsletter check box should not take an existing email address off of the subscription list.
            //            //_newsLetterSubscriptionService.DeleteNewsLetterSubscription(newsletter);
            //            //}
            //        }
            //        else
            //        {
            //            if (model.Newsletter)
            //            {
            //                await _newsLetterSubscriptionService.InsertNewsLetterSubscriptionAsync(new NewsLetterSubscription
            //                {
            //                    NewsLetterSubscriptionGuid = Guid.NewGuid(),
            //                    Email = customerEmail,
            //                    Active = isNewsletterActive,
            //                    StoreId = (await _storeContext.GetCurrentStoreAsync()).Id,
            //                    CreatedOnUtc = DateTime.UtcNow
            //                });

            //                //GDPR
            //                if (_gdprSettings.GdprEnabled && _gdprSettings.LogNewsletterConsent)
            //                {
            //                    await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ConsentAgree, await _localizationService.GetResourceAsync("Gdpr.Consent.Newsletter"));
            //                }
            //            }
            //        }
            //    }

            //    if (_customerSettings.AcceptPrivacyPolicyEnabled)
            //    {
            //        //privacy policy is required
            //        //GDPR
            //        if (_gdprSettings.GdprEnabled && _gdprSettings.LogPrivacyPolicyConsent)
            //        {
            //            await _gdprService.InsertLogAsync(customer, 0, GdprRequestType.ConsentAgree, await _localizationService.GetResourceAsync("Gdpr.Consent.PrivacyPolicy"));
            //        }
            //    }

            //    //GDPR
            //    if (_gdprSettings.GdprEnabled)
            //    {
            //        var consents = (await _gdprService.GetAllConsentsAsync()).Where(consent => consent.DisplayDuringRegistration).ToList();
            //        foreach (var consent in consents)
            //        {
            //            var controlId = $"consent{consent.Id}";
            //            var cbConsent = form[controlId];
            //            if (!StringValues.IsNullOrEmpty(cbConsent) && cbConsent.ToString().Equals("on"))
            //            {
            //                //agree
            //                await _gdprService.InsertLogAsync(customer, consent.Id, GdprRequestType.ConsentAgree, consent.Message);
            //            }
            //            else
            //            {
            //                //disagree
            //                await _gdprService.InsertLogAsync(customer, consent.Id, GdprRequestType.ConsentDisagree, consent.Message);
            //            }
            //        }
            //    }

            //    //save customer attributes
            //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CustomCustomerAttributes, customerAttributesXml);

            //    //insert default address (if possible)
            //    var defaultAddress = new Address
            //    {
            //        FirstName = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FirstNameAttribute),
            //        LastName = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.LastNameAttribute),
            //        Email = customer.Email,
            //        Company = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CompanyAttribute),
            //        CityId = await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.CityIdAttribute) > 0
            //            ? (int?)await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.CityIdAttribute)
            //            : null,
            //        County = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CountyAttribute),
            //        City = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CityAttribute),
            //        Address1 = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.StreetAddressAttribute),
            //        Address2 = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.StreetAddress2Attribute),
            //        ZipPostalCode = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute),
            //        PhoneNumber = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PhoneAttribute),
            //        FaxNumber = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FaxAttribute),
            //        CreatedOnUtc = customer.CreatedOnUtc
            //    };
            //    if (await _addressService.IsAddressValidAsync(defaultAddress))
            //    {
            //        //some validation
            //        if (defaultAddress.CityId == 0)
            //            defaultAddress.CityId = null;
            //        //set default address
            //        //customer.Addresses.Add(defaultAddress);

            //        await _addressService.InsertAddressAsync(defaultAddress);

            //        await _customerService.InsertCustomerAddressAsync(customer, defaultAddress);

            //        customer.BillingAddressId = defaultAddress.Id;
            //        customer.ShippingAddressId = defaultAddress.Id;

            //        await _customerService.UpdateCustomerAsync(customer);
            //    }

            //    //notifications
            //    if (_customerSettings.NotifyNewCustomerRegistration)
            //        await _workflowMessageService.SendCustomerRegisteredNotificationMessageAsync(customer,
            //            _localizationSettings.DefaultAdminLanguageId);

            //    //raise event       
            //    await _eventPublisher.PublishAsync(new CustomerRegisteredEvent(customer));

            //    switch (_customerSettings.UserRegistrationType)
            //    {
            //        case UserRegistrationType.EmailValidation:
            //            //email validation message
            //            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.AccountActivationTokenAttribute, Guid.NewGuid().ToString());
            //            await _workflowMessageService.SendCustomerEmailValidationMessageAsync(customer, (await _workContext.GetWorkingLanguageAsync()).Id);

            //            //result
            //            return RedirectToRoute("RegisterResult", new { resultId = (int)UserRegistrationType.EmailValidation, returnUrl });

            //        case UserRegistrationType.AdminApproval:
            //            return RedirectToRoute("RegisterResult", new { resultId = (int)UserRegistrationType.AdminApproval, returnUrl });

            //        case UserRegistrationType.Standard:
            //            //send customer welcome message
            //            await _workflowMessageService.SendCustomerWelcomeMessageAsync(customer, (await _workContext.GetWorkingLanguageAsync()).Id);
            //            await _workflowSMSService.SendCustomerWelcomeMessageAsync(customer);
            //            //raise event       
            //            await _eventPublisher.PublishAsync(new CustomerActivatedEvent(customer));

            //            returnUrl = Url.RouteUrl("RegisterResult", new { resultId = (int)UserRegistrationType.Standard, returnUrl });
            //            return await _customerRegistrationService.SignInCustomerAsync(customer, returnUrl, true);

            //        default:
            //            return RedirectToRoute("Homepage");
            //    }
            //}

            //errors
            //foreach (var error in registrationResult.Errors)
            //    ModelState.AddModelError("", error);
            //}

            #endregion
            //If we got this far, something failed, redisplay form
            //model = await _customerModelFactory.PrepareRegisterModelAsync(model, true);
        }

        private string GetStandardPhoneNumber(string phoneNumber)
        {
            if (phoneNumber.StartsWith("09"))
                return phoneNumber;

            if (phoneNumber.StartsWith("+98"))
                return $"0{phoneNumber[3..]}";

            if (phoneNumber.StartsWith("0098"))
                return $"0{phoneNumber[4..]}";

            if (phoneNumber.StartsWith("98"))
                return $"0{phoneNumber[2..]}";

            if (phoneNumber.StartsWith("98"))
                return $"0{phoneNumber[2..]}";

            return phoneNumber.StartsWith("9") ? $"0{phoneNumber}" : string.Empty;
        }

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> RegisterResult(int resultId, string returnUrl, string phoneNumber = "")
        {
            var model = await _customerModelFactory.PrepareRegisterResultModelAsync(resultId, returnUrl);
            model.PhoneNumber = phoneNumber;
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (resultId == 5)
            {
                return View(model);
            }
            else
            {
                if (currentCustomer.Username != phoneNumber)
                    return Challenge();
                //if(resultId == 5 && currentCustomer.Active)
                //    return RedirectToRoute("Homepage");
                return View(model);
            }
        }

        public virtual async Task<IActionResult> FillCustomerInformationPopup()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
                throw new ArgumentNullException("No Customer found");

            var model = new CustomerInformationModel()
            {
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Job = customer.JobName,
                NationalCode = customer.NationalCode,
                Sheba = customer.IBANNumber,
                Email = (customer.Email.Contains("@faresbazar.com") || customer.Email.Contains("@tikakala.com"))
                    ? ""
                    : customer.Email
            };

            return PartialView(model);
        }

        public virtual async Task<IActionResult> FillLegalCustomerInformationPopup()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
                throw new ArgumentNullException("No Customer found");

            var model = new CustomerLegalInformationModel()
            {
                Companyname = customer.Company,
                RegistrationNumber = customer.RegistrationNumber,
                NationalId = customer.NationalId,
                EconomicCode = customer.EconomicCode
            };
            return PartialView(model);
        }



        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> FillCustomerInformation(CustomerInformationModel model)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
                return NotFound("No Customer found");
            model.NationalCode = CommonHelper.ToEnglishNumber(model.NationalCode);
            if (!CommonHelper.IsValidNationalCode(model.NationalCode))
                ModelState.AddModelError("Nationalcode", "Nationalcode");
            if (ModelState.IsValid)
            {
                customer.Firstname = model.Firstname;
                customer.Lastname = model.Lastname;
                customer.NationalCode = model.NationalCode;
                customer.IBANNumber = model.Sheba;
                customer.JobName = model.Job;
                customer.Email = string.IsNullOrEmpty(model.Email)
                    ? customer.Username + "@faresbazar.com"
                    : model.Email;
                await _customerService.UpdateCustomerAsync(customer);
                return Ok();
            }

            return NotFound();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> FillLegalCustomerInformation(CustomerLegalInformationModel model)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
                return NotFound("No Customer found");
            if (ModelState.IsValid)
            {
                customer.Company = model.Companyname;
                customer.RegistrationNumber = model.RegistrationNumber;
                customer.NationalId = model.NationalId;
                customer.EconomicCode = model.EconomicCode;
                await _customerService.UpdateCustomerAsync(customer);
                return Ok();
            }

            return NotFound();
        }


        [HttpPost]
        public virtual async Task<IActionResult> SubmitValidationAsync(RegisterResultModel registerResultModel)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (registerResultModel.RegisterStateStep != 3)
            {
                if (!registerResultModel.Password.Equals(registerResultModel.ConfirmPassword))
                    return RedirectToRoute("RegisterResult", new { resultId = 6, registerResultModel.ReturnUrl, registerResultModel.PhoneNumber });
                var customerPassword = new CustomerPassword
                {
                    CustomerId = currentCustomer.Id,
                    PasswordFormat = _customerSettings.DefaultPasswordFormat,
                    CreatedOnUtc = DateTime.UtcNow
                };

                switch (_customerSettings.DefaultPasswordFormat)
                {
                    case PasswordFormat.Clear:
                        {
                            customerPassword.Password = registerResultModel.Password;
                        }
                        break;
                    case PasswordFormat.Encrypted:
                        {
                            customerPassword.Password = _encryptionService.EncryptText(registerResultModel.Password);
                        }
                        break;
                    case PasswordFormat.Hashed:
                        {
                            var saltKey = _encryptionService.CreateSaltKey(5);
                            customerPassword.PasswordSalt = saltKey;
                            customerPassword.Password = _encryptionService.CreatePasswordHash(registerResultModel.Password, saltKey, _customerSettings.HashedPasswordFormat);
                        }
                        break;
                }
                await _customerService.InsertCustomerPasswordAsync(customerPassword);
                var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerPasswordLifetimeCacheKey, currentCustomer);
                await _staticCacheManager.RemoveAsync(cacheKey);
                return RedirectToRoute("Homepage");
            }

            var otpMethod = _oneTimePasswordAuthenticationService
                                .GetBySystemName("Authentication.OneTimePassword")
                            ?? throw new SiteGeekException("OTP method couldn't be loaded");
            var result = await otpMethod.AuthenticateAsync(registerResultModel.PhoneNumber, registerResultModel.ValidationCode);
            if (result.Succeeded)
                return RedirectToRoute("RegisterResult", new { resultId = 3, registerResultModel.ReturnUrl, registerResultModel.PhoneNumber });
            else
                return RedirectToRoute("RegisterResult", new { resultId = 2, registerResultModel.ReturnUrl, registerResultModel.PhoneNumber });
        }

        [HttpPost]
        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> CheckUsernameAvailability(string username)
        {
            var usernameAvailable = false;
            var statusText = await _localizationService.GetResourceAsync("Account.CheckUsernameAvailability.NotAvailable");

            if (!UsernamePropertyValidator<string, string>.IsValid(username, _customerSettings))
            {
                statusText = await _localizationService.GetResourceAsync("Account.Fields.Username.NotValid");
            }
            else if (_customerSettings.UsernamesEnabled && !string.IsNullOrWhiteSpace(username))
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                if (currentCustomer != null &&
                    currentCustomer.Username != null &&
                    currentCustomer.Username.Equals(username, StringComparison.InvariantCultureIgnoreCase))
                {
                    statusText = await _localizationService.GetResourceAsync("Account.CheckUsernameAvailability.CurrentUsername");
                }
                else
                {
                    var customer = await _customerService.GetCustomerByUsernameAsync(username);
                    if (customer == null)
                    {
                        statusText = await _localizationService.GetResourceAsync("Account.CheckUsernameAvailability.Available");
                        usernameAvailable = true;
                    }
                }
            }

            return Json(new { Available = usernameAvailable, Text = statusText });
        }

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> AccountActivation(string token, string email, Guid guid)
        {
            //For backward compatibility with previous versions where email was used as a parameter in the URL
            var customer = await _customerService.GetCustomerByEmailAsync(email)
                ?? await _customerService.GetCustomerByGuidAsync(guid);

            if (customer == null)
                return RedirectToRoute("Homepage");

            var model = new AccountActivationModel { ReturnUrl = Url.RouteUrl("Homepage") };
            var cToken = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.AccountActivationTokenAttribute);
            if (string.IsNullOrEmpty(cToken))
            {
                model.Result = await _localizationService.GetResourceAsync("Account.AccountActivation.AlreadyActivated");
                return View(model);
            }

            if (!cToken.Equals(token, StringComparison.InvariantCultureIgnoreCase))
                return RedirectToRoute("Homepage");

            //activate user account
            customer.Active = true;
            await _customerService.UpdateCustomerAsync(customer);
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.AccountActivationTokenAttribute, "");

            //send welcome message
            await _workflowMessageService.SendCustomerWelcomeMessageAsync(customer, (await _workContext.GetWorkingLanguageAsync()).Id);
            await _workflowSMSService.SendCustomerWelcomeMessageAsync(customer);
            //raise event       
            await _eventPublisher.PublishAsync(new CustomerActivatedEvent(customer));

            //authenticate customer after activation
            await _customerRegistrationService.SignInCustomerAsync(customer, null, true);

            //activating newsletter if need
            var newsletter = await _newsLetterSubscriptionService.GetNewsLetterSubscriptionByEmailAndStoreIdAsync(customer.Email, (await _storeContext.GetCurrentStoreAsync()).Id);
            if (newsletter != null && !newsletter.Active)
            {
                newsletter.Active = true;
                await _newsLetterSubscriptionService.UpdateNewsLetterSubscriptionAsync(newsletter);
            }

            model.Result = await _localizationService.GetResourceAsync("Account.AccountActivation.Activated");
            return View(model);
        }

        #endregion

        #region My account / Info

        public virtual async Task<IActionResult> Info()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var model = new CustomerInfoModel();
            model = await _customerModelFactory.PrepareCustomerInfoModelAsync(model, await _workContext.GetCurrentCustomerAsync(), false);

            return View(model);
        }

        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> CustomerGifts()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var customer = await _workContext.GetCurrentCustomerAsync();
            //prepare model
            var model = await _giftCardModelFactory.PrepareGiftCardByCustomerListModelAsync(customer);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CustomerGifts(string giftCardCouponCode)
        {
            //model.GiftCardCouponCode = "20b40825-4f67";
            giftCardCouponCode = giftCardCouponCode.Trim();
            var customer = await _workContext.GetCurrentCustomerAsync();
            var isGiftExist = await _giftCardService.Find(x => x.GiftCardCouponCode == giftCardCouponCode);
            if (isGiftExist != null)
            {
                if (isGiftExist.CustomerId == null)
                {
                    var giftCard = new GiftCard()
                    {
                        CreatedOnUtc = DateTime.UtcNow,
                        CustomerId = customer.Id,
                        GiftCardCouponCode = giftCardCouponCode,
                        Id = isGiftExist.Id,
                        IsGiftCardActivated = true
                    };
                    await _giftCardService.UpdateGiftCardAsync(giftCard);
                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Account.CouponCode.Success.IsSetToCustomer"));
                }
                else
                {
                    _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Account.CouponCode.IsUsedToCustomer"));
                }
            }
            else
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Account.CouponCode.NotFound"));
            }
            return RedirectToAction();
        }

        [HttpPost]
        public virtual async Task<IActionResult> Info(CustomerInfoModel model, IFormCollection form)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var oldCustomerModel = new CustomerInfoModel();

            var customer = await _workContext.GetCurrentCustomerAsync();

            //get customer info model before changes for gdpr log
            if (_gdprSettings.GdprEnabled & _gdprSettings.LogUserProfileChanges)
                oldCustomerModel = await _customerModelFactory.PrepareCustomerInfoModelAsync(oldCustomerModel, customer, false);

            //custom customer attributes
            var customerAttributesXml = await ParseCustomCustomerAttributesAsync(form);
            var customerAttributeWarnings = await _customerAttributeParser.GetAttributeWarningsAsync(customerAttributesXml);
            foreach (var error in customerAttributeWarnings)
            {
                ModelState.AddModelError("", error);
            }

            //GDPR
            if (_gdprSettings.GdprEnabled)
            {
                var consents = (await _gdprService
                    .GetAllConsentsAsync()).Where(consent => consent.DisplayOnCustomerInfoPage && consent.IsRequired).ToList();

                ValidateRequiredConsents(consents, form);
            }

            try
            {
                if (ModelState.IsValid)
                {
                    //username 
                    if (_customerSettings.UsernamesEnabled && _customerSettings.AllowUsersToChangeUsernames)
                    {
                        var userName = model.Username.Trim();
                        if (!customer.Username.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
                        {
                            //change username
                            await _customerRegistrationService.SetUsernameAsync(customer, userName);

                            //re-authenticate
                            //do not authenticate users in impersonation mode
                            if (_workContext.OriginalCustomerIfImpersonated == null)
                                await _authenticationService.SignInAsync(customer, true);
                        }
                    }
                    //email
                    var email = model.Email.Trim();
                    if (!customer.Email.Equals(email, StringComparison.InvariantCultureIgnoreCase))
                    {
                        //change email
                        var requireValidation = _customerSettings.UserRegistrationType == UserRegistrationType.EmailValidation;
                        await _customerRegistrationService.SetEmailAsync(customer, email, requireValidation);

                        //do not authenticate users in impersonation mode
                        if (_workContext.OriginalCustomerIfImpersonated == null)
                        {
                            //re-authenticate (if usernames are disabled)
                            if (!_customerSettings.UsernamesEnabled && !requireValidation)
                                await _authenticationService.SignInAsync(customer, true);
                        }
                    }

                    //properties
                    if (_dateTimeSettings.AllowCustomersToSetTimeZone)
                    {
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.TimeZoneIdAttribute,
                            model.TimeZoneId);
                    }
                    //VAT number
                    if (_taxSettings.EuVatEnabled)
                    {
                        var prevVatNumber = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.VatNumberAttribute);

                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.VatNumberAttribute,
                            model.VatNumber);
                        if (prevVatNumber != model.VatNumber)
                        {
                            var (vatNumberStatus, _, vatAddress) = await _taxService.GetVatNumberStatusAsync(model.VatNumber);
                            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.VatNumberStatusIdAttribute, (int)vatNumberStatus);
                            //send VAT number admin notification
                            if (!string.IsNullOrEmpty(model.VatNumber) && _taxSettings.EuVatEmailAdminWhenNewVatSubmitted)
                                await _workflowMessageService.SendNewVatSubmittedStoreOwnerNotificationAsync(customer,
                                    model.VatNumber, vatAddress, _localizationSettings.DefaultAdminLanguageId);
                        }
                    }

                    //form fields
                    if (_customerSettings.GenderEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.GenderAttribute, model.Gender);
                    if (_customerSettings.FirstNameEnabled)
                    {
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FirstNameAttribute, model.FirstName);
                        customer.Firstname = model.FirstName;
                    }

                    if (_customerSettings.LastNameEnabled)
                    {
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.LastNameAttribute, model.LastName);
                        customer.Lastname = model.LastName;
                    }
                    if (_customerSettings.DateOfBirthEnabled)
                    {
                        var dateOfBirth = model.ParseDateOfBirth();
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.DateOfBirthAttribute, dateOfBirth);
                    }
                    if (_customerSettings.CompanyEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CompanyAttribute, model.Company);
                    if (_customerSettings.StreetAddressEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddressAttribute, model.StreetAddress);
                    if (_customerSettings.StreetAddress2Enabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddress2Attribute, model.StreetAddress2);
                    if (_customerSettings.ZipPostalCodeEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute, model.ZipPostalCode);
                    if (_customerSettings.CityEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityAttribute, model.City);
                    if (_customerSettings.CountyEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CountyAttribute, model.County);
                    if (_customerSettings.StateProvinceEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StateProvinceIdAttribute, model.StateProvinceId);
                    if (_customerSettings.StateProvinceEnabled && _customerSettings.CityEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityIdAttribute, model.CityId);
                    if (_customerSettings.PhoneEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PhoneAttribute, model.Phone);
                    if (_customerSettings.FaxEnabled)
                        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FaxAttribute, model.Fax);

                    //newsletter
                    if (_customerSettings.NewsletterEnabled)
                    {
                        //save newsletter value
                        var newsletter = await _newsLetterSubscriptionService.GetNewsLetterSubscriptionByEmailAndStoreIdAsync(customer.Email, (await _storeContext.GetCurrentStoreAsync()).Id);
                        if (newsletter != null)
                        {
                            if (model.Newsletter)
                            {
                                newsletter.Active = true;
                                await _newsLetterSubscriptionService.UpdateNewsLetterSubscriptionAsync(newsletter);
                            }
                            else
                            {
                                await _newsLetterSubscriptionService.DeleteNewsLetterSubscriptionAsync(newsletter);
                            }
                        }
                        else
                        {
                            if (model.Newsletter)
                            {
                                await _newsLetterSubscriptionService.InsertNewsLetterSubscriptionAsync(new NewsLetterSubscription
                                {
                                    NewsLetterSubscriptionGuid = Guid.NewGuid(),
                                    Email = customer.Email,
                                    Active = true,
                                    StoreId = (await _storeContext.GetCurrentStoreAsync()).Id,
                                    CreatedOnUtc = DateTime.UtcNow
                                });
                            }
                        }
                    }

                    //save customer attributes
                    await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                        SiteGeekCustomerDefaults.CustomCustomerAttributes, customerAttributesXml);

                    //GDPR
                    if (_gdprSettings.GdprEnabled)
                        await LogGdprAsync(customer, oldCustomerModel, model, form);

                    return RedirectToRoute("CustomerInfo");
                }
            }
            catch (Exception exc)
            {
                ModelState.AddModelError("", exc.Message);
            }

            //If we got this far, something failed, redisplay form
            model = await _customerModelFactory.PrepareCustomerInfoModelAsync(model, customer, true, customerAttributesXml);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> RemoveExternalAssociation(int id)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            //ensure it's our record
            var ear = await _externalAuthenticationService.GetExternalAuthenticationRecordByIdAsync(id);

            if (ear == null)
            {
                return Json(new
                {
                    redirect = Url.Action("Info"),
                });
            }

            await _externalAuthenticationService.DeleteExternalAuthenticationRecordAsync(ear);

            return Json(new
            {
                redirect = Url.Action("Info"),
            });
        }

        //available even when navigation is not allowed
        [CheckAccessPublicStore(true)]
        public virtual async Task<IActionResult> EmailRevalidation(string token, string email, Guid guid)
        {
            //For backward compatibility with previous versions where email was used as a parameter in the URL
            var customer = await _customerService.GetCustomerByEmailAsync(email)
                ?? await _customerService.GetCustomerByGuidAsync(guid);

            if (customer == null)
                return RedirectToRoute("Homepage");

            var model = new EmailRevalidationModel { ReturnUrl = Url.RouteUrl("Homepage") };
            var cToken = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.EmailRevalidationTokenAttribute);
            if (string.IsNullOrEmpty(cToken))
            {
                model.Result = await _localizationService.GetResourceAsync("Account.EmailRevalidation.AlreadyChanged");
                return View(model);
            }

            if (!cToken.Equals(token, StringComparison.InvariantCultureIgnoreCase))
                return RedirectToRoute("Homepage");

            if (string.IsNullOrEmpty(customer.EmailToRevalidate))
                return RedirectToRoute("Homepage");

            if (_customerSettings.UserRegistrationType != UserRegistrationType.EmailValidation)
                return RedirectToRoute("Homepage");

            //change email
            try
            {
                await _customerRegistrationService.SetEmailAsync(customer, customer.EmailToRevalidate, false);
            }
            catch (Exception exc)
            {
                model.Result = await _localizationService.GetResourceAsync(exc.Message);
                return View(model);
            }

            customer.EmailToRevalidate = null;
            await _customerService.UpdateCustomerAsync(customer);
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.EmailRevalidationTokenAttribute, "");

            //authenticate customer after changing email
            await _customerRegistrationService.SignInCustomerAsync(customer, null, true);

            model.Result = await _localizationService.GetResourceAsync("Account.EmailRevalidation.Changed");
            return View(model);
        }

        #endregion

        #region My account / Addresses

        public virtual async Task<IActionResult> Addresses()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var model = await _customerModelFactory.PrepareCustomerAddressListModelAsync();

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SetCustomerCityId(int cityId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            try
            {
                await _genericAttributeService.SaveAttributeAsync
                    (customer, SiteGeekCustomerDefaults.CustomerPickupPointShippingCity, cityId, 1);

                return Ok(true);
            }
            catch (Exception)
            {
                return Ok(false);
            }

        }

        [HttpPost]
        public virtual async Task<IActionResult> AddressDelete(int addressId)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var customer = await _workContext.GetCurrentCustomerAsync();

            //find address (ensure that it belongs to the current customer)
            var address = await _customerService.GetCustomerAddressAsync(customer.Id, addressId);
            if (address != null)
            {
                await _customerService.RemoveCustomerAddressAsync(customer, address);
                await _customerService.UpdateCustomerAsync(customer);
                //now delete the address record
                await _addressService.DeleteAddressAsync(address);
            }

            //redirect to the address list page
            return Json(new
            {
                redirect = Url.RouteUrl("CustomerAddresses"),
            });
        }

        public virtual async Task<IActionResult> AddressAdd()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Challenge();

            var model = new CustomerAddressEditModel();
            await _addressModelFactory.PrepareAddressModelAsync(model.Address,
                address: null,
                excludeProperties: false,
                addressSettings: _addressSettings,
                loadCountries: async () => await _stateProvinceService.GetAllStateProvinceAsync((await _workContext.GetWorkingLanguageAsync()).Id));

            if (!string.IsNullOrEmpty(customer.NationalCode))
                model.Address.NationalCode = customer.NationalCode;
            if (!string.IsNullOrEmpty(customer.Firstname))
                model.Address.FirstName = customer.Firstname;
            if (!string.IsNullOrEmpty(customer.Lastname))
                model.Address.LastName = customer.Lastname;
            if (!string.IsNullOrEmpty(customer.Email))
                if (!customer.Email.Contains("faresbazar"))
                    model.Address.Email = customer.Email;
            model.Address.PhoneNumber = customer.Username;
            model.Address.ZoneId = 0;
            return View(model);
        }

        public virtual async Task<IActionResult> GetStatesByStateProvinceId(string stateProvinceId, bool? addSelectStateItem, bool? addAsterisk)
        {
            //permission validation is not required here

            // This action method gets called via an ajax request
            if (string.IsNullOrEmpty(stateProvinceId))
                throw new ArgumentNullException(nameof(stateProvinceId));

            var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(Convert.ToInt32(stateProvinceId));
            var states = stateProvince != null ? (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id, showHidden: true)).ToList() : new List<City>();
            var result = (from s in states
                          select new { id = s.Id, name = s.Name }).ToList();
            if (addAsterisk.HasValue && addAsterisk.Value)
            {
                //asterisk
                result.Insert(0, new { id = 0, name = "*" });
            }
            else
            {
                if (stateProvince == null)
                {
                    //stateProvince is not selected ("choose stateProvince" item)
                    if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                    }
                    else
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                }
                else
                {
                    //some stateProvince is selected
                    if (!result.Any())
                    {
                        //stateProvince does not have states
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                    else
                    {
                        //stateProvince has some states
                        if (addSelectStateItem.HasValue && addSelectStateItem.Value)
                        {
                            result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                        }
                    }
                }
            }

            return Json(result);
        }



        public virtual async Task<IActionResult> GetZonesByCityId(string cityId, bool? addSelectCityItem, bool? addAsterisk)
        {
            //permission validation is not required here

            // This action method gets called via an ajax request
            if (string.IsNullOrEmpty(cityId))
                throw new ArgumentNullException(nameof(cityId));

            var city = await _cityService.GetCityByIdAsync(Convert.ToInt32(cityId));
            var citys = city != null ? (await _zoneService.GetZonesByCityIdAsync(city.Id)).ToList() : new List<Zone>();
            var result = (from s in citys
                          select new { id = s.Id, name = s.Name }).ToList();
            if (addAsterisk.HasValue && addAsterisk.Value)
            {
                //asterisk
                result.Insert(0, new { id = 0, name = "*" });
            }
            else
            {
                if (city == null)
                {
                    //stateProvince is not selected ("choose stateProvince" item)
                    if (addSelectCityItem.HasValue && addSelectCityItem.Value)
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectCity") });
                    }
                    else
                    {
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                }
                else
                {
                    //some stateProvince is selected
                    if (!result.Any())
                    {
                        //stateProvince does not have states
                        result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.Other") });
                    }
                    else
                    {
                        //stateProvince has some states
                        if (addSelectCityItem.HasValue && addSelectCityItem.Value)
                        {
                            result.Insert(0, new { id = 0, name = await _localizationService.GetResourceAsync("Admin.Address.SelectState") });
                        }
                    }
                }
            }

            return Json(result);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddressAdd(CustomerAddressEditModel model, IFormCollection form)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();
            bool returnVal = false;
            string returnValueAdrress = "";
            //custom address attributes
            var customAttributes = await _addressAttributeParser.ParseCustomAddressAttributesAsync(form);
            var customAttributeWarnings = await _addressAttributeParser.GetAttributeWarningsAsync(customAttributes);
            foreach (var error in customAttributeWarnings)
            {
                ModelState.AddModelError("", error);
            }
            model.Address.PhoneNumber = CommonHelper.ToEnglishNumber(model.Address.PhoneNumber);
            model.Address.NationalCode = CommonHelper.ToEnglishNumber(model.Address.NationalCode);
            if (!CommonHelper.IsValidNationalCode(model.Address.NationalCode))
                ModelState.AddModelError("Nationalcode", "Nationalcode");
            if (ModelState.IsValid)
            {
                var address = model.Address.ToEntity();
                address.CustomAttributes = customAttributes;
                address.CreatedOnUtc = DateTime.UtcNow;
                //some validation
                if (address.CityId == 0)
                    address.CityId = null;
                address.NationalCode = model.Address.NationalCode;
                var customer = await _workContext.GetCurrentCustomerAsync();
                await _addressService.InsertAddressAsync(address);
                await _customerService.InsertCustomerAddressAsync(customer, address);
                if (customer.BillingAddressId is null)
                {
                    customer.BillingAddressId = address.Id;
                    await _customerService.UpdateCustomerAsync(customer);
                }


                returnVal = form.Keys.Contains("Address.ReturnUrl");
                if (returnVal)
                {
                    returnValueAdrress = form["Address.ReturnUrl"];
                    if (string.IsNullOrEmpty(returnValueAdrress))
                        returnVal = false;
                }
                //if (isLegal)
                //{
                //    var legalAddress = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.LegalAddressId);
                //    if (!string.IsNullOrEmpty(legalAddress))
                //    {
                //        var legalAddressDTO = await _addressService.GetAddressByIdAsync(Convert.ToInt32(legalAddress));
                //        try
                //        {
                //            await _addressService.DeleteAddressAsync(legalAddressDTO);
                //        }
                //        catch (Exception ex)
                //        {
                //            await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Warning, "address not found to delete", ex.StackTrace);
                //        };
                //    }
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.LegalAddressId, address.Id);

                //    if (!returnVal)
                //        return RedirectToRoute("CustomerInfo");
                //    else
                //        return Redirect(returnValueAdrress);
                //}
                //else
                //{
                //    var personalAddress = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PersonalAddressId);
                //    if (!string.IsNullOrEmpty(personalAddress))
                //    {
                //        var personalAddressDTO = await _addressService.GetAddressByIdAsync(Convert.ToInt32(personalAddress));
                //        try
                //        {
                //            await _addressService.DeleteAddressAsync(personalAddressDTO);
                //        }
                //        catch { }
                //    }
                //    else
                //    {
                //        customer.BillingAddressId = address.Id;
                //        await _customerService.UpdateCustomerAsync(customer);
                //    }
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PersonalAddressId, address.Id);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FirstNameAttribute, address.FirstName);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.LastNameAttribute, address.LastName);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.NationalCode, form["address_attribute_8"]);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.Sheba, form["address_attribute_9"]);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddressAttribute, address.Address1);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute, address.ZipPostalCode);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityAttribute, address.City);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityIdAttribute, address.CityId);
                //    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PhoneAttribute, address.PhoneNumber);
                if (returnVal)
                    return Redirect(returnValueAdrress);
                //}
            }

            //If we got this far, something failed, redisplay form
            //await _addressModelFactory.PrepareAddressModelAsync(model.Address,
            //    address: null,
            //    excludeProperties: true,
            //    addressSettings: _addressSettings,
            //    loadCountries: async () => await _stateProvinceService.GetAllStateProvinceAsync((await _workContext.GetWorkingLanguageAsync()).Id),
            //    overrideAttributesXml: customAttributes);

            return RedirectToRoute("CustomerAddresses");
        }

        public virtual async Task<IActionResult> AddressEdit(int addressId)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var customer = await _workContext.GetCurrentCustomerAsync();
            //find address (ensure that it belongs to the current customer)
            var address = await _customerService.GetCustomerAddressAsync(customer.Id, addressId);
            if (address == null)
                //address is not found
                return RedirectToRoute("CustomerAddresses");

            var model = new CustomerAddressEditModel();
            await _addressModelFactory.PrepareAddressModelAsync(model.Address,
                address: address,
                excludeProperties: false,
                addressSettings: _addressSettings,
                loadCountries: async () => await _stateProvinceService.GetAllStateProvinceAsync((await _workContext.GetWorkingLanguageAsync()).Id));

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddressEdit(CustomerAddressEditModel model, int addressId, IFormCollection form)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();
            bool returnVal = false;
            string returnValueAdrress = "";
            var customer = await _workContext.GetCurrentCustomerAsync();
            returnVal = form.Keys.Contains("Address.ReturnUrl");
            if (returnVal)
            {
                returnValueAdrress = form["Address.ReturnUrl"];
                if (string.IsNullOrEmpty(returnValueAdrress))
                    returnVal = false;
            }
            //find address (ensure that it belongs to the current customer)
            var address = await _customerService.GetCustomerAddressAsync(customer.Id, addressId);
            if (address == null)
                //address is not found
                return RedirectToRoute("CustomerAddresses");
            model.Address.City = _cityService.GetCityByIdAsync(model.Address.CityId.Value).Result?.Name;
            model.Address.CityName = model.Address.City;

            if (model.Address.ZoneId.HasValue)
            {
                model.Address.Zone = _zoneService.GetZoneByIdAsync(model.Address.ZoneId.Value).Result?.Name;
                model.Address.ZoneName = model.Address.Zone;
            }
            else
            {
                model.Address.Zone = "";
                model.Address.ZoneName = "";
            }

            //custom address attributes
            var customAttributes = await _addressAttributeParser.ParseCustomAddressAttributesAsync(form);
            var customAttributeWarnings = await _addressAttributeParser.GetAttributeWarningsAsync(customAttributes);
            foreach (var error in customAttributeWarnings)
            {
                ModelState.AddModelError("", error);
            }

            if (ModelState.IsValid)
            {
                //address = model.Address.ToEntity(address);
                address = model.Address.ToEntity(address);
                address.CustomAttributes = customAttributes;
                await _addressService.UpdateAddressAsync(address);
                //if (!string.IsNullOrEmpty(mainAddressId))
                //{
                //    var personalAddress = await _addressService.GetAddressByIdAsync(Convert.ToInt32(mainAddressId));
                //    if (personalAddress.Id > 0 || personalAddress != null)
                //    {
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.FirstNameAttribute, address.FirstName);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.LastNameAttribute, address.LastName);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StreetAddressAttribute, address.Address1);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute, address.ZipPostalCode);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityAttribute, address.City);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZoneAttribute, address.Zone);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.StateProvinceIdAttribute, address.StateProvinceId);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.CityIdAttribute, address.CityId);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.ZoneIdAttribute, address.ZoneId);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.PhoneAttribute, address.PhoneNumber);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.Sheba, form["address_attribute_9"]);
                //        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.NationalCode, form["address_attribute_8"]);

                //    }
                //}
                if (returnVal)
                    return Redirect(returnValueAdrress);
                return RedirectToRoute("CustomerAddresses");
            }

            //If we got this far, something failed, redisplay form
            await _addressModelFactory.PrepareAddressModelAsync(model.Address,
                address: address,
                excludeProperties: true,
                addressSettings: _addressSettings,
                loadCountries: async () => await _stateProvinceService.GetAllStateProvinceAsync((await _workContext.GetWorkingLanguageAsync()).Id),
                overrideAttributesXml: customAttributes);

            return View(model);
        }

        #endregion

        #region My account / Downloadable products

        public virtual async Task<IActionResult> DownloadableProducts()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (_customerSettings.HideDownloadableProductsTab)
                return RedirectToRoute("CustomerInfo");

            var model = await _customerModelFactory.PrepareCustomerDownloadableProductsModelAsync();

            return View(model);
        }

        //ignore SEO friendly URLs checks
        [CheckLanguageSeoCode(true)]
        public virtual async Task<IActionResult> UserAgreement(Guid orderItemId)
        {
            var orderItem = await _orderService.GetOrderItemByGuidAsync(orderItemId);
            if (orderItem == null)
                return RedirectToRoute("Homepage");

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

            if (product == null || !product.HasUserAgreement)
                return RedirectToRoute("Homepage");

            var model = await _customerModelFactory.PrepareUserAgreementModelAsync(orderItem, product);

            return View(model);
        }

        #endregion

        #region My account / Change password

        public virtual async Task<IActionResult> ChangePassword()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var model = await _customerModelFactory.PrepareChangePasswordModelAsync();

            //display the cause of the change password 
            if (await _customerService.IsPasswordExpiredAsync(await _workContext.GetCurrentCustomerAsync()))
            {
                ModelState.AddModelError(string.Empty, await _localizationService.GetResourceAsync("Account.ChangePassword.PasswordIsExpired"));
                return RedirectToRoute("RegisterResult", new { resultId = 5 });
            }

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var customer = await _workContext.GetCurrentCustomerAsync();

            if (ModelState.IsValid)
            {
                var changePasswordRequest = new ChangePasswordRequest(customer.Username,
                    true, _customerSettings.DefaultPasswordFormat, model.NewPassword, model.OldPassword);
                var changePasswordResult = await _customerRegistrationService.ChangePasswordAsync(changePasswordRequest);
                if (changePasswordResult.Success)
                {
                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Account.ChangePassword.Success"));
                    return View(model);
                }

                //errors
                foreach (var error in changePasswordResult.Errors)
                    ModelState.AddModelError("", error);
            }

            //If we got this far, something failed, redisplay form
            return View(model);
        }

        #endregion

        #region My account / Avatar

        public virtual async Task<IActionResult> Avatar()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_customerSettings.AllowCustomersToUploadAvatars)
                return RedirectToRoute("CustomerInfo");

            var model = new CustomerAvatarModel();
            model = await _customerModelFactory.PrepareCustomerAvatarModelAsync(model);

            return View(model);
        }

        [HttpPost, ActionName("Avatar")]
        [FormValueRequired("upload-avatar")]
        public virtual async Task<IActionResult> UploadAvatar(CustomerAvatarModel model, IFormFile uploadedFile)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_customerSettings.AllowCustomersToUploadAvatars)
                return RedirectToRoute("CustomerInfo");

            var customer = await _workContext.GetCurrentCustomerAsync();

            if (ModelState.IsValid)
            {
                try
                {
                    var customerAvatar = await _pictureService.GetPictureByIdAsync(await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.AvatarPictureIdAttribute));
                    if (uploadedFile != null && !string.IsNullOrEmpty(uploadedFile.FileName))
                    {
                        var avatarMaxSize = _customerSettings.AvatarMaximumSizeBytes;
                        if (uploadedFile.Length > avatarMaxSize)
                            throw new SiteGeekException(string.Format(await _localizationService.GetResourceAsync("Account.Avatar.MaximumUploadedFileSize"), avatarMaxSize));

                        var customerPictureBinary = await _downloadService.GetDownloadBitsAsync(uploadedFile);
                        if (customerAvatar != null)
                            customerAvatar = await _pictureService.UpdatePictureAsync(customerAvatar.Id, customerPictureBinary, uploadedFile.ContentType, null);
                        else
                            customerAvatar = await _pictureService.InsertPictureAsync(customerPictureBinary, uploadedFile.ContentType, null);
                    }

                    var customerAvatarId = 0;
                    if (customerAvatar != null)
                        customerAvatarId = customerAvatar.Id;

                    await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.AvatarPictureIdAttribute, customerAvatarId);

                    model.AvatarUrl = await _pictureService.GetPictureUrlAsync(
                        await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.AvatarPictureIdAttribute),
                        _mediaSettings.AvatarPictureSize,
                        false);

                    return View(model);
                }
                catch (Exception exc)
                {
                    ModelState.AddModelError("", exc.Message);
                }
            }

            //If we got this far, something failed, redisplay form
            model = await _customerModelFactory.PrepareCustomerAvatarModelAsync(model);
            return View(model);
        }

        [HttpPost, ActionName("Avatar")]
        [FormValueRequired("remove-avatar")]
        public virtual async Task<IActionResult> RemoveAvatar(CustomerAvatarModel model)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_customerSettings.AllowCustomersToUploadAvatars)
                return RedirectToRoute("CustomerInfo");

            var customer = await _workContext.GetCurrentCustomerAsync();

            var customerAvatar = await _pictureService.GetPictureByIdAsync(await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.AvatarPictureIdAttribute));
            if (customerAvatar != null)
                await _pictureService.DeletePictureAsync(customerAvatar);
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.AvatarPictureIdAttribute, 0);

            return RedirectToRoute("CustomerAvatar");
        }

        #endregion

        #region GDPR tools

        public virtual async Task<IActionResult> GdprTools()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_gdprSettings.GdprEnabled)
                return RedirectToRoute("CustomerInfo");

            var model = await _customerModelFactory.PrepareGdprToolsModelAsync();

            return View(model);
        }

        [HttpPost, ActionName("GdprTools")]
        [FormValueRequired("export-data")]
        public virtual async Task<IActionResult> GdprToolsExport()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_gdprSettings.GdprEnabled)
                return RedirectToRoute("CustomerInfo");

            //log
            await _gdprService.InsertLogAsync(await _workContext.GetCurrentCustomerAsync(), 0, GdprRequestType.ExportData, await _localizationService.GetResourceAsync("Gdpr.Exported"));

            //export
            var bytes = await _exportManager.ExportCustomerGdprInfoToXlsxAsync(await _workContext.GetCurrentCustomerAsync(), (await _storeContext.GetCurrentStoreAsync()).Id);

            return File(bytes, MimeTypes.TextXlsx, "customerdata.xlsx");
        }

        [HttpPost, ActionName("GdprTools")]
        [FormValueRequired("delete-account")]
        public virtual async Task<IActionResult> GdprToolsDelete()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_gdprSettings.GdprEnabled)
                return RedirectToRoute("CustomerInfo");

            //log
            await _gdprService.InsertLogAsync(await _workContext.GetCurrentCustomerAsync(), 0, GdprRequestType.DeleteCustomer, await _localizationService.GetResourceAsync("Gdpr.DeleteRequested"));

            var model = await _customerModelFactory.PrepareGdprToolsModelAsync();
            model.Result = await _localizationService.GetResourceAsync("Gdpr.DeleteRequested.Success");

            return View(model);
        }

        #endregion

        #region Check gift card balance

        //check gift card balance page
        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> CheckGiftCardBalance()
        {
            if (!(_captchaSettings.Enabled && _customerSettings.AllowCustomersToCheckGiftCardBalance))
            {
                return RedirectToRoute("CustomerInfo");
            }

            var model = await _customerModelFactory.PrepareCheckGiftCardBalanceModelAsync();

            return View(model);
        }

        [HttpPost, ActionName("CheckGiftCardBalance")]
        [FormValueRequired("checkbalancegiftcard")]
        [ValidateCaptcha]
        public virtual async Task<IActionResult> CheckBalance(CheckGiftCardBalanceModel model, bool captchaValid)
        {
            //validate CAPTCHA
            if (_captchaSettings.Enabled && !captchaValid)
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Common.WrongCaptchaMessage"));
            }

            if (ModelState.IsValid)
            {
                var giftCard = (await _giftCardService.GetAllGiftCardsAsync(giftCardCouponCode: model.GiftCardCode)).FirstOrDefault();
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (giftCard != null && await _giftCardService.IsGiftCardValidAsync(giftCard, customer))
                {
                    var remainingAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(await _giftCardService.GetGiftCardRemainingAmountAsync(giftCard), await _workContext.GetWorkingCurrencyAsync());
                    model.Result = await _priceFormatter.FormatPriceAsync(remainingAmount, true, false);
                }
                else
                {
                    model.Message = await _localizationService.GetResourceAsync("CheckGiftCardBalance.GiftCardCouponCode.Invalid");
                }
            }

            return View(model);
        }

        #endregion

        #region Multi-factor Authentication

        //available even when a store is closed
        [CheckAccessClosedStore(true)]
        public virtual async Task<IActionResult> MultiFactorAuthentication()
        {
            if (!_multiFactorAuthenticationService.HasAnyActive())
            {
                return RedirectToRoute("CustomerInfo");
            }

            var model = new MultiFactorAuthenticationModel();
            model = await _customerModelFactory.PrepareMultiFactorAuthenticationModelAsync(model);
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> MultiFactorAuthentication(MultiFactorAuthenticationModel model, IFormCollection form)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var customer = await _workContext.GetCurrentCustomerAsync();

            try
            {
                if (ModelState.IsValid)
                {
                    //save MultiFactorIsEnabledAttribute
                    if (!model.IsEnabled)
                    {
                        if (!_multiFactorAuthenticationSettings.ForceMultifactorAuthentication)
                        {
                            await _genericAttributeService
                                .SaveAttributeAsync(customer, SiteGeekCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute, string.Empty);

                            //raise change multi-factor authentication provider event       
                            await _eventPublisher.PublishAsync(new CustomerChangeMultiFactorAuthenticationProviderEvent(customer));
                        }
                        else
                        {
                            model = await _customerModelFactory.PrepareMultiFactorAuthenticationModelAsync(model);
                            model.Message = await _localizationService.GetResourceAsync("Account.MultiFactorAuthentication.Warning.ForceActivation");
                            return View(model);
                        }
                    }
                    else
                    {
                        //save selected multi-factor authentication provider
                        var selectedProvider = await ParseSelectedProviderAsync(form);
                        var lastSavedProvider = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute);
                        if (string.IsNullOrEmpty(selectedProvider) && !string.IsNullOrEmpty(lastSavedProvider))
                        {
                            selectedProvider = lastSavedProvider;
                        }

                        if (selectedProvider != lastSavedProvider)
                        {
                            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute, selectedProvider);

                            //raise change multi-factor authentication provider event       
                            await _eventPublisher.PublishAsync(new CustomerChangeMultiFactorAuthenticationProviderEvent(customer));
                        }
                    }

                    return RedirectToRoute("MultiFactorAuthenticationSettings");
                }
            }
            catch (Exception exc)
            {
                ModelState.AddModelError("", exc.Message);
            }

            //If we got this far, something failed, redisplay form
            model = await _customerModelFactory.PrepareMultiFactorAuthenticationModelAsync(model);
            return View(model);
        }

        public virtual async Task<IActionResult> ConfigureMultiFactorAuthenticationProvider(string providerSysName)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var model = new MultiFactorAuthenticationProviderModel();
            model = await _customerModelFactory.PrepareMultiFactorAuthenticationProviderModelAsync(model, providerSysName);

            return View(model);
        }

        #endregion

        #endregion
    }
}