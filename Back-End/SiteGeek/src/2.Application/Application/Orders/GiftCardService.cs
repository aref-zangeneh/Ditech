using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Extensions.Events;
using Application.Orders.Interfaces;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Common;
using System.Linq.Expressions;

namespace Application.Orders;

/// <summary>
/// Gift card service
/// </summary>
public partial class GiftCardService : IGiftCardService
{
    #region Fields

    private readonly ICustomerService _customerService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IRepository<GiftCard> _giftCardRepository;
    private readonly IRepository<GiftCardUsageHistory> _giftCardUsageHistoryRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly ICustomerClubService _customerClubService;
    private readonly ISettingService _settingService;
    private readonly CommonSettings _commonSettings;
    #endregion

    #region Ctor

    public GiftCardService(ICustomerService customerService,
        IEventPublisher eventPublisher,
        IRepository<GiftCard> giftCardRepository,
        IRepository<GiftCardUsageHistory> giftCardUsageHistoryRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<Order> orderRepository,
        IRepository<Customer> customerRepository,
        ICustomerClubService customerClubService,
        ISettingService settingService,
        CommonSettings commonSettings)
    {
        _customerService = customerService;
        _eventPublisher = eventPublisher;
        _giftCardRepository = giftCardRepository;
        _giftCardUsageHistoryRepository = giftCardUsageHistoryRepository;
        _orderItemRepository = orderItemRepository;
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _settingService = settingService;
        _customerClubService = customerClubService;
        _commonSettings = commonSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Deletes a gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteGiftCardAsync(GiftCard giftCard)
    {
        await _giftCardRepository.DeleteAsync(giftCard);
    }

    /// <summary>
    /// Gets a gift card
    /// </summary>
    /// <param name="giftCardId">Gift card identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the gift card entry
    /// </returns>
    public virtual async Task<GiftCard> GetGiftCardByIdAsync(int giftCardId)
    {
        return await _giftCardRepository.GetByIdAsync(giftCardId, cache => default);
    }

    /// <summary>
    /// Gets all gift cards
    /// </summary>
    /// <param name="purchasedWithOrderId">Associated order ID; null to load all records</param>
    /// <param name="usedWithOrderId">The order ID in which the gift card was used; null to load all records</param>
    /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
    /// <param name="isGiftCardActivated">Value indicating whether gift card is activated; null to load all records</param>
    /// <param name="giftCardCouponCode">Gift card coupon code; null to load all records</param>
    /// <param name="recipientName">Recipient name; null to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the gift cards
    /// </returns>
    public virtual async Task<IPagedList<GiftCard>> GetAllGiftCardsAsync(int? purchasedWithOrderId = null, int? usedWithOrderId = null,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        bool? isGiftCardActivated = null, string giftCardCouponCode = null,
        string recipientName = null, bool? giftCardNotExpired = null,
        int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var giftCards = await _giftCardRepository.GetAllPagedAsync(query =>
        {
            if (purchasedWithOrderId.HasValue)
            {
                query = from gc in query
                        join oi in _orderItemRepository.Table on gc.PurchasedWithOrderItemId equals oi.Id
                        where oi.OrderId == purchasedWithOrderId.Value
                        select gc;
            }

            if (usedWithOrderId.HasValue)
                query = from gc in query
                        join gcuh in _giftCardUsageHistoryRepository.Table on gc.Id equals gcuh.GiftCardId
                        where gcuh.UsedWithOrderId == usedWithOrderId
                        select gc;

            if (createdFromUtc.HasValue)
                query = query.Where(gc => createdFromUtc.Value <= gc.CreatedOnUtc);
            if (createdToUtc.HasValue)
                query = query.Where(gc => createdToUtc.Value >= gc.CreatedOnUtc);
            if (isGiftCardActivated.HasValue)
                query = query.Where(gc => gc.IsGiftCardActivated == isGiftCardActivated.Value);
            if (!string.IsNullOrEmpty(giftCardCouponCode))
                query = query.Where(gc => gc.GiftCardCouponCode == giftCardCouponCode);
            if (!string.IsNullOrWhiteSpace(recipientName))
                query = query.Where(c => c.RecipientName.Contains(recipientName));
            if (giftCardNotExpired.HasValue)
                query = query.Where(c => giftCardNotExpired.Value ? c.CreatedOnUtc.AddDays(c.RemainingDays) > DateTime.UtcNow : c.CreatedOnUtc.AddDays(c.RemainingDays) < DateTime.UtcNow);
            query = query.OrderByDescending(gc => gc.CreatedOnUtc);

            return query;
        }, pageIndex, pageSize);

        return giftCards;
    }

    /// <summary>
    /// Inserts a gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertGiftCardAsync(GiftCard giftCard)
    {
        await _giftCardRepository.InsertAsync(giftCard);
    }

    /// <summary>
    /// Updates the gift card
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateGiftCardAsync(GiftCard giftCard)
    {
        await _giftCardRepository.UpdateAsync(giftCard);
    }

    /// <summary>
    /// Gets gift cards by 'PurchasedWithOrderItemId'
    /// </summary>
    /// <param name="purchasedWithOrderItemId">Purchased with order item identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the gift card entries
    /// </returns>
    public virtual async Task<IList<GiftCard>> GetGiftCardsByPurchasedWithOrderItemIdAsync(int purchasedWithOrderItemId)
    {
        if (purchasedWithOrderItemId == 0)
            return new List<GiftCard>();

        var query = _giftCardRepository.Table;
        query = query.Where(gc => gc.PurchasedWithOrderItemId.HasValue && gc.PurchasedWithOrderItemId.Value == purchasedWithOrderItemId);
        query = query.OrderBy(gc => gc.Id);

        var giftCards = await query.ToListAsync();

        return giftCards;
    }

    /// <summary>
    /// Get active gift cards that are applied by a customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the active gift cards
    /// </returns>
    public virtual async Task<IList<GiftCard>> GetActiveGiftCardsAppliedByCustomerAsync(Customer customer)
    {
        var result = new List<GiftCard>();
        if (customer == null)
            return result;

        var couponCodes = await _customerService.ParseAppliedGiftCardCouponCodesAsync(customer);
        foreach (var couponCode in couponCodes)
        {
            var giftCards = await GetAllGiftCardsAsync(isGiftCardActivated: true, giftCardCouponCode: couponCode);
            foreach (var gc in giftCards)
                if (await IsGiftCardValidAsync(gc, customer))
                    result.Add(gc);
        }

        return result;
    }

    /// <summary>
    /// Generate new gift card code
    /// </summary>
    /// <returns>Result</returns>
    public virtual string GenerateGiftCardCode()
    {
        var length = 16;
        var result = GenerateGiftCardCodes(1).FirstOrDefault();
        if (result.Length > length)
            result = result[0..length];
        return result;
    }

    /// <summary>
    /// Delete gift card usage history
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteGiftCardUsageHistoryAsync(Order order)
    {
        var giftCardUsageHistory = await GetGiftCardUsageHistoryAsync(order);

        await _giftCardUsageHistoryRepository.DeleteAsync(giftCardUsageHistory);

        var query = _giftCardRepository.Table;

        var giftCardIds = giftCardUsageHistory.Select(gcuh => gcuh.GiftCardId).ToArray();
        var giftCards = await query.Where(bp => giftCardIds.Contains(bp.Id)).ToListAsync();

        //event notification
        foreach (var giftCard in giftCards)
            await _eventPublisher.EntityUpdatedAsync(giftCard);
    }

    /// <summary>
    /// Gets a gift card remaining amount
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the gift card remaining amount
    /// </returns>
    public virtual async Task<decimal> GetGiftCardRemainingAmountAsync(GiftCard giftCard)
    {
        if (giftCard == null)
            throw new ArgumentNullException(nameof(giftCard));

        var result = giftCard.Amount;

        foreach (var gcuh in await GetGiftCardUsageHistoryAsync(giftCard))
            result -= gcuh.UsedValue;

        if (result < decimal.Zero)
            result = decimal.Zero;

        return result;
    }

    /// <summary>
    /// Gets a gift card usage history entries
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<GiftCardUsageHistory>> GetGiftCardUsageHistoryAsync(GiftCard giftCard)
    {
        if (giftCard is null)
            throw new ArgumentNullException(nameof(giftCard));

        return await _giftCardUsageHistoryRepository.Table
            .Where(gcuh => gcuh.GiftCardId == giftCard.Id)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a gift card usage history entries
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<GiftCardUsageHistory>> GetGiftCardUsageHistoryAsync(Order order)
    {
        if (order is null)
            throw new ArgumentNullException(nameof(order));

        return await _giftCardUsageHistoryRepository.Table
            .Where(gcuh => gcuh.UsedWithOrderId == order.Id)
            .ToListAsync();
    }

    /// <summary>
    /// Inserts a gift card usage history entry
    /// </summary>
    /// <param name="giftCardUsageHistory">Gift card usage history entry</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertGiftCardUsageHistoryAsync(GiftCardUsageHistory giftCardUsageHistory)
    {
        await _giftCardUsageHistoryRepository.InsertAsync(giftCardUsageHistory);
    }

    /// <summary>
    /// Is gift card valid
    /// </summary>
    /// <param name="giftCard">Gift card</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsGiftCardValidAsync(GiftCard giftCard, Customer customer)
    {
        if (giftCard == null)
            throw new ArgumentNullException(nameof(giftCard));

        if (!giftCard.IsGiftCardActivated)
            return false;

        var remainingAmount = await GetGiftCardRemainingAmountAsync(giftCard);
        if (remainingAmount <= decimal.Zero)
            return false;

        var remainingDate = giftCard.CreatedOnUtc.AddDays(giftCard.RemainingDays);
        if (remainingDate < DateTime.UtcNow)
            return false;

        if (giftCard.CustomerId.HasValue && giftCard.CustomerId.Value != customer.Id)
            return false;

        return true;
    }

    public virtual async Task<IPagedList<GiftCard>> GetGiftCardByCustomerIdAsync(int customerId, int? activatedId = null, string couponCode = null, string recipientName = null, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var historyTb = _giftCardUsageHistoryRepository.Table;
        var orderTb = _orderRepository.Table;
        var giftCardTb = _giftCardRepository.Table;
        var castomerTb = _customerRepository.Table;

        var giftCards = await _giftCardRepository.GetAllPagedAsync(query =>
        {
            query = from gc in giftCardTb
                    join
his in historyTb on gc.Id equals his.GiftCardId
                    join
ord in orderTb on his.UsedWithOrderId equals ord.Id
                    where ord.CustomerId == customerId
                    select gc;

            var isActivatedOnly = activatedId == 0 ? null : activatedId == 1 ? true : (bool?)false;

            if (isActivatedOnly.HasValue)
                query = from gc in giftCardTb
                        join
  his in historyTb on gc.Id equals his.GiftCardId
                        join
ord in orderTb on his.UsedWithOrderId equals ord.Id
                        where gc.IsGiftCardActivated == isActivatedOnly
                        select gc;

            if (!string.IsNullOrEmpty(recipientName))
                query = from gc in giftCardTb
                        join
  his in historyTb on gc.Id equals his.GiftCardId
                        join
ord in orderTb on his.UsedWithOrderId equals ord.Id
                        where gc.RecipientName == recipientName
                        select gc;

            if (!string.IsNullOrEmpty(couponCode))
                query = from gc in giftCardTb
                        join
  his in historyTb on gc.Id equals his.GiftCardId
                        join
ord in orderTb on his.UsedWithOrderId equals ord.Id
                        where gc.GiftCardCouponCode == couponCode
                        select gc;

            return query;
        }, pageIndex, pageSize);
        return giftCards;
    }

    public virtual async Task<IPagedList<GiftCard>> GetGiftCardByCustomerIdAsync(int customerId)
    {
        //var historyTb = _giftCardUsageHistoryRepository.Table;
        //var orderTb = _orderRepository.Table;
        var giftCardTb = _giftCardRepository.Table;
        //var castomerTb = _customerRepository.Table;

        var giftCards = await _giftCardRepository.GetAllPagedAsync(query =>
        {
            query = from gc in giftCardTb
                        //join his in historyTb on gc.Id equals his.GiftCardId
                        //join ord in orderTb on his.UsedWithOrderId equals ord.Id
                    where gc.IsGiftCardActivated == true && gc.CustomerId == customerId
                    orderby gc.CreatedOnUtc descending
                    select gc;

            return query;
        });
        return giftCards;
    }

    public async Task<IList<GiftCard>> GetGiftCardsByCouponCodeAsync(string couponCode)
    {
        var giftCardTb = _giftCardRepository.Table;
        var query = from gc in giftCardTb
                    where gc.IsGiftCardActivated == true && gc.GiftCardCouponCode == couponCode
                    select gc;

        return await query.ToListAsync();
    }

    public async Task<GiftCard> GetGiftCardByCouponCodeAsync(string couponCode)
    {
        var giftCardTb = _giftCardRepository.Table;
        var query = from gc in giftCardTb
                    where gc.IsGiftCardActivated == true && gc.GiftCardCouponCode == couponCode
                    select gc;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> Any(Expression<Func<GiftCard, bool>> predicate)
    {
        var giftCardTb = _giftCardRepository.Table;
        return await giftCardTb.AnyAsync(predicate);
    }

    public async Task<GiftCard> Find(Expression<Func<GiftCard, bool>> predicate)
    {
        var giftCardTb = _giftCardRepository.Table;
        return await giftCardTb.FirstOrDefaultAsync(predicate);
    }

    public virtual IEnumerable<string> GenerateGiftCardCodes(int howMany)
    {
        return CreateCreditCardNumbers(GIFTCARD_PREFIX_LIST, howMany);
    }

    public virtual async Task<GiftCard> CreateGiftCardForBirthDay(Customer customer)
    {
        var customerLevel = await _customerClubService.CalculateCustomerClubLevel(customer.Id);
        var giftCard = new GiftCard();

        giftCard.IsGiftCardActivated = true;
        giftCard.Amount = await _settingService.GetSettingByKeyAsync<decimal>($"customerclubsettings.birthdaygiftcard.customerclublevelgiftcardamount-{customerLevel.Name}");
        giftCard.CustomerId = customer.Id;
        giftCard.CreatedOnUtc = DateTime.UtcNow;
        giftCard.RemainingDays = await _settingService.GetSettingByKeyAsync<int>("customerclubsettings.birthdaygiftcard.remainingdays");
        giftCard.GiftCardCouponCode = GenerateGiftCardCode();

        await InsertGiftCardAsync(giftCard);

        return giftCard;
    }

    protected static string GIFTCARD_PREFIX_LIST = "11105890";
    protected virtual string CreateCreditCardNumber(string prefix)
    {
        string ccnumber = prefix;

        while (ccnumber.Length < (16 - 1))
        {
            double rnd = (new Random().NextDouble() * 1.0f - 0f);

            ccnumber += Math.Floor(rnd * 10);

            Thread.Sleep(20);
        }


        // reverse number and convert to int
        var reversedCCnumberstring = ccnumber.ToCharArray().Reverse();

        var reversedCCnumberList = reversedCCnumberstring.Select(c => Convert.ToInt32(c.ToString()));

        // calculate sum

        int sum = 0;
        int pos = 0;
        int[] reversedCCnumber = reversedCCnumberList.ToArray();

        while (pos < 16 - 1)
        {
            int odd = reversedCCnumber[pos] * 2;

            if (odd > 9)
                odd -= 9;

            sum += odd;

            if (pos != (16 - 2))
                sum += reversedCCnumber[pos + 1];

            pos += 2;
        }

        // calculate check digit
        int checkdigit =
            Convert.ToInt32((Math.Floor((decimal)sum / 10) + 1) * 10 - sum) % 10;

        ccnumber += checkdigit;

        return ccnumber;
    }
    protected virtual IEnumerable<string> CreateCreditCardNumbers(string prefix, int howMany)
    {
        var result = new Stack<string>();

        for (int i = 0; i < howMany; i++)
        {
            result.Push(CreateCreditCardNumber(prefix));
        }

        return result;
    }
    protected virtual bool IsValidCreditCardNumber(string creditCardNumber)
    {
        try
        {
            var reversedNumber = creditCardNumber.ToCharArray().Reverse();

            int mod10Count = 0;
            for (int i = 0; i < reversedNumber.Count(); i++)
            {
                int augend = Convert.ToInt32(reversedNumber.ElementAt(i).ToString());

                if (((i + 1) % 2) == 0)
                {
                    string productstring = (augend * 2).ToString();
                    augend = 0;
                    for (int j = 0; j < productstring.Length; j++)
                    {
                        augend += Convert.ToInt32(productstring.ElementAt(j).ToString());
                    }
                }
                mod10Count += augend;
            }

            if ((mod10Count % 10) == 0)
            {
                return true;
            }
        }
        catch
        {
            return false;
        }
        return false;
    }
    #endregion
}