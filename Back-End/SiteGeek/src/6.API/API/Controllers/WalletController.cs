using API.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Orders;
using Domain.Entities.Wallet;
using Domain.Entities.Wallet.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Storefront;
using System.Globalization;

namespace API.Controllers;

/// <summary>
/// Full-stack persistent Wallet, Gift Cards, Customer Club & Admin Storefront Feedback/Settings APIs.
/// Directly backed by SiteGeek's native WalletHistory, GiftCard, GiftCardUsageHistory,
/// CustomerClubLevel, RewardPointsHistory, GenericAttribute, and Setting tables.
/// </summary>
[ApiController]
public class WalletController : ControllerBase
{
    public const string GiftCardWalletRedemptionKeyGroup = "GiftCardWalletRedemption";
    public const string WalletChargeSessionKeyGroup = "WalletChargeSession";
    private static readonly SemaphoreSlim WalletTxLock = new(1, 1);

    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IRepository<WalletHistory> _walletHistoryRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<GiftCard> _giftCardRepository;
    private readonly IRepository<GiftCardUsageHistory> _giftCardUsageRepository;
    private readonly IRepository<RewardPointsHistory> _rewardPointsRepository;
    private readonly IRepository<CustomerClubLevel> _customerClubLevelRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IConfiguration _configuration;

    private static readonly string[] PersianMonths =
    {
        "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
        "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
    };

    public WalletController(
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IRepository<WalletHistory> walletHistoryRepository,
        IRepository<Order> orderRepository,
        IRepository<GiftCard> giftCardRepository,
        IRepository<GiftCardUsageHistory> giftCardUsageRepository,
        IRepository<RewardPointsHistory> rewardPointsRepository,
        IRepository<CustomerClubLevel> customerClubLevelRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<Setting> settingRepository,
        IConfiguration configuration)
    {
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _walletHistoryRepository = walletHistoryRepository;
        _orderRepository = orderRepository;
        _giftCardRepository = giftCardRepository;
        _giftCardUsageRepository = giftCardUsageRepository;
        _rewardPointsRepository = rewardPointsRepository;
        _customerClubLevelRepository = customerClubLevelRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _settingRepository = settingRepository;
        _configuration = configuration;
    }

    private async Task<Customer?> ResolveAuthenticatedCustomerAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return null;

        var customer = await _customerRepository.GetByIdAsync(customerId.Value, includeDeleted: false);
        if (customer == null || customer.Deleted || !customer.Active)
            return null;

        return customer;
    }

    private async Task<bool> IsAdminCustomerAsync(Customer customer)
    {
        var adminRoles = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Administrators" && r.Active)))
            .Select(r => r.Id)
            .ToHashSet();

        if (adminRoles.Count == 0)
            return false;

        var mappings = await _customerRoleMappingRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id));

        return mappings.Any(m => adminRoles.Contains(m.CustomerRoleId));
    }

    private static string ToPersianDigits(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '0' && chars[i] <= '9')
                chars[i] = (char)('۰' + (chars[i] - '0'));
        }
        return new string(chars);
    }

    private static string FormatPersianDateTime(DateTime utcDate)
    {
        try
        {
            var tehran = utcDate.AddMinutes(210);
            var pc = new PersianCalendar();
            var year = pc.GetYear(tehran);
            var month = pc.GetMonth(tehran);
            var day = pc.GetDayOfMonth(tehran);
            var monthName = month >= 1 && month <= 12 ? PersianMonths[month - 1] : string.Empty;
            var raw = $"{tehran:HH:mm} / {day} {monthName} {year}";
            return ToPersianDigits(raw);
        }
        catch
        {
            return utcDate.ToString("yyyy-MM-dd HH:mm");
        }
    }

    private static string FormatPersianDate(DateTime utcDate)
    {
        try
        {
            var tehran = utcDate.AddMinutes(210);
            var pc = new PersianCalendar();
            var year = pc.GetYear(tehran);
            var month = pc.GetMonth(tehran);
            var day = pc.GetDayOfMonth(tehran);
            var monthName = month >= 1 && month <= 12 ? PersianMonths[month - 1] : string.Empty;
            return ToPersianDigits($"{day} {monthName} {year}");
        }
        catch
        {
            return utcDate.ToString("yyyy-MM-dd");
        }
    }

    private static (string Type, string Label) ClassifyTransaction(WalletHistory h)
    {
        if (h.TransactionType == WalletTransactionType.OrderReturn ||
            h.TransactionType == WalletTransactionType.OrderCancel ||
            h.TransactionType == WalletTransactionType.OrderItemCancel ||
            h.TransactionType == WalletTransactionType.OrderItemReturn)
        {
            return ("refund", "بازگشت وجه به کیف پول");
        }

        if (h.Amount < 0m || h.TransactionType == WalletTransactionType.OrderPayment || h.TransactionType == WalletTransactionType.Checkout)
        {
            return ("debit", "پرداخت از کیف پول");
        }

        if (h.TransactionType == WalletTransactionType.ManualWalletCharge)
            return ("credit", "افزایش اعتبار توسط مدیر");

        return ("credit", "افزایش اعتبار");
    }

    private async Task<decimal> GetWalletBalanceAsync(int customerId)
    {
        var rows = (await _walletHistoryRepository.GetAllAsync(
            q => q.Where(w => w.CustomerId == customerId)))
            .OrderByDescending(w => w.CreatedOnUtc)
            .ThenByDescending(w => w.Id)
            .ToList();

        return rows.FirstOrDefault()?.Balance ?? 0m;
    }

    #region Wallet Endpoints

    [HttpGet("/api/wallet")]
    public async Task<IActionResult> GetWallet()
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        var rows = (await _walletHistoryRepository.GetAllAsync(
            q => q.Where(w => w.CustomerId == customer.Id)))
            .OrderByDescending(w => w.CreatedOnUtc)
            .ThenByDescending(w => w.Id)
            .ToList();

        var balance = rows.FirstOrDefault()?.Balance ?? 0m;
        var orderIds = rows.Where(r => r.OrderId.HasValue && r.OrderId.Value > 0)
            .Select(r => r.OrderId!.Value)
            .Distinct()
            .ToList();

        var orderMap = orderIds.Count > 0
            ? (await _orderRepository.GetAllAsync(q => q.Where(o => orderIds.Contains(o.Id))))
                .ToDictionary(o => o.Id, o => o.CustomOrderNumber)
            : new Dictionary<int, string>();

        var transactions = rows.Select(r =>
        {
            var (type, label) = ClassifyTransaction(r);
            var orderNumber = r.OrderId.HasValue && orderMap.TryGetValue(r.OrderId.Value, out var num) ? num : null;
            return new
            {
                id = r.Id,
                type,
                transactionTypeId = r.TransactionTypeId,
                label,
                amount = Math.Abs(r.Amount),
                signedAmount = r.Amount,
                balance = r.Balance,
                orderId = r.OrderId,
                orderNumber,
                description = !string.IsNullOrWhiteSpace(r.Description)
                    ? r.Description
                    : (orderNumber != null ? $"شماره سفارش {orderNumber}" : "پرداخت آنلاین"),
                dateTime = FormatPersianDateTime(r.CreatedOnUtc),
                createdOnUtc = r.CreatedOnUtc
            };
        }).ToList();

        return Ok(new
        {
            balance,
            totalCredits = rows.Where(r => r.Amount > 0m).Sum(r => r.Amount),
            totalDebits = rows.Where(r => r.Amount < 0m).Sum(r => Math.Abs(r.Amount)),
            transactions
        });
    }

    public sealed class ChargeWalletApiRequest
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }

    private sealed class WalletChargeSessionPayload
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = string.Empty;
        [JsonProperty("customerId")]
        public int CustomerId { get; set; }
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [JsonProperty("status")]
        public string Status { get; set; } = "pending";
        [JsonProperty("transactionCode")]
        public string? TransactionCode { get; set; }
        [JsonProperty("createdOnUtc")]
        public DateTime CreatedOnUtc { get; set; }
        [JsonProperty("settledOnUtc")]
        public DateTime? SettledOnUtc { get; set; }
    }

    public sealed class VerifyWalletChargeRequest
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = string.Empty;
        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;
        [JsonProperty("status")]
        public string Status { get; set; } = "success";
    }

    [HttpPost("/api/wallet/charge")]
    public async Task<IActionResult> ChargeWallet([FromBody] ChargeWalletApiRequest request)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        if (request == null || request.Amount < 10_000m)
            return BadRequest(new { message = "حداقل مبلغ شارژ کیف پول ۱۰,۰۰۰ تومان است." });

        if (request.Amount > 500_000_000m)
            return BadRequest(new { message = "حداکثر مبلغ هر تراکنش شارژ ۵۰۰,۰۰۰,۰۰۰ تومان است." });

        // NEVER directly credit WalletHistory without a verified gateway payment!
        // Create a signed pending payment session and redirect to the payment gateway / sandbox flow.
        var sessionId = $"WCH-{Guid.NewGuid():N}"[..20].ToUpperInvariant();
        var token = AuthTokenHelper.SignPurposeToken("wallet-charge", $"{sessionId}:{customer.Id}:{request.Amount:0}", _configuration);
        var now = DateTime.UtcNow;
        var desc = string.IsNullOrWhiteSpace(request.Description)
            ? "شارژ آنلاین کیف پول"
            : request.Description.Trim();

        var session = new WalletChargeSessionPayload
        {
            SessionId = sessionId,
            CustomerId = customer.Id,
            Amount = request.Amount,
            Description = desc,
            Status = "pending",
            CreatedOnUtc = now
        };

        await _genericAttributeRepository.InsertAsync(new GenericAttribute
        {
            EntityId = customer.Id,
            KeyGroup = WalletChargeSessionKeyGroup,
            Key = sessionId,
            Value = JsonConvert.SerializeObject(session),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        }, publishEvent: false);

        var paymentRedirectUrl = $"/payment/sandbox?type=wallet&sessionId={Uri.EscapeDataString(sessionId)}&token={Uri.EscapeDataString(token)}";

        return Ok(new
        {
            ok = true,
            requiresGatewayRedirect = true,
            sessionId,
            token,
            amount = request.Amount,
            amountInRials = Math.Round(request.Amount * 10m),
            paymentRedirectUrl,
            message = "در حال انتقال به درگاه پرداخت برای تکمیل شارژ کیف پول..."
        });
    }

    [HttpGet("/api/wallet/charge/session/{sessionId}")]
    public async Task<IActionResult> GetWalletChargeSession(string sessionId, [FromQuery] string token)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == WalletChargeSessionKeyGroup && a.Key == sessionId && a.EntityId == customer.Id)))
            .FirstOrDefault();
        if (attr == null)
            return NotFound(new { message = "نشست پرداخت شارژ کیف پول یافت نشد." });

        var session = JsonConvert.DeserializeObject<WalletChargeSessionPayload>(attr.Value ?? string.Empty);
        if (session == null || session.CustomerId != customer.Id)
            return NotFound(new { message = "نشست پرداخت معتبر نیست." });

        if (!AuthTokenHelper.VerifyPurposeToken("wallet-charge", $"{session.SessionId}:{customer.Id}:{session.Amount:0}", token, _configuration))
            return BadRequest(new { message = "توکن امنیتی پرداخت نامعتبر است." });

        return Ok(new
        {
            sessionId = session.SessionId,
            amount = session.Amount,
            amountInRials = Math.Round(session.Amount * 10m),
            currency = "IRR",
            description = session.Description,
            status = session.Status,
            isPaid = string.Equals(session.Status, "paid", StringComparison.OrdinalIgnoreCase),
            transactionCode = session.TransactionCode,
            customerName = $"{customer.Firstname} {customer.Lastname}".Trim(),
            customerPhone = customer.Phone ?? string.Empty
        });
    }

    [HttpPost("/api/wallet/charge/verify")]
    public async Task<IActionResult> VerifyWalletCharge([FromBody] VerifyWalletChargeRequest request)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        if (request == null || string.IsNullOrWhiteSpace(request.SessionId) || string.IsNullOrWhiteSpace(request.Token))
            return BadRequest(new { message = "اطلاعات تایید شارژ کیف پول ناقص است." });

        // Ensure sandbox verification is only permitted when at least one active sandbox gateway exists (or in Development)
        var pmSetting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SharedKernel.Settings.Payment.PaymentMethodConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();
        var pmList = SharedKernel.Settings.Payment.PaymentMethodConfig.DeserializeOrDefault(pmSetting?.Value);
        var hasSandboxGateway = pmList.Any(m => m.IsActive && m.Category == "online_gateway" && m.IsSandbox);
        var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        if (!hasSandboxGateway && !envName.Equals("Development", StringComparison.OrdinalIgnoreCase))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "تایید آزمایشی درگاه در حالت عملیاتی مجاز نیست." });

        await WalletTxLock.WaitAsync();
        try
        {
            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.KeyGroup == WalletChargeSessionKeyGroup && a.Key == request.SessionId.Trim() && a.EntityId == customer.Id)))
                .FirstOrDefault();
            if (attr == null)
                return NotFound(new { message = "نشست شارژ کیف پول یافت نشد." });

            var session = JsonConvert.DeserializeObject<WalletChargeSessionPayload>(attr.Value ?? string.Empty);
            if (session == null || session.CustomerId != customer.Id)
                return NotFound(new { message = "نشست شارژ کیف پول معتبر نیست." });

            if (!AuthTokenHelper.VerifyPurposeToken("wallet-charge", $"{session.SessionId}:{customer.Id}:{session.Amount:0}", request.Token.Trim(), _configuration))
                return BadRequest(new { message = "توکن امنیتی پرداخت نامعتبر است." });

            var isSuccess = string.Equals(request.Status, "success", StringComparison.OrdinalIgnoreCase);
            if (!isSuccess)
            {
                session.Status = "failed";
                attr.Value = JsonConvert.SerializeObject(session);
                attr.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
                await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);
                return Ok(new { success = false, message = "تراکنش شارژ کیف پول لغو یا ناموفق شد." });
            }

            if (string.Equals(session.Status, "paid", StringComparison.OrdinalIgnoreCase))
            {
                var bal = await GetWalletBalanceAsync(customer.Id);
                return Ok(new
                {
                    success = true,
                    balance = bal,
                    chargedAmount = session.Amount,
                    transactionCode = session.TransactionCode,
                    message = "این تراکنش قبلاً ثبت و تسویه شده است."
                });
            }

            var currentBalance = await GetWalletBalanceAsync(customer.Id);
            var nextBalance = currentBalance + session.Amount;
            var now = DateTime.UtcNow;
            var txCode = $"WPG-{System.Security.Cryptography.RandomNumberGenerator.GetInt32(10000000, 99999999)}";

            var entry = new WalletHistory
            {
                StoreId = 1,
                CustomerId = customer.Id,
                TransactionTypeId = (int)WalletTransactionType.WalletCharge,
                Amount = session.Amount,
                Balance = nextBalance,
                Description = $"{session.Description} ({txCode})",
                AdminComment = $"Verified Gateway Session {session.SessionId}",
                CreatedOnUtc = now
            };
            await _walletHistoryRepository.InsertAsync(entry, publishEvent: false);

            session.Status = "paid";
            session.TransactionCode = txCode;
            session.SettledOnUtc = now;
            attr.Value = JsonConvert.SerializeObject(session);
            attr.CreatedOrUpdatedDateUtc = now;
            await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

            return Ok(new
            {
                success = true,
                balance = nextBalance,
                chargedAmount = session.Amount,
                transactionCode = txCode,
                message = $"کیف پول شما به مبلغ {session.Amount:N0} تومان با موفقیت شارژ شد."
            });
        }
        finally
        {
            WalletTxLock.Release();
        }
    }

    #endregion

    #region Gift Card Endpoints

    private sealed class GiftCardClaimPayload
    {
        [JsonProperty("giftCardId")]
        public int GiftCardId { get; set; }

        [JsonProperty("customerId")]
        public int CustomerId { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;

        [JsonProperty("redeemedAmount")]
        public decimal RedeemedAmount { get; set; }

        [JsonProperty("redeemedOnUtc")]
        public DateTime RedeemedOnUtc { get; set; }
    }

    [HttpGet("/api/wallet/giftcards")]
    public async Task<IActionResult> GetMyGiftCards()
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        var claimsRaw = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == GiftCardWalletRedemptionKeyGroup)))
            .ToList();

        var allClaims = claimsRaw
            .Select(a =>
            {
                try { return JsonConvert.DeserializeObject<GiftCardClaimPayload>(a.Value); }
                catch { return null; }
            })
            .Where(c => c != null)
            .Cast<GiftCardClaimPayload>()
            .ToList();

        var myClaimedCardIds = allClaims
            .Where(c => c.CustomerId == customer.Id)
            .Select(c => c.GiftCardId)
            .ToHashSet();

        var redeemedByCard = allClaims
            .GroupBy(c => c.GiftCardId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.RedeemedAmount));

        // Only return gift cards explicitly owned by or claimed by this customer (never match by unverified RecipientEmail!)
        var allCards = (await _giftCardRepository.GetAllAsync(q => q)).ToList();

        var myCards = allCards
            .Where(g =>
                g.CustomerId == customer.Id ||
                myClaimedCardIds.Contains(g.Id))
            .OrderByDescending(g => g.Id)
            .ToList();

        var cardIds = myCards.Select(g => g.Id).ToList();
        var usagesByCard = cardIds.Count > 0
            ? (await _giftCardUsageRepository.GetAllAsync(q => q.Where(u => cardIds.Contains(u.GiftCardId))))
                .GroupBy(u => u.GiftCardId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.UsedValue))
            : new Dictionary<int, decimal>();

        var now = DateTime.UtcNow;
        var dtos = myCards.Select(g =>
        {
            var orderUsed = usagesByCard.TryGetValue(g.Id, out var uVal) ? uVal : 0m;
            var walletUsed = redeemedByCard.TryGetValue(g.Id, out var wVal) ? wVal : 0m;
            var remaining = Math.Max(0m, g.Amount - orderUsed - walletUsed);
            var expiryUtc = g.RemainingDays > 0 ? g.CreatedOnUtc.AddDays(g.RemainingDays) : (DateTime?)null;
            var isExpired = expiryUtc.HasValue && expiryUtc.Value < now;

            var status = remaining <= 0m || walletUsed > 0m
                ? "used"
                : isExpired || !g.IsGiftCardActivated
                    ? "expired"
                    : "valid";

            return new
            {
                id = g.Id,
                code = g.GiftCardCouponCode,
                name = string.IsNullOrWhiteSpace(g.Name) ? "کارت هدیه دای‌تک" : g.Name,
                amount = g.Amount,
                remainingAmount = remaining,
                status,
                expiryDate = expiryUtc.HasValue ? FormatPersianDate(expiryUtc.Value) : "بدون محدودیت",
                createdOnUtc = g.CreatedOnUtc
            };
        }).ToList();

        return Ok(new { cards = dtos });
    }

    public sealed class RedeemGiftCardRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;
    }

    [HttpPost("/api/wallet/giftcards/redeem")]
    public async Task<IActionResult> RedeemGiftCardToWallet([FromBody] RedeemGiftCardRequest request)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً ابتدا وارد حساب کاربری خود شوید." });

        var code = (request?.Code ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { message = "لطفاً کد کارت هدیه را وارد کنید." });

        await WalletTxLock.WaitAsync();
        try
        {
        var card = (await _giftCardRepository.GetAllAsync(
            q => q.Where(g => g.GiftCardCouponCode != null)))
            .FirstOrDefault(g => string.Equals(g.GiftCardCouponCode?.Trim(), code, StringComparison.OrdinalIgnoreCase));

        if (card == null)
            return BadRequest(new { message = "کد کارت هدیه واردشده معتبر نیست." });

        if (!card.IsGiftCardActivated)
            return BadRequest(new { message = "این کارت هدیه هنوز فعال نشده است." });

        var now = DateTime.UtcNow;
        if (card.RemainingDays > 0 && card.CreatedOnUtc.AddDays(card.RemainingDays) < now)
            return BadRequest(new { message = "مهلت استفاده از این کارت هدیه به پایان رسیده است." });

        var orderUsed = (await _giftCardUsageRepository.GetAllAsync(
            q => q.Where(u => u.GiftCardId == card.Id))).Sum(u => u.UsedValue);

        var priorClaims = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == GiftCardWalletRedemptionKeyGroup && a.EntityId == card.Id))).ToList();

        var walletUsed = priorClaims
            .Select(a =>
            {
                try { return JsonConvert.DeserializeObject<GiftCardClaimPayload>(a.Value)?.RedeemedAmount ?? 0m; }
                catch { return 0m; }
            })
            .Sum();

        var remaining = Math.Max(0m, card.Amount - orderUsed - walletUsed);
        if (remaining <= 0m)
            return BadRequest(new { message = "اعتبار این کارت هدیه قبلاً به‌طور کامل استفاده شده است." });

        // 1. Credit customer's real WalletHistory (visible in Admin -> Customers -> Wallet)
        var currentBalance = await GetWalletBalanceAsync(customer.Id);
        var nextBalance = currentBalance + remaining;
        var walletEntry = new WalletHistory
        {
            StoreId = 1,
            CustomerId = customer.Id,
            TransactionTypeId = (int)WalletTransactionType.WalletCharge,
            Amount = remaining,
            Balance = nextBalance,
            Description = $"شارژ با کارت هدیه {card.GiftCardCouponCode}",
            AdminComment = string.Empty,
            CreatedOnUtc = now
        };
        await _walletHistoryRepository.InsertAsync(walletEntry, publishEvent: false);

        // 2. Record redemption marker in GenericAttribute so card cannot be redeemed twice or re-spent in checkout
        var claimPayload = new GiftCardClaimPayload
        {
            GiftCardId = card.Id,
            CustomerId = customer.Id,
            Code = card.GiftCardCouponCode,
            RedeemedAmount = remaining,
            RedeemedOnUtc = now
        };
        await _genericAttributeRepository.InsertAsync(new GenericAttribute
        {
            EntityId = card.Id,
            KeyGroup = GiftCardWalletRedemptionKeyGroup,
            Key = $"redeem:{customer.Id}:{now.Ticks}",
            Value = JsonConvert.SerializeObject(claimPayload),
            StoreId = 1,
            CreatedOnUtc = now,
            CreatedOrUpdatedDateUtc = now
        }, publishEvent: false);

        // 3. Associate GiftCard to customer if unassigned
        if (!card.CustomerId.HasValue || card.CustomerId.Value == 0)
        {
            card.CustomerId = customer.Id;
            await _giftCardRepository.UpdateAsync(card, publishEvent: false);
        }

        var expiryUtc = card.RemainingDays > 0 ? card.CreatedOnUtc.AddDays(card.RemainingDays) : (DateTime?)null;

        return Ok(new
        {
            ok = true,
            code = card.GiftCardCouponCode,
            amount = remaining,
            walletBalance = nextBalance,
            message = $"مبلغ {remaining:N0} تومان از کارت هدیه به کیف پول شما اضافه شد.",
            card = new
            {
                id = card.Id,
                code = card.GiftCardCouponCode,
                name = string.IsNullOrWhiteSpace(card.Name) ? "کارت هدیه دای‌تک" : card.Name,
                amount = card.Amount,
                remainingAmount = 0m,
                status = "used",
                expiryDate = expiryUtc.HasValue ? FormatPersianDate(expiryUtc.Value) : "بدون محدودیت",
                createdOnUtc = card.CreatedOnUtc
            }
        });
        }
        finally
        {
            WalletTxLock.Release();
        }
    }

    #endregion

    #region Customer Club Endpoint

    private sealed class ClubTierDefinition
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int MinPoints { get; set; }
        public int MaxPoints { get; set; }
        public string Color { get; set; } = "#DD7E4B";
        public string PillBg { get; set; } = "#FFF1EB";
        public string Badge { get; set; } = "/images/profile/tier-bronze.svg";
        public string HeroBadge { get; set; } = "/images/profile/tier-bronze.svg";
        public string Column { get; set; } = "right";
        public List<string> Perks { get; set; } = new();
    }

    private static List<ClubTierDefinition> DefaultClubTiers() => new()
    {
        new ClubTierDefinition
        {
            Id = "bronze", Name = "سطح برنزی", MinPoints = 0, MaxPoints = 49,
            Color = "#DD7E4B", PillBg = "#FFF1EB",
            Badge = "/images/profile/tier-bronze.svg", HeroBadge = "/images/profile/tier-bronze.svg",
            Column = "right",
            Perks = new() { "ارسال رایگان برای خریدهای بالای ۵ میلیون تومان", "۱٪ تخفیف روی خریدهای بعدی", "دریافت کد تخفیف تولد به ارزش ۱۰۰ هزار تومان" }
        },
        new ClubTierDefinition
        {
            Id = "silver", Name = "سطح نقره‌ای", MinPoints = 50, MaxPoints = 249,
            Color = "#6F7285", PillBg = "#F1F1FB",
            Badge = "/images/profile/tier-silver.svg", HeroBadge = "/images/profile/tier-silver.svg",
            Column = "right",
            Perks = new() { "ارسال رایگان برای خریدهای بالای ۳ میلیون تومان", "۳٪ تخفیف روی خریدهای بعدی", "اولویت در پشتیبانی و خدمات پس از فروش" }
        },
        new ClubTierDefinition
        {
            Id = "gold", Name = "سطح طلایی", MinPoints = 250, MaxPoints = 999,
            Color = "#EE9A00", PillBg = "#FFF8E1",
            Badge = "/images/profile/tier-gold.svg", HeroBadge = "/images/profile/tier-gold.svg",
            Column = "right",
            Perks = new() { "ارسال رایگان برای تمام سفارش‌ها", "۵٪ تخفیف ویژه روی محصولات منتخب", "دسترسی زودتر به جشنواره‌ها و تخفیف‌های شگفت‌انگیز" }
        },
        new ClubTierDefinition
        {
            Id = "platinum", Name = "سطح پلاتینیوم", MinPoints = 1000, MaxPoints = 4999,
            Color = "#3B82F6", PillBg = "#EFF6FF",
            Badge = "/images/profile/tier-platinum.svg", HeroBadge = "/images/profile/tier-platinum.svg",
            Column = "left",
            Perks = new() { "ارسال اکسپرس رایگان در تهران و پست پیشتاز رایگان سراسر کشور", "۷٪ تخفیف دائمی در سبد خرید", "مشاوره تخصصی رایگان و گارانتی تعویض سریع" }
        },
        new ClubTierDefinition
        {
            Id = "diamond", Name = "سطح الماس", MinPoints = 5000, MaxPoints = int.MaxValue,
            Color = "#8B5CF6", PillBg = "#F5F3FF",
            Badge = "/images/profile/tier-diamond.svg", HeroBadge = "/images/profile/tier-diamond.svg",
            Column = "left",
            Perks = new() { "پشتیبانی VIP اختصاصی و نصب رایگان تجهیزات", "۱۰٪ تخفیف پلکانی روی تمامی خریدها", "هدیه ویژه سالگرد عضویت و دعوت به رویدادهای دای‌تک" }
        }
    };

    [HttpGet("/api/profile/club")]
    public async Task<IActionResult> GetCustomerClub()
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        var points = 0;
        var pointsHistory = new List<object>();

        if (customer != null)
        {
            var rph = (await _rewardPointsRepository.GetAllAsync(
                q => q.Where(r => r.CustomerId == customer.Id)))
                .OrderByDescending(r => r.Id)
                .ToList();

            points = Math.Max(0, rph.FirstOrDefault()?.PointsBalance ?? rph.Sum(x => x.Points));
            pointsHistory = rph.Take(15).Select(r => (object)new
            {
                id = r.Id,
                points = r.Points,
                pointsBalance = r.PointsBalance,
                message = string.IsNullOrWhiteSpace(r.Message) ? "تراکنش امتیاز باشگاه مشتریان" : r.Message,
                dateTime = FormatPersianDateTime(r.CreatedOnUtc),
                createdOnUtc = r.CreatedOnUtc
            }).ToList();
        }

        // Merge live Admin CustomerClubLevel thresholds when configured in Admin -> CustomerClub -> Configure
        var defaults = DefaultClubTiers();
        var adminLevels = (await _customerClubLevelRepository.GetAllAsync(
            q => q.Where(l => !l.Deleted),
            includeDeleted: false))
            .OrderBy(l => l.PointsFrom)
            .ToList();

        List<ClubTierDefinition> tiers;
        if (adminLevels.Count > 0)
        {
            tiers = new List<ClubTierDefinition>();
            for (int i = 0; i < adminLevels.Count; i++)
            {
                var lvl = adminLevels[i];
                var template = defaults[Math.Min(i, defaults.Count - 1)];
                tiers.Add(new ClubTierDefinition
                {
                    Id = !string.IsNullOrWhiteSpace(lvl.SystemName) ? lvl.SystemName.ToLowerInvariant() : template.Id,
                    Name = !string.IsNullOrWhiteSpace(lvl.Name) ? lvl.Name.Trim() : template.Name,
                    MinPoints = Math.Max(0, lvl.PointsFrom),
                    MaxPoints = lvl.PointsTo > 0 ? lvl.PointsTo : int.MaxValue,
                    Color = template.Color,
                    PillBg = template.PillBg,
                    Badge = template.Badge,
                    HeroBadge = template.HeroBadge,
                    Column = i < 3 ? "right" : "left",
                    Perks = template.Perks
                });
            }
        }
        else
        {
            tiers = defaults;
        }

        var currentIdx = 0;
        for (int i = 0; i < tiers.Count; i++)
        {
            if (points >= tiers[i].MinPoints)
                currentIdx = i;
        }

        var currentTier = tiers[currentIdx];
        var nextTier = currentIdx + 1 < tiers.Count ? tiers[currentIdx + 1] : null;
        var floorPoints = currentTier.MinPoints;
        var targetPoints = nextTier?.MinPoints ?? currentTier.MinPoints;
        var remaining = nextTier != null ? Math.Max(0, targetPoints - points) : 0;
        var span = nextTier != null ? Math.Max(1, targetPoints - floorPoints) : 1;
        var progressPercent = nextTier != null
            ? Math.Clamp((int)Math.Round((double)(points - floorPoints) / span * 100.0), 0, 100)
            : 100;

        return Ok(new
        {
            points,
            floorPoints,
            targetPoints,
            remaining,
            progressPercent,
            source = adminLevels.Count > 0 ? "admin_levels" : "default_tiers",
            currentTier = new
            {
                id = currentTier.Id,
                name = currentTier.Name,
                minPoints = currentTier.MinPoints,
                color = currentTier.Color,
                pillBg = currentTier.PillBg,
                badge = currentTier.Badge,
                heroBadge = currentTier.HeroBadge
            },
            nextTier = nextTier == null ? null : new
            {
                id = nextTier.Id,
                name = nextTier.Name,
                minPoints = nextTier.MinPoints,
                color = nextTier.Color,
                badge = nextTier.Badge
            },
            tiers = tiers.Select(t => new
            {
                id = t.Id,
                name = t.Name,
                minPoints = t.MinPoints,
                color = t.Color,
                pillBg = t.PillBg,
                badge = t.Badge,
                heroBadge = t.HeroBadge,
                column = t.Column,
                perks = t.Perks
            }),
            history = pointsHistory
        });
    }

    #endregion

    #region Admin JWT Endpoints for Product Dissatisfaction & Search/Offers Config

    [HttpGet("/api/admin/product-feedback")]
    public async Task<IActionResult> GetProductFeedbackAdmin()
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "احراز هویت الزامی است." });
        if (!await IsAdminCustomerAsync(customer))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی مدیر لازم است." });

        var attrs = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductDissatisfaction")))
            .OrderByDescending(a => a.Id)
            .ToList();

        var items = attrs.Select(a =>
        {
            dynamic? parsed = null;
            try { parsed = JsonConvert.DeserializeObject<dynamic>(a.Value); } catch { }
            return new
            {
                id = a.Id,
                productId = a.EntityId,
                productTitle = (string?)(parsed?.productTitle) ?? string.Empty,
                author = (string?)(parsed?.author) ?? "کاربر دای‌تک",
                reason = (string?)(parsed?.reason) ?? a.Value,
                reviewed = (bool?)(parsed?.reviewed) ?? false,
                createdOnUtc = a.CreatedOnUtc
            };
        }).ToList();

        return Ok(new { total = items.Count, items });
    }

    [HttpDelete("/api/admin/product-feedback/{id:int}")]
    public async Task<IActionResult> DeleteProductFeedbackAdmin(int id)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "احراز هویت الزامی است." });
        if (!await IsAdminCustomerAsync(customer))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی مدیر لازم است." });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id && a.KeyGroup == "ProductDissatisfaction"))).FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "گزارش یافت نشد." });

        await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
        return Ok(new { ok = true, deletedId = id });
    }

    [HttpGet("/api/admin/search-offers-config")]
    public async Task<IActionResult> GetSearchOffersConfigAdmin()
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "احراز هویت الزامی است." });
        if (!await IsAdminCustomerAsync(customer))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی مدیر لازم است." });

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SearchAndOffersConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return Ok(SearchAndOffersConfig.DeserializeOrDefault(existing?.Value));
    }

    [HttpPut("/api/admin/search-offers-config")]
    public async Task<IActionResult> UpdateSearchOffersConfigAdmin([FromBody] SearchAndOffersConfig? request)
    {
        var customer = await ResolveAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "احراز هویت الزامی است." });
        if (!await IsAdminCustomerAsync(customer))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی مدیر لازم است." });
        if (request == null)
            return BadRequest(new { message = "تنظیمات ارسال نشده است." });

        var sanitized = SearchAndOffersConfig.DeserializeOrDefault(SearchAndOffersConfig.Serialize(request));
        var json = SearchAndOffersConfig.Serialize(sanitized);

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SearchAndOffersConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = SearchAndOffersConfig.SettingKey,
                Value = json,
                StoreId = 0
            }, publishEvent: false);
        }
        else
        {
            existing.Value = json;
            await _settingRepository.UpdateAsync(existing, publishEvent: false);
        }

        return Ok(sanitized);
    }

    #endregion
}
