using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Customers.Requests;
using Application.Events.Customers;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.OneTimePassword;
using Application.OneTimePassword.Resultss;
using Application.Orders.Interfaces;
using Domain;
using Domain.Entities.Customers;
using Domain.Entities.OneTimePassword;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Extensions.Events;
using SharedKernel.Helpers;
using SharedKernel.Settings.Authentication;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Localization;
using CustomerEntity = Domain.Entities.Customers.Customer;

namespace Application.Authentication;

/// <summary>
/// Represents OneTimePassword(OTP) authentication service implementation
/// </summary>
public partial class OneTimePasswordAuthenticationService : IOneTimePasswordAuthenticationService
{
    #region Fields

    private readonly IEnumerable<IOneTimePasswordAuthenticationMethod> _methods;

    private readonly CustomerSettings _customerSettings;
    private readonly ExternalAuthenticationSettings _externalAuthenticationSettings;
    private readonly ICustomerActivityService _customerActivityService;
    private readonly ICustomerRegistrationService _customerRegistrationService;
    private readonly ICustomerService _customerService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<ExternalAuthenticationRecord> _externalAuthenticationRecordRepository;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IStoreContext _storeContext;
    private readonly IWorkContext _workContext;
    private readonly IWorkflowMessageService _workflowMessageService;
    private readonly LocalizationSettings _localizationSettings;
    private readonly IRepository<OtpCode> _otpCodeRepository;
    private readonly IAuthenticationService _authenticationService;
    private readonly ISettingService _settingService;
    private readonly IActionContextAccessor _actionContextAccessor;
    private readonly IUrlHelperFactory _urlHelperFactory;

    #endregion

    #region Ctor

    public OneTimePasswordAuthenticationService(CustomerSettings customerSettings,
        ExternalAuthenticationSettings externalAuthenticationSettings,
        ICustomerActivityService customerActivityService,
        ICustomerRegistrationService customerRegistrationService,
        ICustomerService customerService,
        IEventPublisher eventPublisher,
        IGenericAttributeService genericAttributeService,
        ILocalizationService localizationService,
        IRepository<ExternalAuthenticationRecord> externalAuthenticationRecordRepository,
        IShoppingCartService shoppingCartService,
        IStoreContext storeContext,
        IWorkContext workContext,
        IWorkflowMessageService workflowMessageService,
        LocalizationSettings localizationSettings,
        IRepository<OtpCode> otpCodeRepository,
        IAuthenticationService authenticationService,
        ISettingService settingService,
        IActionContextAccessor actionContextAccessor,
        IUrlHelperFactory urlHelperFactory)
    {
        _customerSettings = customerSettings;
        _externalAuthenticationSettings = externalAuthenticationSettings;
        _customerActivityService = customerActivityService;
        _customerRegistrationService = customerRegistrationService;
        _customerService = customerService;
        _eventPublisher = eventPublisher;
        _genericAttributeService = genericAttributeService;
        _localizationService = localizationService;
        _externalAuthenticationRecordRepository = externalAuthenticationRecordRepository;
        _shoppingCartService = shoppingCartService;
        _storeContext = storeContext;
        _workContext = workContext;
        _workflowMessageService = workflowMessageService;
        _localizationSettings = localizationSettings;
        _otpCodeRepository = otpCodeRepository;
        _authenticationService = authenticationService;
        _settingService = settingService;
        _actionContextAccessor = actionContextAccessor;
        _urlHelperFactory = urlHelperFactory;
    }

    #endregion

    public virtual async Task SendAuthenticationCodeAsync(string phoneNumber)
    {
        // TODO: Should be customized for each of Auth Code Sender
        //var oneTimePasswordSettings = await _settingService.LoadSettingAsync<OneTimePasswordSettings>((await _storeContext.GetCurrentStoreAsync()).Id);

        //if (oneTimePasswordSettings.TestMode)
        //    return;

        //var code = CommonHelper.GenerateRandomDigitCode(oneTimePasswordSettings.CodeLength);

        //var api = new SomeThingAPI(oneTimePasswordSettings.APIKey);

        //await api.VerifyLookup(phoneNumber, code, oneTimePasswordSettings.TemplateName);

        //var customer = await _customerService.GetCustomerByUsernameAsync(phoneNumber);

        //var otpcode = new OtpCode
        //{
        //    PhoneNumber = phoneNumber,
        //    VerificationCode = code,
        //    CustomerId = customer?.Id
        //};

        //await _otpCodeRepository.InsertAsync(otpcode);

        ////event notification
        //await _eventPublisher.EntityInsertedAsync(otpcode);

    }
    /// <summary>
    /// Authenticate user by passed parameters
    /// </summary>
    /// <param name="phoneNumber">Phone number</param>
    /// <param name="verificationCode">Verification code</param>
    /// <returns>Result of an authentication</returns>
    public virtual async Task<OneTimePasswordAuthenticationResult> AuthenticateAsync(string phoneNumber, string verificationCode)
    {
        if (string.IsNullOrEmpty(phoneNumber))
            throw new ArgumentNullException(nameof(phoneNumber));

        if (string.IsNullOrEmpty(verificationCode))
            throw new ArgumentNullException(nameof(verificationCode));

        var customer = await _workContext.GetCurrentCustomerAsync();

        //get current logged-in user
        var currentLoggedInUser = await _customerService.IsRegisteredAsync(customer) ? customer : null;

        var oneTimePasswordSettings = await _settingService.LoadSettingAsync<OneTimePasswordSettings>((await _storeContext.GetCurrentStoreAsync()).Id);

        //authenticate user if already exists
        var associationRecord = _otpCodeRepository.Table.Where(c =>
            c.PhoneNumber == phoneNumber && c.VerificationCode == verificationCode
            && c.CreatedOnUtc.AddSeconds(oneTimePasswordSettings.CodeValidationTimeout) >= DateTime.UtcNow)
            .OrderByDescending(c => c.Id)
            .FirstOrDefault();

        if (oneTimePasswordSettings.TestMode && verificationCode != oneTimePasswordSettings.TestCode
            || !oneTimePasswordSettings.TestMode && associationRecord == null)
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = false,
                ErrorMessages = new[] { await _localizationService.GetResourceAsync("Authentication.OneTimePassword.Message.WrongCode") }
            };

        var associatedCustomer = await _customerService.GetCustomerByUsernameAsync(phoneNumber);

        if (associatedCustomer != null)
        {
            return await AuthenticateExistingUserAsync(associatedCustomer, currentLoggedInUser);
        }

        //authenticate new user
        return await AuthenticateNewUserAsync(phoneNumber);
    }

    /// <summary>
    /// Get a one time password authentication method instance by its system name.
    /// </summary>
    /// <param name="systemName">The system name of the password authentication method</param>
    /// <returns>
    /// The pasword authentication method instance if found; otherwise, null
    /// </returns>
    public IOneTimePasswordAuthenticationMethod GetBySystemName(string systemName)
    {
        return _methods.FirstOrDefault(m =>
            m.GetType().Name.Equals(systemName, StringComparison.InvariantCultureIgnoreCase));
    }


    #region Utilities

    /// <summary>
    /// Authenticate user with existing associated external account
    /// </summary>
    /// <param name="associatedUser">Associated with passed external authentication parameters user</param>
    /// <param name="currentLoggedInUser">Current logged-in user</param>
    /// <returns>Result of an authentication</returns>
    protected virtual async Task<OneTimePasswordAuthenticationResult> AuthenticateExistingUserAsync(CustomerEntity associatedUser, CustomerEntity currentLoggedInUser)
    {
        if (currentLoggedInUser != null && currentLoggedInUser.Id == associatedUser.Id)
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = true,
                Customer = currentLoggedInUser
            };

        return await LoginUserAsync(associatedUser);
    }

    /// <summary>
    /// Authenticate current user and associate new external account with user
    /// </summary>
    /// <param name="phoneNumber">Customer phone number</param>
    /// <returns>Result of an authentication</returns>
    protected virtual async Task<OneTimePasswordAuthenticationResult> AuthenticateNewUserAsync(string phoneNumber)
    {
        //try to register new user
        if (_customerSettings.UserRegistrationType != UserRegistrationType.Disabled)
            return await RegisterNewUserAsync(phoneNumber);

        //registration is disabled
        return new OneTimePasswordAuthenticationResult
        {
            Succeeded = false,
            ErrorMessages = new[] { "Registration is disabled" }
        };
    }

    /// <summary>
    /// Register new user
    /// </summary>
    /// <param name="phoneNumber">Customer phone number</param>
    /// <returns>Result of an authentication</returns>
    protected virtual async Task<OneTimePasswordAuthenticationResult> RegisterNewUserAsync(string phoneNumber)
    {
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();

        //check whether the specified email has been already registered
        var customer = await _customerService.GetCustomerByUsernameAsync(phoneNumber);
        if (customer != null && !customer.Deleted)
        {
            var alreadyExistsError = await _localizationService.GetResourceAsync("Account.AssociatedExternalAuth.UserNameAlreadyExists");

            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = false,
                ErrorMessages = new[] { alreadyExistsError }
            };
        }

        //registration is approved if validation isn't required
        var registrationIsApproved = _customerSettings.UserRegistrationType == UserRegistrationType.Standard;

        var oneTimePasswordSettings = await _settingService.LoadSettingAsync<OneTimePasswordSettings>((await _storeContext.GetCurrentStoreAsync()).Id);

        //create registration request
        var registrationRequest = new CustomerRegistrationRequest(currentCustomer,
            $"{phoneNumber}@{oneTimePasswordSettings.CustomerRegistrationEmailDomain}", phoneNumber,
            CommonHelper.GenerateRandomDigitCode(20),
            PasswordFormat.Hashed,
            (await _storeContext.GetCurrentStoreAsync()).Id,
            registrationIsApproved);

        //whether registration request has been completed successfully
        var registrationResult = await _customerRegistrationService.RegisterCustomerAsync(registrationRequest);
        if (!registrationResult.Success)
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = false,
                ErrorMessages = registrationResult.Errors.ToArray()
            };

        //allow to save other customer values by consuming this event
        //_eventPublisher.Publish(new CustomerAutoRegisteredByExternalMethodEvent(await _workContext.GetCurrentCustomerAsync(), parameters));

        //raise customer registered event
        await _eventPublisher.PublishAsync(new CustomerRegisteredEvent(currentCustomer));

        //store owner notifications
        if (_customerSettings.NotifyNewCustomerRegistration)
            await _workflowMessageService.SendCustomerRegisteredNotificationMessageAsync(currentCustomer, _localizationSettings.DefaultAdminLanguageId);

        var urlHelper = _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);

        //authenticate
        if (registrationIsApproved)
        {
            await _authenticationService.SignInAsync(currentCustomer, false);
            await _workflowMessageService.SendCustomerWelcomeMessageAsync(currentCustomer, (await _workContext.GetWorkingLanguageAsync()).Id);
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = true,
                RedirectUrl = urlHelper.RouteUrl("RegisterResult", new { resultId = (int)UserRegistrationType.Standard }),
                Customer = currentCustomer,
                IsNewCustomer = true
            };
        }


        //registration is succeeded but isn't activated
        if (_customerSettings.UserRegistrationType == UserRegistrationType.EmailValidation)
        {
            //email validation message
            await _genericAttributeService.SaveAttributeAsync(currentCustomer, SiteGeekCustomerDefaults.AccountActivationTokenAttribute, Guid.NewGuid().ToString());
            await _workflowMessageService.SendCustomerEmailValidationMessageAsync(currentCustomer, (await _workContext.GetWorkingLanguageAsync()).Id);
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = true,
                RedirectUrl = urlHelper.RouteUrl("RegisterResult", new { resultId = (int)UserRegistrationType.EmailValidation }),
                Customer = currentCustomer
            };
        }

        //registration is succeeded but isn't approved by admin
        if (_customerSettings.UserRegistrationType == UserRegistrationType.AdminApproval)
            return new OneTimePasswordAuthenticationResult
            {
                Succeeded = true,
                RedirectUrl = urlHelper.RouteUrl("RegisterResult", new { resultId = (int)UserRegistrationType.AdminApproval }),
                Customer = currentCustomer,
                IsNewCustomer = true
            };

        return new OneTimePasswordAuthenticationResult
        {
            Succeeded = false,
            ErrorMessages = new[] { "Error on registration" }
        };
    }

    /// <summary>
    /// Login passed user
    /// </summary>
    /// <param name="user">User to login</param>
    /// <param name="returnUrl">URL to which the user will return after authentication</param>
    /// <returns>Result of an authentication</returns>
    protected virtual async Task<OneTimePasswordAuthenticationResult> LoginUserAsync(CustomerEntity user)
    {
        //migrate shopping cart
        await _shoppingCartService.MigrateShoppingCartAsync(await _workContext.GetCurrentCustomerAsync(), user, true);

        //authenticate
        await _authenticationService.SignInAsync(user, false);

        //raise event       
        await _eventPublisher.PublishAsync(new CustomerLoggedinEvent(user));

        //activity log
        await _customerActivityService.InsertActivityAsync(user, "PublicStore.Login",
            await _localizationService.GetResourceAsync("ActivityLog.PublicStore.Login"), user);

        var urlHelper = _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);

        return new OneTimePasswordAuthenticationResult
        {
            Succeeded = true,
            RedirectUrl = urlHelper.RouteUrl("Homepage"),
            Customer = user
        };
    }

    #endregion

}
