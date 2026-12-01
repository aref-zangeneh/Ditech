using Application.Messages.Tokens;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.Entities.Shipping;

namespace Application.Messages.Interfaces;

/// <summary>
/// Interface for sending workflow-related SMS messages
/// </summary>
public partial interface IWorkflowSMSService
{
    /// <summary>
    /// Sends a post tracking number notification via SMS.
    /// </summary>
    /// <param name="shipment">Shipment data</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderPostTrackingNumberAsync(Shipment shipment);

    /// <summary>
    /// Sends a Tipax-specific post tracking number SMS notification.
    /// </summary>
    /// <param name="shipment">Shipment data</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderTipaxPostTrackingNumberAsync(Shipment shipment);

    /// <summary>
    /// Sends a 'Back in stock' SMS notification.
    /// </summary>
    /// <param name="subscription">Back-in-stock subscription</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendBackInStockNotificationAsync(BackInStockSubscription subscription);

    /// <summary>
    /// Sends a store-based 'Back in stock' SMS notification.
    /// </summary>
    /// <param name="subscription">Back-in-stock subscription</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendBackInStockNotificationFromStoreAsync(BackInStockSubscription subscription);

    /// <summary>
    /// Sends festival SMS message to all queued customers.
    /// </summary>
    /// <param name="body">Message content</param>
    /// <returns>True if sent successfully</returns>
    Task<bool> AddFestivalToQueuedSMS(string body);

    /// <summary>
    /// Sends a festival SMS to specified phone numbers.
    /// </summary>
    /// <param name="phoneNumbers">List of phone numbers</param>
    /// <param name="body">Message content</param>
    /// <returns>True if sent successfully</returns>
    Task<bool> AddFestivalToQueuedSMS(List<string> phoneNumbers, string body);

    /// <summary>
    /// Sends password recovery SMS to customer.
    /// </summary>
    /// <param name="customer">Customer entity</param>
    /// <param name="validationCode">Validation code</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerPasswordRecoverySMSAsync(Customer customer, string validationCode);

    /// <summary>
    /// Sends registration SMS to customer.
    /// </summary>
    /// <param name="customer">Customer entity</param>
    /// <param name="validationCode">Validation code</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerRegisterBySMSAsync(Customer customer, string validationCode);

    /// <summary>
    /// Sends a welcome SMS to the customer.
    /// </summary>
    /// <param name="customer">Customer entity</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerWelcomeMessageAsync(Customer customer);

    /// <summary>
    /// Sends return request notification via SMS.
    /// </summary>
    /// <param name="returnRequest">Return request entity</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="order">Order entity</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendNewReturnRequestCustomerNotificationAsync(ReturnRequest returnRequest, OrderItem orderItem, Order order);

    /// <summary>
    /// Sends order cancellation notification via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderCancelledCustomerNotificationAsync(Order order);

    /// <summary>
    /// Sends a new order note notification via SMS.
    /// </summary>
    /// <param name="orderNote">Order note</param>
    Task SendNewOrderNoteAddedCustomerNotificationAsync(OrderNote orderNote);

    /// <summary>
    /// Sends order completion notification via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    /// <param name="attachmentFilePath">Optional attachment path</param>
    /// <param name="attachmentFileName">Optional attachment name</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderCompletedCustomerNotificationAsync(Order order, string attachmentFilePath = null, string attachmentFileName = null);

    /// <summary>
    /// Sends shipment delivery notification via SMS.
    /// </summary>
    /// <param name="shipment">Shipment data</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendShipmentDeliveredCustomerNotificationAsync(Shipment shipment);

    /// <summary>
    /// Sends order placed notification via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    /// <param name="attachmentFilePath">Optional attachment path</param>
    /// <param name="attachmentFileName">Optional attachment name</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderPlacedCustomerNotificationAsync(Order order, string attachmentFilePath = null, string attachmentFileName = null);

    /// <summary>
    /// Sends NPS survey request via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    Task SendOrderNPSCustomerNotificationAsync(Order order);

    /// <summary>
    /// Sends shipment sent notification via SMS.
    /// </summary>
    /// <param name="shipment">Shipment data</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendShipmentSentCustomerNotificationAsync(Shipment shipment);

    /// <summary>
    /// Sends return request status change notification via SMS.
    /// </summary>
    /// <param name="returnRequest">Return request</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="order">Order</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendReturnRequestStatusChangedCustomerNotificationAsync(ReturnRequest returnRequest, OrderItem orderItem, Order order);

    /// <summary>
    /// Sends refund notification via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    /// <param name="refundedAmount">Refund amount</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderRefundedCustomerNotificationAsync(Order order, decimal refundedAmount);

    /// <summary>
    /// Sends a discount coupon to the customer via SMS.
    /// </summary>
    /// <param name="customerClub">Customer club entity</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerDiscountNotificationAsync(CustomerClub customerClub);

    /// <summary>
    /// Sends order paid notification via SMS.
    /// </summary>
    /// <param name="order">Order entity</param>
    /// <param name="attachmentFilePath">Optional attachment path</param>
    /// <param name="attachmentFileName">Optional attachment name</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendOrderPaidCustomerNotificationAsync(Order order, string attachmentFilePath = null, string attachmentFileName = null);

    /// <summary>
    /// Sends password recovery message via SMS.
    /// </summary>
    /// <param name="customer">Customer entity</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerPasswordRecoveryMessageAsync(Customer customer);

    /// <summary>
    /// Sends a notification when customer club points are reset.
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendResetCustomerPointsMessageAsync(int customerId);

    /// <summary>
    /// Sends a notification when customer club level changes.
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerClubLevelChangeMessageAsync(int customerId);

    /// <summary>
    /// Sends a welcoming message to a customer joining the customer club.
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerClubWelcomingMessageAsync(int customerId);

    /// <summary>
    /// Sends birthday gift SMS to a customer.
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <param name="giftCard">Gift card</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerBirthdayGiftAsync(int customerId, GiftCard giftCard);

    /// <summary>
    /// Sends a notification that customer club discount is available.
    /// </summary>
    /// <param name="phonenumber">Customer phone number</param>
    /// <returns>List of queued SMS identifiers</returns>
    Task<IList<int>> SendCustomerClubUseDiscountMessageAsync(string phonenumber);

    /// <summary>
    /// Sends a generic SMS notification based on template and tokens.
    /// </summary>
    /// <param name="smsTemplate">SMS template</param>
    /// <param name="smsAccount">SMS account</param>
    /// <param name="tokens">Tokens</param>
    /// <param name="toPhone">Recipient phone number</param>
    /// <param name="useQueuedSMS">Flag to queue SMS or send directly</param>
    /// <param name="fromUser">Sender user info</param>
    /// <returns>Queued SMS ID</returns>
    Task<int> SendNotificationAsync(SMSTemplate smsTemplate, SMSAccount smsAccount, IList<Token> tokens,
        string toPhone, bool useQueuedSMS = true, string fromUser = "system");

    /// <summary>
    /// Gets active SMS templates by name and store.
    /// </summary>
    /// <param name="smsTemplateName">Template name</param>
    /// <param name="storeId">Store ID</param>
    /// <returns>List of active SMS templates</returns>
    Task<IList<SMSTemplate>> GetActiveSMSTemplatesAsync(string smsTemplateName, int storeId = 1);

    /// <summary>
    /// Gets the SMS account associated with a specific template.
    /// </summary>
    /// <param name="smsTemplate">SMS template</param>
    /// <returns>SMS account</returns>
    Task<SMSAccount> GetSMSAccountOfMessageTemplateAsync(SMSTemplate smsTemplate);
}
