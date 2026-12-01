using Domain.Entities.Customers;
using Domain.Entities.Orders;
using SharedKernel;
using System.Linq.Expressions;

namespace Application.Orders.Interfaces;

/// <summary>
/// Interface for gift card service operations
/// </summary>
public partial interface IGiftCardService
{
    /// <summary>
    /// Deletes a gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    Task DeleteGiftCardAsync(GiftCard giftCard);

    /// <summary>
    /// Gets a gift card by identifier
    /// </summary>
    /// <param name="giftCardId">Gift card identifier</param>
    /// <returns>Gift card</returns>
    Task<GiftCard> GetGiftCardByIdAsync(int giftCardId);

    /// <summary>
    /// Gets gift cards by coupon code
    /// </summary>
    /// <param name="couponCode">Coupon code</param>
    /// <returns>List of gift cards</returns>
    Task<IList<GiftCard>> GetGiftCardsByCouponCodeAsync(string couponCode);

    /// <summary>
    /// Gets a single gift card by coupon code
    /// </summary>
    /// <param name="couponCode">Coupon code</param>
    /// <returns>Gift card</returns>
    Task<GiftCard> GetGiftCardByCouponCodeAsync(string couponCode);

    /// <summary>
    /// Checks if any gift card matches the given condition
    /// </summary>
    /// <param name="predicate">Condition to check</param>
    /// <returns>True if exists</returns>
    Task<bool> Any(Expression<Func<GiftCard, bool>> predicate);

    /// <summary>
    /// Finds a single gift card by the specified condition
    /// </summary>
    /// <param name="predicate">Search condition</param>
    /// <returns>Gift card</returns>
    Task<GiftCard> Find(Expression<Func<GiftCard, bool>> predicate);

    /// <summary>
    /// Gets all gift cards with filtering
    /// </summary>
    Task<IPagedList<GiftCard>> GetAllGiftCardsAsync(
        int? purchasedWithOrderId = null,
        int? usedWithOrderId = null,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        bool? isGiftCardActivated = null,
        string giftCardCouponCode = null,
        string recipientName = null,
        bool? giftCardNotExpired = true,
        int pageIndex = 0,
        int pageSize = int.MaxValue);

    /// <summary>
    /// Inserts a new gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    Task InsertGiftCardAsync(GiftCard giftCard);

    /// <summary>
    /// Updates an existing gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    Task UpdateGiftCardAsync(GiftCard giftCard);

    /// <summary>
    /// Gets gift cards associated with a specific order item
    /// </summary>
    /// <param name="purchasedWithOrderItemId">Order item identifier</param>
    /// <returns>List of gift cards</returns>
    Task<IList<GiftCard>> GetGiftCardsByPurchasedWithOrderItemIdAsync(int purchasedWithOrderItemId);

    /// <summary>
    /// Gets active gift cards applied by a specific customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>List of gift cards</returns>
    Task<IList<GiftCard>> GetActiveGiftCardsAppliedByCustomerAsync(Customer customer);

    /// <summary>
    /// Generates a new gift card code
    /// </summary>
    /// <returns>New gift card code</returns>
    string GenerateGiftCardCode();

    /// <summary>
    /// Deletes gift card usage history for an order
    /// </summary>
    /// <param name="order">Order</param>
    Task DeleteGiftCardUsageHistoryAsync(Order order);

    /// <summary>
    /// Gets remaining balance of a gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>Remaining amount</returns>
    Task<decimal> GetGiftCardRemainingAmountAsync(GiftCard giftCard);

    /// <summary>
    /// Gets usage history of a gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>List of usage history entries</returns>
    Task<IList<GiftCardUsageHistory>> GetGiftCardUsageHistoryAsync(GiftCard giftCard);

    /// <summary>
    /// Gets gift card usage history for an order
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>List of usage history entries</returns>
    Task<IList<GiftCardUsageHistory>> GetGiftCardUsageHistoryAsync(Order order);

    /// <summary>
    /// Inserts a gift card usage history record
    /// </summary>
    /// <param name="giftCardUsageHistory">Usage history entry</param>
    Task InsertGiftCardUsageHistoryAsync(GiftCardUsageHistory giftCardUsageHistory);

    /// <summary>
    /// Validates a gift card for a specific customer
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <param name="customer">Customer</param>
    /// <returns>True if valid</returns>
    Task<bool> IsGiftCardValidAsync(GiftCard giftCard, Customer customer);

    /// <summary>
    /// Gets gift cards by customer ID with filters
    /// </summary>
    Task<IPagedList<GiftCard>> GetGiftCardByCustomerIdAsync(int customerId, int? activatedId = null, string couponCode = null, string recipientName = null, int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets all gift cards for a specific customer
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>Paginated gift cards</returns>
    Task<IPagedList<GiftCard>> GetGiftCardByCustomerIdAsync(int customerId);

    /// <summary>
    /// Creates a birthday gift card for the given customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>Created gift card</returns>
    Task<GiftCard> CreateGiftCardForBirthDay(Customer customer);
}
