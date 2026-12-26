using Application.Affiliates;
using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Application.Messages.Tokens;
using Application.Orders.Interfaces;
using Application.Stores;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Messages;
using Domain.Entities.Messages.Enums;
using Domain.Entities.Orders;
using Domain.Entities.Shipping;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Extensions.Data;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Common;
using SharedKernel.Settings.Messages;

namespace Application.Messages;

/// <summary>
/// Workflow message service
/// </summary>
public partial class WorkflowSMSService : IWorkflowSMSService
{
    #region Fields

    private readonly CommonSettings _commonSettings;
    private readonly SMSAccountSettings _smsAccountSettings;
    private readonly IAddressService _addressService;
    private readonly IAffiliateService _affiliateService;
    private readonly ICustomerService _customerService;
    private readonly ISMSAccountService _smsAccountService;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILanguageService _languageService;
    private readonly ILocalizationService _localizationService;
    private readonly ISMSTemplateService _smsTemplateService;
    private readonly IMessageTokenProvider _messageTokenProvider;
    private readonly IOrderService _orderService;
    private readonly IProductService _productService;
    private readonly IQueuedEmailService _queuedEmailService;
    private readonly IStoreContext _storeContext;
    private readonly IStoreService _storeService;
    private readonly ITokenizer _tokenizer;
    private readonly ISMSSender _smsSender;
    private readonly IQueuedSMSService _queuedSMSService;
    private readonly ICustomerClubService _customerClubService;
    private readonly ISmsProviderConfigService _smsProviderConfigService;
    private readonly ISmsGatewayDispatcher _smsGatewayDispatcher;

    #endregion

    #region Ctor

    public WorkflowSMSService(CommonSettings commonSettings,
        SMSAccountSettings smsAccountSettings,
        IAddressService addressService,
        IAffiliateService affiliateService,
        ICustomerService customerService,
        ISMSAccountService smsAccountService,
        IEventPublisher eventPublisher,
        ILanguageService languageService,
        ILocalizationService localizationService,
        ISMSTemplateService smsTemplateService,
        IMessageTokenProvider messageTokenProvider,
        IOrderService orderService,
        IProductService productService,
        IQueuedEmailService queuedEmailService,
        IStoreContext storeContext,
        IStoreService storeService,
        ITokenizer tokenizer, ISMSSender smsSender,
        IQueuedSMSService queuedSMSService,
        ICustomerClubService customerClubService,
        ISmsProviderConfigService smsProviderConfigService = null,
        ISmsGatewayDispatcher smsGatewayDispatcher = null)
    {
        _commonSettings = commonSettings;
        _smsAccountSettings = smsAccountSettings;
        _addressService = addressService;
        _affiliateService = affiliateService;
        _customerService = customerService;
        _smsAccountService = smsAccountService;
        _eventPublisher = eventPublisher;
        _languageService = languageService;
        _localizationService = localizationService;
        _smsTemplateService = smsTemplateService;
        _messageTokenProvider = messageTokenProvider;
        _orderService = orderService;
        _productService = productService;
        _queuedEmailService = queuedEmailService;
        _storeContext = storeContext;
        _storeService = storeService;
        _tokenizer = tokenizer;
        _smsSender = smsSender;
        _queuedSMSService = queuedSMSService;
        _customerService = customerService;
        _customerClubService = customerClubService;
        _smsProviderConfigService = smsProviderConfigService;
        _smsGatewayDispatcher = smsGatewayDispatcher;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get active message templates by the name
    /// </summary>
    /// <param name="smsTemplateName">Message template name</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of message templates
    /// </returns>
    public virtual async Task<IList<SMSTemplate>> GetActiveSMSTemplatesAsync(string smsTemplateName, int storeId = 1)
    {
        //get message templates by the name
        var smsTemplates = await _smsTemplateService.GetSMSTemplatesByNameAsync(smsTemplateName, storeId);

        //no template found
        if (!smsTemplates?.Any() ?? true)
            return new List<SMSTemplate>();

        //filter active templates
        smsTemplates = smsTemplates.Where(smsTemplate => smsTemplate.IsActive).ToList();

        return smsTemplates;
    }

    /// <summary>
    /// Get EmailAccount to use with a message templates
    /// </summary>
    /// <param name="smsTemplate">Message template</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the emailAccount
    /// </returns>
    public virtual async Task<SMSAccount> GetSMSAccountOfMessageTemplateAsync(SMSTemplate smsTemplate)
    {
        var smsAccountId = await _localizationService.GetLocalizedAsync(smsTemplate, mt => mt.SMSAccountId);
        //some 0 validation (for localizable "Email account" dropdownlist which saves 0 if "Standard" value is chosen)
        if (smsAccountId == 0)
            smsAccountId = smsTemplate.SMSAccountId;

        var smsAccount = (await _smsAccountService.GetSMSAccountByIdAsync(smsAccountId) ?? await _smsAccountService.GetSMSAccountByIdAsync(_smsAccountSettings.DefaultSMSAccountId)) ??
                           (await _smsAccountService.GetAllSMSAccountsAsync()).FirstOrDefault();
        return smsAccount;
    }

    #endregion

    #region Common

    /// <summary>
    /// Send notification
    /// </summary>
    /// <param name="smsTemplate">Message template</param>
    /// <param name="emailAccount">Email account</param>
    /// <param name="languageId">Language identifier</param>
    /// <param name="tokens">Tokens</param>
    /// <param name="toEmailAddress">Recipient email address</param>
    /// <param name="toName">Recipient name</param>
    /// <param name="attachmentFilePath">Attachment file path</param>
    /// <param name="attachmentFileName">Attachment file name</param>
    /// <param name="replyToEmailAddress">"Reply to" email</param>
    /// <param name="replyToName">"Reply to" name</param>
    /// <param name="fromEmail">Sender email. If specified, then it overrides passed "emailAccount" details</param>
    /// <param name="fromName">Sender name. If specified, then it overrides passed "emailAccount" details</param>
    /// <param name="subject">Subject. If specified, then it overrides subject of a message template</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<int> SendNotificationAsync(SMSTemplate smsTemplate,
        SMSAccount smsAccount, IList<Token> tokens,
        string toPhone, bool useQueuedSMS = true, string fromUser = "system")
    {
        if (smsTemplate == null)
            throw new ArgumentNullException(nameof(smsTemplate));

        //retrieve localized message template data
        var body = await _localizationService.GetLocalizedAsync(smsTemplate, mt => mt.Body);

        //Replace subject and body tokens 
        var bodyReplaced = _tokenizer.Replace(body, tokens, true);
        if (!string.IsNullOrEmpty(bodyReplaced))
        {
            try
            {
                var templateSenderLine = _smsProviderConfigService != null && smsTemplate.Id > 0
                    ? await _smsProviderConfigService.GetTemplateSenderLineAsync(smsTemplate.Id)
                    : string.Empty;
                var effectiveFrom = !string.IsNullOrWhiteSpace(templateSenderLine)
                    ? templateSenderLine
                    : (!string.IsNullOrWhiteSpace(smsAccount?.SenderNumber) ? smsAccount.SenderNumber : fromUser);

                if (!useQueuedSMS)
                {
                    if (_smsGatewayDispatcher != null && !string.IsNullOrWhiteSpace(templateSenderLine))
                    {
                        var sendRes = await _smsGatewayDispatcher.SendDirectAsync(smsAccount, templateSenderLine, toPhone, bodyReplaced.Trim());
                        return sendRes.Success ? 1 : 0;
                    }
                    return await _smsSender.SendSMSAsync(smsAccount, toPhone, bodyReplaced.Trim(), null);
                }
                else
                {
                    await _queuedSMSService.InsertQueuedSMSAsync(new QueuedSMS
                    {
                        From = effectiveFrom,
                        Priority = QueuedEmailPriority.Low,
                        To = toPhone,
                        Body = bodyReplaced,
                        CreatedOnUtc = DateTime.UtcNow,
                        SMSAccountId = smsAccount.Id
                    });
                    return 1;
                }
            }
            catch
            {
                return 0;
            }
        }
        return 0;
    }

    #endregion

    #region Methods
    /// <summary>
    /// Sends a 'Back in stock' notification message to a customer
    /// </summary>
    /// <param name="subscription">Subscription</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendBackInStockNotificationAsync(BackInStockSubscription subscription)
    {
        if (subscription == null)
            throw new ArgumentNullException(nameof(subscription));

        var customer = await _customerService.GetCustomerByIdAsync(subscription.CustomerId);

        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //ensure that customer is registered (simple and fast way)

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);
        await _messageTokenProvider.AddBackInStockTokensAsync(commonTokens, subscription);

        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.BackInStockNotification, 1);
        if (!smsTemplates.Any())
            return new List<int>();

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);

            var tokens = new List<Token>(commonTokens);
            var address = await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);
            if (address == null)
                return 0;

            var toPhone = address.PhoneNumber;
            var toName = await _customerService.GetCustomerFullNameAsync(customer);

            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhone);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends a 'Back in stock' notification message to a customer
    /// </summary>
    /// <param name="subscription">Subscription</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendBackInStockNotificationFromStoreAsync(BackInStockSubscription subscription)
    {
        if (subscription == null)
            throw new ArgumentNullException(nameof(subscription));

        var customer = await _customerService.GetCustomerByIdAsync(subscription.CustomerId);

        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //ensure that customer is registered (simple and fast way)

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);
        await _messageTokenProvider.AddBackInStockTokensAsync(commonTokens, subscription);

        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.BackInStockFromStoreNotification, 1);
        if (!smsTemplates.Any())
            return new List<int>();

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);

            var tokens = new List<Token>(commonTokens);
            var address = await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);
            if (address == null)
                return 0;

            var toPhone = address.PhoneNumber;
            var toName = await _customerService.GetCustomerFullNameAsync(customer);

            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhone);
        }).ToListAsync();
    }

    public virtual async Task<bool> AddFestivalToQueuedSMS(string body)
    {
        var customers = await _customerService.GetAllCustomersAsync();

        if (customers == null)
            throw new ArgumentNullException(nameof(customers));

        //ensure that customer is registered (simple and fast way)

        //tokens
        var commonTokens = new List<Token>();
        //await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customers);
        //await _messageTokenProvider.AddBackInStockTokensAsync(commonTokens, subscription);

        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.FestivalCustomerNotification);
        if (!smsTemplates.Any())
            return false;

        //email account
        var smsAccount = await _smsAccountService.GetIsDefaultSMSAccount();
        var queuedSMSs = new List<QueuedSMS>();
        var tokens = new List<Token>(commonTokens);
        foreach (var customer in customers)
        {
            var address = await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);
            if (address == null)
                return false;

            var toPhone = address.PhoneNumber;
            var toName = await _customerService.GetCustomerFullNameAsync(customer);

            queuedSMSs.Add(new QueuedSMS
            {
                Priority = QueuedEmailPriority.Low,
                To = toPhone,
                Body = body,
                CreatedOnUtc = DateTime.UtcNow,
                SMSAccountId = smsAccount.Id
            });
        }

        await _queuedSMSService.InsertQueuedSMSAsync(queuedSMSs);
        return true;
    }

    public virtual async Task<bool> AddFestivalToQueuedSMS(List<string> phoneNumbers, string body)
    {
        if (!phoneNumbers.Any())
            return false;

        //ensure that customer is registered (simple and fast way)

        //tokens
        var commonTokens = new List<Token>();
        //await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customers);
        //await _messageTokenProvider.AddBackInStockTokensAsync(commonTokens, subscription);

        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.FestivalCustomerNotification);
        if (!smsTemplates.Any())
            return false;

        //email account
        var smsAccount = await _smsAccountService.GetIsDefaultSMSAccount();
        var queuedSMSs = new List<QueuedSMS>();
        foreach (var number in phoneNumbers)
        {
            queuedSMSs.Add(new QueuedSMS
            {
                Priority = QueuedEmailPriority.Low,
                PriorityId = (int)QueuedEmailPriority.Low,
                To = number,
                Body = body,
                CreatedOnUtc = DateTime.UtcNow,
                SMSAccountId = smsAccount.Id
            });
        }

        await _queuedSMSService.InsertQueuedSMSAsync(queuedSMSs);
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="customer"></param>
    /// <returns></returns>
    public virtual async Task<IList<int>> SendCustomerPasswordRecoverySMSAsync(Customer customer, string validationCode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var store = await _storeContext.GetCurrentStoreAsync();
        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerPasswordRecoveryMessage, store.Id);
        if (!smsTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);

            var tokens = new List<Token>(commonTokens);
            //event notification
            var toPhonenumber = customer.Username;
            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhonenumber, false);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerRegisterBySMSAsync(Customer customer, string validationCode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var store = await _storeContext.GetCurrentStoreAsync();
        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerRegisterBySMSMessage, store.Id);
        if (!smsTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);

            var tokens = new List<Token>(commonTokens);
            //event notification
            var toPhonenumber = customer.Username;
            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhonenumber, false);
        }).ToListAsync();
    }


    /// <summary>
    /// Sends a welcome message to a customer
    /// </summary>
    /// <param name="customer">Customer instance</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendCustomerWelcomeMessageAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var store = await _storeContext.GetCurrentStoreAsync();

        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerWelcomeMessage);
        if (!smsTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            var tokens = new List<Token>(commonTokens);
            //sms account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);
            var toEmail = customer.Email;
            var toName = await _customerService.GetCustomerFullNameAsync(customer);

            var address = await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);
            if (address == null)
                return 0;

            var toPhone = address.PhoneNumber;

            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhone);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends 'New Return Request' message to a customer
    /// </summary>
    /// <param name="returnRequest">Return request</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="order">Order</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendNewReturnRequestCustomerNotificationAsync(ReturnRequest returnRequest, OrderItem orderItem, Order order)
    {
        if (returnRequest == null)
            throw new ArgumentNullException(nameof(returnRequest));

        if (orderItem == null)
            throw new ArgumentNullException(nameof(orderItem));

        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var store = await _storeService.GetStoreByIdAsync(order.StoreId) ?? await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.NewReturnRequestCustomerNotification, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var customer = await _customerService.GetCustomerByIdAsync(returnRequest.CustomerId);

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var tokens = new List<Token>(commonTokens);

            //event notification
            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

            var toEmail = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toEmail);
        }).ToListAsync();
    }


    /// <summary>
    /// Sends an order cancelled notification to a customer
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendOrderCancelledCustomerNotificationAsync(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var store = await _storeService.GetStoreByIdAsync(order.StoreId) ?? await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderCancelledCustomerNotification, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

            var toPhonenumber = billingAddress.PhoneNumber;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }


    /// <summary>
    /// Sends an order completed notification to a customer
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <param name="languageId">Message language identifier</param>
    /// <param name="attachmentFilePath">Attachment file path</param>
    /// <param name="attachmentFileName">Attachment file name. If specified, then this file name will be sent to a recipient. Otherwise, "AttachmentFilePath" name will be used.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendOrderCompletedCustomerNotificationAsync(Order order,
string attachmentFilePath = null, string attachmentFileName = null)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderCompletedCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var tokens = new List<Token>(commonTokens);
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);
            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }


    /// <summary>
    /// Sends an order paid notification to a customer
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <param name="languageId">Message language identifier</param>
    /// <param name="attachmentFilePath">Attachment file path</param>
    /// <param name="attachmentFileName">Attachment file name. If specified, then this file name will be sent to a recipient. Otherwise, "AttachmentFilePath" name will be used.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendOrderPaidCustomerNotificationAsync(Order order,
string attachmentFilePath = null, string attachmentFileName = null)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = !order.PickupInStore ? await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderPaidCustomerNotification)
            : await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderPaidPickupInStoreCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var tokens = new List<Token>(commonTokens);
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);
            //var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
            var phonenumber = customer.Username;
            //var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, phonenumber);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends an order placed notification to a customer
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <param name="languageId">Message language identifier</param>
    /// <param name="attachmentFilePath">Attachment file path</param>
    /// <param name="attachmentFileName">Attachment file name. If specified, then this file name will be sent to a recipient. Otherwise, "AttachmentFilePath" name will be used.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendOrderPlacedCustomerNotificationAsync(Order order,
        string attachmentFilePath = null, string attachmentFileName = null)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderPlacedCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var tokens = new List<Token>(commonTokens);

            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

            var toPhonenumber = billingAddress.PhoneNumber;

            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }


    /// <summary>
    /// Send order NPS
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task SendOrderNPSCustomerNotificationAsync(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderNPSCustomerNotification);
        if (!messageTemplates.Any())
            throw new ArgumentNullException(nameof(messageTemplates));

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        try
        {
            await messageTemplates.SelectAwait(async messageTemplate =>
            {
                //email account
                var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

                var tokens = new List<Token>(commonTokens);

                var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

                var toPhonenumber = customer.Username;

                return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
            }).ToListAsync();
        }
        catch
        {
            // ignored
        }
    }

    /// <summary>
    /// Sends an order refunded notification to a customer
    /// </summary>
    /// <param name="order">Order instance</param>
    /// <param name="refundedAmount">Amount refunded</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendOrderRefundedCustomerNotificationAsync(Order order, decimal refundedAmount)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.OrderRefundedCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddOrderRefundedTokensAsync(commonTokens, order, refundedAmount);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var tokens = new List<Token>(commonTokens);

            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends a discount coupon code to customer
    /// </summary>
    /// <param name="customer">Customer instance</param>
    /// <param name="coupon">discount coupon</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendCustomerDiscountNotificationAsync(CustomerClub customerClub)
    {
        return new List<int>();
        if (customerClub == null)
            throw new ArgumentNullException(nameof(customerClub));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.DiscountGeneratedCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddDiscountTokensAsync(commonTokens, customerClub);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);
            var tokens = new List<Token>(commonTokens);
            var toPhonenumber = customerClub.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }


    /// <summary>
    /// Sends 'Return Request status changed' message to a customer
    /// </summary>
    /// <param name="returnRequest">Return request</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="order">Order</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendReturnRequestStatusChangedCustomerNotificationAsync(ReturnRequest returnRequest, OrderItem orderItem, Order order)
    {
        if (returnRequest == null)
            throw new ArgumentNullException(nameof(returnRequest));

        if (orderItem == null)
            throw new ArgumentNullException(nameof(orderItem));

        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var store = await _storeService.GetStoreByIdAsync(order.StoreId) ?? await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.ReturnRequestStatusChangedCustomerNotification, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var customer = await _customerService.GetCustomerByIdAsync(returnRequest.CustomerId);

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);
        await _messageTokenProvider.AddReturnRequestTokensAsync(commonTokens, returnRequest, orderItem);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);
            var tokens = new List<Token>(commonTokens);
            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends a shipment delivered notification to a customer
    /// </summary>
    /// <param name="shipment">Shipment</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendShipmentDeliveredCustomerNotificationAsync(Shipment shipment)
    {
        if (shipment == null)
            throw new ArgumentNullException(nameof(shipment));

        var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);

        if (order == null)
            throw new Exception("Order cannot be loaded");

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.ShipmentDeliveredCustomerNotification);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddShipmentTokensAsync(commonTokens, shipment);
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);
            var tokens = new List<Token>(commonTokens);
            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

            var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }

    /// <summary>
    /// Sends a shipment sent notification to a customer
    /// </summary>
    /// <param name="shipment">Shipment</param>
    /// <param name="languageId">Message language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the queued email identifier
    /// </returns>
    public virtual async Task<IList<int>> SendShipmentSentCustomerNotificationAsync(Shipment shipment)
    {
        if (shipment == null)
            throw new ArgumentNullException(nameof(shipment));

        var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);

        // if city is not tehran
        string temp = string.Empty;
        var shippingAddress = await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value);


        if (shippingAddress.CityId == (int)CityDeliveryCodeEnum.CityId
            && order.ShippingMethod.Equals
            (await _localizationService.GetResourceAsync("Admin.Checkout.ShippingMethodName.Fares")))
        {
            temp = SMSTemplateSystemNames.ShipmentSentCustomerNotificationTehran;
        }
        else
        {
            temp = SMSTemplateSystemNames.ShipmentSentCustomerNotification;
        }

        if (string.IsNullOrEmpty(temp))
            return new List<int>();

        if (order == null)
            throw new Exception("Order cannot be loaded");

        var messageTemplates = await GetActiveSMSTemplatesAsync(temp);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddShipmentTokensAsync(commonTokens, shipment);
        await _messageTokenProvider.AddOrderTokensAsync(commonTokens, order);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);

        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var tokens = new List<Token>(commonTokens);
            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var toPhonenumber = billingAddress.PhoneNumber;
            return await SendNotificationAsync(messageTemplate, smsAccount, tokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerPasswordRecoveryMessageAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var store = await _storeContext.GetCurrentStoreAsync();
        var smsTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerPasswordRecoveryMessage, store.Id);
        if (!smsTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, customer);

        return await smsTemplates.SelectAwait(async smsTemplate =>
        {
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(smsTemplate);
            var tokens = new List<Token>(commonTokens);
            var toPhone = customer.Username;
            return await SendNotificationAsync(smsTemplate, smsAccount, tokens, toPhone);
        }).ToListAsync();
    }

    public virtual async Task SendNewOrderNoteAddedCustomerNotificationAsync(OrderNote orderNote)
    {
        if (orderNote == null)
            throw new ArgumentNullException(nameof(orderNote));

        var order = await _orderService.GetOrderByIdAsync(orderNote.OrderId);

        if (order == null)
            throw new Exception("Order cannot be loaded");

        var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

        //sms account
        var smsAccount = await _smsAccountService.GetIsDefaultSMSAccount();

        var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
        var toNumber = string.IsNullOrEmpty(billingAddress.PhoneNumber) ? customer.Username : billingAddress.PhoneNumber;

        await _smsSender.SendSMSAsync(smsAccount, toNumber, orderNote.Note.Trim());
    }

    public virtual async Task<IList<int>> SendOrderPostTrackingNumberAsync(Shipment shipment)
    {
        var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);

        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var store = await _storeService.GetStoreByIdAsync(order.StoreId) ?? await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerShipmentPostTrackingNumberNotification, shipment.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddShipmentTokensAsync(commonTokens, shipment);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var shippingAddress = await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value);

            var toPhonenumber = shippingAddress.PhoneNumber;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendOrderTipaxPostTrackingNumberAsync(Shipment shipment)
    {
        var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);

        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerShipmentTipaxPostTrackingNumberNotification, shipment.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        //tokens
        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddShipmentTokensAsync(commonTokens, shipment);
        await _messageTokenProvider.AddCustomerTokensAsync(commonTokens, order.CustomerId);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var shippingAddress = await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value);

            var toPhonenumber = shippingAddress.PhoneNumber;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendResetCustomerPointsMessageAsync(int customerId)
    {
        if (customerId == null)
            throw new ArgumentNullException(nameof(customerId));

        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        if (customerId == null)
            throw new Exception("No customer found");

        var store = await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerResetPointsMessage, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();


        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerClubTokensAsync(commonTokens, customer);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var toPhonenumber = customer.Username;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerClubLevelChangeMessageAsync(int customerId)
    {
        if (customerId == null)
            throw new ArgumentNullException(nameof(customerId));

        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        if (customerId == null)
            throw new Exception("No customer found");

        var store = await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerClubLevelChangeMessage, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerClubTokensAsync(commonTokens, customer);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var toPhonenumber = customer.Username;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerClubWelcomingMessageAsync(int customerId)
    {
        if (customerId == null)
            throw new ArgumentNullException(nameof(customerId));

        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        if (customerId == null)
            throw new Exception("No customer found");

        var store = await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerClubWelcomingMessage, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerClubTokensAsync(commonTokens, customer);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var toPhonenumber = customer.Username;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerBirthdayGiftAsync(int customerId, GiftCard giftCard)
    {
        if (customerId <= 0)
            throw new ArgumentNullException(nameof(customerId));

        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        if (customer == null)
            throw new Exception("No customer found");

        var store = await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerClubBirthdayMesssage, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerClubTokensAsync(commonTokens, customer);
        await _messageTokenProvider.AddGiftCardTokensAsync(commonTokens, giftCard);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var toPhonenumber = customer.Username;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }

    public virtual async Task<IList<int>> SendCustomerClubUseDiscountMessageAsync(string phonenumber)
    {
        if (phonenumber == null)
            throw new ArgumentNullException(nameof(phonenumber));

        var customer = await _customerService.GetCustomerByUsernameAsync(phonenumber);

        if (phonenumber == null)
            throw new Exception("No customer found");

        var store = await _storeContext.GetCurrentStoreAsync();

        var messageTemplates = await GetActiveSMSTemplatesAsync(SMSTemplateSystemNames.CustomerClubUseDiscountMesssage, store.Id);
        if (!messageTemplates.Any())
            return new List<int>();

        var commonTokens = new List<Token>();
        await _messageTokenProvider.AddCustomerClubTokensAsync(commonTokens, customer);
        return await messageTemplates.SelectAwait(async messageTemplate =>
        {
            //email account
            var smsAccount = await GetSMSAccountOfMessageTemplateAsync(messageTemplate);

            var toPhonenumber = customer.Username;

            return await SendNotificationAsync(messageTemplate, smsAccount, commonTokens, toPhonenumber);
        }).ToListAsync();
    }
    #endregion
}
