using API.Security;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Payment;
using System.Text;
using System.Xml.Linq;

namespace API.Controllers;

[ApiController]
public class CheckoutController : ControllerBase
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Address> _addressRepository;
    private readonly IRepository<CustomerAddressMapping> _customerAddressRepository;
    private readonly IRepository<ShoppingCartItem> _cartRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ProductPicture> _productPictureRepository;
    private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
    private readonly IRepository<ProductAttributeCombination> _productAttributeCombinationRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<Discount> _discountRepository;
    private readonly IRepository<GiftCard> _giftCardRepository;
    private readonly IRepository<GiftCardUsageHistory> _giftCardUsageRepository;
    private readonly IRepository<RewardPointsHistory> _rewardPointsRepository;
    private readonly IRepository<CrossSellProduct> _crossSellRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IConfiguration _configuration;

    private static readonly List<ShippingMethodOption> ShippingMethods = new()
    {
        new ShippingMethodOption("post", "ارسال با پست پیشتاز", "تحویل ۲ تا ۴ روز کاری در سراسر کشور", 100000m),
        new ShippingMethodOption("tipax", "ارسال با تیپاکس", "پرداخت هزینه ارسال هنگام تحویل (پس‌کرایه)", 0m),
        new ShippingMethodOption("express", "اکسپرس ویژه تهران", "تحویل فوری همان‌روز با پیک اختصاصی دای‌تک", 200000m),
        new ShippingMethodOption("pickup", "تحویل حضوری از فروشگاه دای‌تک", "رایگان — مراجعه حضوری با کد سفارش", 0m),
    };

    public CheckoutController(
        IRepository<Customer> customerRepository,
        IRepository<Address> addressRepository,
        IRepository<CustomerAddressMapping> customerAddressRepository,
        IRepository<ShoppingCartItem> cartRepository,
        IRepository<Product> productRepository,
        IRepository<ProductPicture> productPictureRepository,
        IRepository<ProductAttributeValue> productAttributeValueRepository,
        IRepository<ProductAttributeCombination> productAttributeCombinationRepository,
        IRepository<Order> orderRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<Discount> discountRepository,
        IRepository<GiftCard> giftCardRepository,
        IRepository<GiftCardUsageHistory> giftCardUsageRepository,
        IRepository<RewardPointsHistory> rewardPointsRepository,
        IRepository<CrossSellProduct> crossSellRepository,
        IRepository<Setting> settingRepository,
        IConfiguration configuration)
    {
        _customerRepository = customerRepository;
        _addressRepository = addressRepository;
        _customerAddressRepository = customerAddressRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _productPictureRepository = productPictureRepository;
        _productAttributeValueRepository = productAttributeValueRepository;
        _productAttributeCombinationRepository = productAttributeCombinationRepository;
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _discountRepository = discountRepository;
        _giftCardRepository = giftCardRepository;
        _giftCardUsageRepository = giftCardUsageRepository;
        _rewardPointsRepository = rewardPointsRepository;
        _crossSellRepository = crossSellRepository;
        _settingRepository = settingRepository;
        _configuration = configuration;
    }

    private async Task<List<PaymentMethodConfig>> LoadConfiguredPaymentMethodsAsync()
    {
        var allSettings = await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false);
        var existing = allSettings.FirstOrDefault();
        return PaymentMethodConfig.DeserializeOrDefault(existing?.Value)
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Title)
            .ToList();
    }

    [HttpGet("/api/checkout/payment-methods")]
    public async Task<IActionResult> GetPaymentMethods()
    {
        var configured = await LoadConfiguredPaymentMethodsAsync();
        var active = configured
            .Where(m => m.IsActive)
            .Select(m => new
            {
                id = m.Id,
                systemName = m.SystemName,
                title = m.Title,
                description = m.Description,
                category = m.Category,
                providerType = m.ProviderType,
                isSandbox = m.IsSandbox,
                isDefault = m.IsDefault,
                displayOrder = m.DisplayOrder,
                additionalFee = m.AdditionalFee,
                minOrderAmount = m.MinOrderAmount,
                maxOrderAmount = m.MaxOrderAmount,
                iconKey = m.IconKey
            })
            .ToList();

        return Ok(new { paymentMethods = active });
    }

    private async Task<Customer> ResolveCustomerAsync()
    {
        var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (authCustomerId.HasValue)
        {
            var authCustomer = await _customerRepository.GetByIdAsync(authCustomerId.Value, includeDeleted: false);
            if (authCustomer != null && authCustomer.Active && !authCustomer.Deleted)
                return authCustomer;
        }

        var rawGuid = Request.Headers["X-Guest-Id"].FirstOrDefault();
        if (!Guid.TryParse(rawGuid, out var guestGuid))
            guestGuid = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var existing = (await _customerRepository.GetAllAsync(
            q => q.Where(c => c.CustomerGuid == guestGuid && !c.Deleted),
            includeDeleted: false)).FirstOrDefault();

        if (existing != null)
            return existing;

        var now = DateTime.UtcNow;
        var guest = new Customer
        {
            CustomerGuid = guestGuid,
            Active = true,
            CreatedOnUtc = now,
            LastActivityDateUtc = now,
            Email = string.Empty,
            Username = string.Empty,
            SystemName = string.Empty
        };
        await _customerRepository.InsertAsync(guest, publishEvent: false);
        return guest;
    }

    #region Addresses

    [HttpGet("/api/addresses")]
    public async Task<IActionResult> GetAddresses()
    {
        var customer = await ResolveCustomerAsync();
        var mappings = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id))).ToList();

        var addressIds = mappings.Select(m => m.AddressId).Distinct().ToList();
        if (addressIds.Count == 0)
            return Ok(new { addresses = Array.Empty<object>() });

        var addresses = (await _addressRepository.GetAllAsync(
            q => q.Where(a => addressIds.Contains(a.Id)))).OrderByDescending(a => a.Id).ToList();

        return Ok(new
        {
            addresses = addresses.Select(MapAddressDto)
        });
    }

    [HttpPost("/api/addresses")]
    public async Task<IActionResult> CreateAddress([FromBody] CreateAddressRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات آدرس ارسال نشده است." });

        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();
        var phone = ToAsciiDigits(request.PhoneNumber ?? string.Empty).Trim();
        var city = (request.City ?? string.Empty).Trim();
        var address1 = (request.Address1 ?? string.Empty).Trim();
        var zip = ToAsciiDigits(request.ZipPostalCode ?? string.Empty).Trim();

        var buyerType = string.Equals(request.BuyerType?.Trim(), "legal", StringComparison.OrdinalIgnoreCase)
            ? "legal"
            : "individual";
        var company = (request.Company ?? string.Empty).Trim();
        var economicCode = ToAsciiDigits(request.EconomicCode ?? string.Empty).Trim();
        var companyNationalId = ToAsciiDigits(request.CompanyNationalId ?? string.Empty).Trim();
        var registrationNumber = ToAsciiDigits(request.RegistrationNumber ?? string.Empty).Trim();
        var landlinePhone = ToAsciiDigits(request.LandlinePhone ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address1))
            return BadRequest(new { message = "نام گیرنده، شماره تماس و نشانی پستی الزامی است." });

        if (buyerType == "legal" && string.IsNullOrWhiteSpace(company))
            return BadRequest(new { message = "برای خریدار حقوقی، وارد کردن نام شرکت یا سازمان الزامی است." });

        var address2 = BuildAddress2(request.Address2, request.Plaque, request.Unit);
        var customAttrs = SerializeBuyerMetadata(buyerType, economicCode, companyNationalId, registrationNumber);

        var customer = await ResolveCustomerAsync();
        var addr = new Address
        {
            FirstName = firstName,
            LastName = lastName,
            Email = (request.Email ?? customer.Email ?? string.Empty).Trim(),
            PhoneNumber = phone,
            LandlinePhone = landlinePhone,
            City = string.IsNullOrWhiteSpace(city) ? "تهران" : city,
            County = (request.Province ?? string.Empty).Trim(),
            Address1 = address1,
            Address2 = address2,
            ZipPostalCode = zip,
            Company = buyerType == "legal" ? company : string.Empty,
            NationalCode = ToAsciiDigits(request.NationalCode ?? string.Empty).Trim(),
            CustomAttributes = customAttrs,
            CreatedOnUtc = DateTime.UtcNow
        };

        await _addressRepository.InsertAsync(addr, publishEvent: false);
        await _customerAddressRepository.InsertAsync(new CustomerAddressMapping
        {
            CustomerId = customer.Id,
            AddressId = addr.Id
        }, publishEvent: false);

        if (!customer.ShippingAddressId.HasValue)
        {
            customer.ShippingAddressId = addr.Id;
            customer.BillingAddressId = addr.Id;
            await _customerRepository.UpdateAsync(customer, publishEvent: false);
        }

        return Ok(new { address = MapAddressDto(addr) });
    }

    [HttpDelete("/api/addresses/{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var customer = await ResolveCustomerAsync();
        var mapping = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == id))).FirstOrDefault();

        if (mapping == null)
            return NotFound(new { message = "آدرس مورد نظر یافت نشد." });

        await _customerAddressRepository.DeleteAsync(mapping, publishEvent: false);

        if (customer.ShippingAddressId == id) customer.ShippingAddressId = null;
        if (customer.BillingAddressId == id) customer.BillingAddressId = null;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);

        return Ok(new { ok = true });
    }

    #endregion

    #region Shipping & Coupon

    [HttpGet("/api/checkout/shipping-methods")]
    public IActionResult GetShippingMethods()
    {
        return Ok(new { methods = ShippingMethods });
    }

    [HttpPost("/api/checkout/validate-coupon")]
    public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request)
    {
        var code = (request?.Code ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { message = "لطفاً کد تخفیف را وارد کنید." });

        var subtotal = request?.Subtotal ?? 0m;
        var (discount, amount, error) = await EvaluateCouponAsync(code, subtotal);
        if (discount == null)
            return BadRequest(new { message = error });

        return Ok(new
        {
            valid = true,
            code = discount.CouponCode,
            name = discount.Name,
            discountAmount = amount,
            message = $"کد تخفیف «{discount.Name}» با موفقیت اعمال شد."
        });
    }

    private async Task<(Discount? Discount, decimal Amount, string Error)> EvaluateCouponAsync(string code, decimal subtotal)
    {
        var now = DateTime.UtcNow;
        var discount = (await _discountRepository.GetAllAsync(
            q => q.Where(d => d.RequiresCouponCode && d.CouponCode != null)))
            .FirstOrDefault(d => string.Equals(d.CouponCode?.Trim(), code.Trim(), StringComparison.OrdinalIgnoreCase));

        if (discount == null)
            return (null, 0m, "کد تخفیف واردشده معتبر نیست.");

        if (discount.StartDateUtc.HasValue && discount.StartDateUtc.Value > now)
            return (null, 0m, "زمان استفاده از این کد تخفیف هنوز فرا نرسیده است.");

        if (discount.EndDateUtc.HasValue && discount.EndDateUtc.Value < now)
            return (null, 0m, "مهلت استفاده از این کد تخفیف به پایان رسیده است.");

        decimal amount;
        if (discount.UsePercentage)
        {
            amount = Math.Round(subtotal * discount.DiscountPercentage / 100m, 0);
            if (discount.MaximumDiscountAmount.HasValue && discount.MaximumDiscountAmount.Value > 0 && amount > discount.MaximumDiscountAmount.Value)
                amount = discount.MaximumDiscountAmount.Value;
        }
        else
        {
            amount = discount.DiscountAmount;
        }

        if (amount > subtotal)
            amount = subtotal;

        return (discount, Math.Max(0m, amount), string.Empty);
    }

    [HttpPost("/api/checkout/validate-giftcard")]
    public async Task<IActionResult> ValidateGiftCard([FromBody] ValidateCouponRequest request)
    {
        var code = (request?.Code ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { message = "لطفاً کد کارت هدیه را وارد کنید." });

        var subtotal = request?.Subtotal ?? 0m;
        var (giftCard, remaining, applied, error) = await EvaluateGiftCardAsync(code, subtotal);
        if (giftCard == null)
            return BadRequest(new { message = error });

        return Ok(new
        {
            valid = true,
            code = giftCard.GiftCardCouponCode,
            name = giftCard.Name,
            remainingBalance = remaining,
            appliedAmount = applied,
            message = $"کارت هدیه «{giftCard.Name}» به مبلغ {applied:N0} تومان اعمال شد."
        });
    }

    private async Task<(GiftCard? Card, decimal Remaining, decimal Applied, string Error)> EvaluateGiftCardAsync(string code, decimal maxAmount)
    {
        var card = (await _giftCardRepository.GetAllAsync(
            q => q.Where(g => g.GiftCardCouponCode != null)))
            .FirstOrDefault(g => string.Equals(g.GiftCardCouponCode?.Trim(), code.Trim(), StringComparison.OrdinalIgnoreCase));

        if (card == null)
            return (null, 0m, 0m, "کد کارت هدیه واردشده معتبر نیست.");

        if (!card.IsGiftCardActivated)
            return (null, 0m, 0m, "این کارت هدیه هنوز فعال نشده است.");

        var usages = await _giftCardUsageRepository.GetAllAsync(
            q => q.Where(u => u.GiftCardId == card.Id));
        var usedTotal = usages.Sum(u => u.UsedValue);
        var remaining = Math.Max(0m, card.Amount - usedTotal);

        if (remaining <= 0m)
            return (null, 0m, 0m, "اعتبار این کارت هدیه به پایان رسیده است.");

        var applied = maxAmount > 0m ? Math.Min(remaining, maxAmount) : remaining;
        return (card, remaining, applied, string.Empty);
    }

    [HttpGet("/api/checkout/extras")]
    public async Task<IActionResult> GetCheckoutExtras()
    {
        var customer = await ResolveCustomerAsync();

        // 1. Customer Club / Loyalty from RewardPointsHistory + Product.CustomerClubPoint
        var cartItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart)))
            .ToList();
        var cartProductIds = cartItems.Select(i => i.ProductId).Distinct().ToHashSet();

        var allPublished = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted).OrderByDescending(p => p.Id),
            includeDeleted: false)).ToList();
        var productMap = allPublished.ToDictionary(p => p.Id);

        var cartSubtotal = 0m;
        var lineTotals = new List<(int ProductId, decimal LineTotal)>();
        var cartPointsOverride = 0;
        foreach (var ci in cartItems)
        {
            productMap.TryGetValue(ci.ProductId, out var cp);
            var unit = ci.CurrentPrice.HasValue && ci.CurrentPrice.Value > 0
                ? ci.CurrentPrice.Value
                : (cp?.Price ?? 0m);
            var lineTotal = unit * ci.Quantity;
            cartSubtotal += lineTotal;
            lineTotals.Add((ci.ProductId, lineTotal));

            var perUnitPts = cp != null && cp.CustomerClubPoint > 0
                ? cp.CustomerClubPoint
                : (unit > 0 ? Math.Max(5, (int)(unit / 1_000_000m)) : 0);
            cartPointsOverride += perUnitPts * ci.Quantity;
        }

        var (tierName, pointsBalance, tierDiscount, estimatedPoints) = await ComputeLoyaltyAsync(
            customer.Id, cartSubtotal, cartPointsOverride);

        // 5% cross-sell extra discount when cart has 2+ distinct products
        var distinctCount = lineTotals.Select(x => x.ProductId).Distinct().Count();
        var upsellDiscountEligible = distinctCount >= 2;
        var upsellDiscountPercent = 5;
        var upsellExtraDiscount = upsellDiscountEligible
            ? Math.Round(lineTotals.Min(x => x.LineTotal) * 0.05m, 0, MidpointRounding.AwayFromZero)
            : 0m;

        // 2. Cross-Sell Upsells (from Admin CrossSellProduct, fallback to in-stock published products not in cart)
        var inStockPublished = allPublished.Where(p => p.StockQuantity > 0).ToList();

        var crossSellIds = cartProductIds.Count > 0
            ? (await _crossSellRepository.GetAllAsync(
                q => q.Where(c => cartProductIds.Contains(c.ProductId1))))
                .Select(c => c.ProductId2)
                .Where(pid => !cartProductIds.Contains(pid))
                .Distinct()
                .ToList()
            : new List<int>();

        var upsellProducts = inStockPublished.Where(p => crossSellIds.Contains(p.Id)).Take(3).ToList();
        if (upsellProducts.Count < 3)
        {
            foreach (var p in inStockPublished)
            {
                if (upsellProducts.Count >= 3) break;
                if (!cartProductIds.Contains(p.Id) && !upsellProducts.Any(u => u.Id == p.Id))
                    upsellProducts.Add(p);
            }
        }

        var upsells = new List<object>();
        foreach (var p in upsellProducts)
        {
            upsells.Add(new
            {
                id = p.Id,
                title = p.Name,
                price = p.Price,
                discountedPrice = Math.Round(p.Price * 0.95m, 0, MidpointRounding.AwayFromZero),
                extraDiscountPercent = upsellDiscountPercent,
                image = await ResolveProductImageAsync(p)
            });
        }

        // 3. Recommended products carousel
        var recProducts = inStockPublished.Where(p => !cartProductIds.Contains(p.Id)).Take(5).ToList();
        var recommended = new List<object>();
        foreach (var p in recProducts)
        {
            recommended.Add(new
            {
                id = p.Id,
                title = p.Name,
                price = p.Price,
                oldPrice = p.OldPrice > p.Price ? p.OldPrice : (decimal?)null,
                image = await ResolveProductImageAsync(p)
            });
        }

        return Ok(new
        {
            loyalty = new
            {
                tierName,
                pointsBalance,
                estimatedPoints,
                tierDiscount
            },
            upsellDiscountPercent,
            upsellDiscountEligible,
            upsellExtraDiscount,
            upsells,
            recommended
        });
    }

    private async Task<(string TierName, int PointsBalance, decimal TierDiscount, int EstimatedPoints)> ComputeLoyaltyAsync(
        int customerId, decimal subtotal, int? productPointsSum = null)
    {
        var history = (await _rewardPointsRepository.GetAllAsync(
            q => q.Where(r => r.CustomerId == customerId).OrderByDescending(r => r.Id)))
            .ToList();

        var latest = history.FirstOrDefault();
        var pointsBalance = latest?.PointsBalance ?? history.Sum(h => h.Points);
        if (pointsBalance < 0) pointsBalance = 0;

        string tierName;
        decimal tierDiscount;
        if (pointsBalance >= 2000)
        {
            tierName = "سطح طلایی";
            tierDiscount = subtotal >= 1_000_000m ? 300_000m : 0m;
        }
        else if (pointsBalance >= 500)
        {
            tierName = "سطح نقره‌ای";
            tierDiscount = subtotal >= 1_000_000m ? 150_000m : 0m;
        }
        else
        {
            tierName = "سطح برنزی";
            tierDiscount = subtotal >= 1_000_000m ? 50_000m : 0m;
        }

        var estimatedPoints = productPointsSum.HasValue && productPointsSum.Value > 0
            ? productPointsSum.Value
            : (subtotal > 0 ? Math.Max(5, (int)(subtotal / 1_000_000m)) : 0);
        return (tierName, pointsBalance, tierDiscount, estimatedPoints);
    }

    #endregion

    #region Orders (Place Order & History)

    [HttpPost("/api/checkout/orders")]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات سفارش ارسال نشده است." });

        var customer = await ResolveCustomerAsync();
        var cartItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart)))
            .ToList();

        if (cartItems.Count == 0)
            return BadRequest(new { message = "سبد خرید شما خالی است." });

        // 1. Resolve or create ShipTo (Shipping / Recipient Address)
        Address? shippingAddress = null;
        var effectiveShipId = request.ShippingAddressId ?? request.AddressId;
        if (effectiveShipId.HasValue && effectiveShipId.Value > 0)
        {
            var mapping = (await _customerAddressRepository.GetAllAsync(
                q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == effectiveShipId.Value))).FirstOrDefault();
            if (mapping != null)
                shippingAddress = await _addressRepository.GetByIdAsync(mapping.AddressId);
        }

        var shipInput = request.NewShippingAddress ?? request.NewAddress;
        if (shippingAddress == null && shipInput != null)
        {
            if (string.IsNullOrWhiteSpace(shipInput.FirstName) || string.IsNullOrWhiteSpace(shipInput.PhoneNumber) || string.IsNullOrWhiteSpace(shipInput.Address1))
                return BadRequest(new { message = "لطفاً نام تحویل‌گیرنده (Ship To)، شماره تماس و نشانی پستی را کامل وارد کنید." });

            shippingAddress = await InsertCustomerAddressAsync(customer, shipInput);
        }

        if (shippingAddress == null)
            return BadRequest(new { message = "لطفاً آدرس تحویل‌گیرنده (Ship To) را انتخاب یا ثبت کنید." });

        // 2. Resolve or create BillTo (Billing / Invoice Address) independently from ShipTo
        Address? billingAddress = null;
        if (request.BillingSameAsShipping == false)
        {
            if (request.BillingAddressId.HasValue && request.BillingAddressId.Value > 0)
            {
                var bMap = (await _customerAddressRepository.GetAllAsync(
                    q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == request.BillingAddressId.Value))).FirstOrDefault();
                if (bMap != null)
                    billingAddress = await _addressRepository.GetByIdAsync(bMap.AddressId);
            }

            if (billingAddress == null && request.NewBillingAddress != null)
            {
                var ba = request.NewBillingAddress;
                if (string.IsNullOrWhiteSpace(ba.FirstName) || string.IsNullOrWhiteSpace(ba.PhoneNumber) || string.IsNullOrWhiteSpace(ba.Address1))
                    return BadRequest(new { message = "لطفاً نام شخص/شرکت صورت‌حساب (Bill To)، شماره تماس و نشانی را کامل وارد کنید." });

                billingAddress = await InsertCustomerAddressAsync(customer, ba);
            }

            if (billingAddress == null)
                return BadRequest(new { message = "لطفاً آدرس و مشخصات صورت‌حساب (Bill To) را انتخاب یا ثبت کنید." });
        }
        else
        {
            // Billing address same as shipping, unless buyerInfo specifies a different buyer/company for the invoice
            var bi = request.BuyerInfo;
            var buyerDiffersFromRecipient = bi != null && (
                (!string.IsNullOrWhiteSpace(bi.FirstName) && !string.Equals(bi.FirstName.Trim(), shippingAddress.FirstName?.Trim(), StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(bi.LastName) && !string.Equals(bi.LastName.Trim(), shippingAddress.LastName?.Trim(), StringComparison.OrdinalIgnoreCase)) ||
                (request.BuyerType == "legal" && !string.IsNullOrWhiteSpace(bi.Company))
            );

            if (buyerDiffersFromRecipient && bi != null)
            {
                billingAddress = new Address
                {
                    FirstName = !string.IsNullOrWhiteSpace(bi.FirstName) ? bi.FirstName.Trim() : shippingAddress.FirstName,
                    LastName = !string.IsNullOrWhiteSpace(bi.LastName) ? bi.LastName.Trim() : shippingAddress.LastName,
                    Email = !string.IsNullOrWhiteSpace(customer.Email) ? customer.Email : shippingAddress.Email,
                    PhoneNumber = !string.IsNullOrWhiteSpace(customer.Phone) ? customer.Phone : shippingAddress.PhoneNumber,
                    County = shippingAddress.County,
                    City = shippingAddress.City,
                    Address1 = shippingAddress.Address1,
                    Address2 = shippingAddress.Address2,
                    ZipPostalCode = shippingAddress.ZipPostalCode,
                    Company = request.BuyerType == "legal" ? (bi.Company ?? string.Empty).Trim() : string.Empty,
                    NationalCode = ToAsciiDigits(bi.NationalCode ?? customer.NationalCode ?? string.Empty).Trim(),
                    CreatedOnUtc = DateTime.UtcNow
                };
                await _addressRepository.InsertAsync(billingAddress, publishEvent: false);
            }
            else
            {
                billingAddress = shippingAddress;
            }
        }

        // Load products, combinations, and attribute value names for authoritative validation & pricing
        var productIds = cartItems.Select(i => i.ProductId).Distinct().ToList();
        var products = (await _productRepository.GetAllAsync(
            q => q.Where(p => productIds.Contains(p.Id) && !p.Deleted),
            includeDeleted: false)).ToDictionary(p => p.Id);

        var allCombos = (await _productAttributeCombinationRepository.GetAllAsync(
            q => q.Where(c => productIds.Contains(c.ProductId)))).ToList();

        var allAttrValueIds = cartItems
            .SelectMany(i => ExtractAttributeValueIds(i.AttributesXml))
            .Distinct()
            .ToList();
        var attrValuesMap = allAttrValueIds.Count > 0
            ? (await _productAttributeValueRepository.GetAllAsync(
                q => q.Where(v => allAttrValueIds.Contains(v.Id)))).ToDictionary(v => v.Id)
            : new Dictionary<int, ProductAttributeValue>();

        decimal subtotal = 0m;
        decimal productDiscountTotal = 0m;
        var preparedItems = new List<(ShoppingCartItem Cart, Product Product, ProductAttributeCombination? Combo, decimal UnitPrice, decimal OldPrice, string AttrDesc)>();

        foreach (var item in cartItems)
        {
            if (!products.TryGetValue(item.ProductId, out var p) || !p.Published)
                return BadRequest(new { message = "یکی از محصولات سبد خرید دیگر موجود نیست." });

            var valueIds = ExtractAttributeValueIds(item.AttributesXml);
            var matchedCombo = valueIds.Count > 0
                ? allCombos.FirstOrDefault(c => c.ProductId == p.Id && ExtractAttributeValueIds(c.AttributesXml).SequenceEqual(valueIds))
                : null;

            // Authoritative stock check (never expose raw inventory counts in user-facing text)
            if (p.ManageInventoryMethodId == 2 && matchedCombo != null)
            {
                if (!matchedCombo.AllowOutOfStockOrders && matchedCombo.StockQuantity < item.Quantity)
                    return BadRequest(new { message = $"موجودی «{p.Name}» برای رنگ/تنوع انتخابی کافی نیست." });
            }
            else if (p.ManageInventoryMethodId == 1)
            {
                if (p.StockQuantity < item.Quantity)
                    return BadRequest(new { message = $"موجودی «{p.Name}» برای تعداد انتخابی کافی نیست." });
            }

            var unitPrice = item.CurrentPrice.HasValue && item.CurrentPrice.Value > 0
                ? item.CurrentPrice.Value
                : (matchedCombo?.OverriddenPrice.HasValue == true && matchedCombo.OverriddenPrice.Value > 0
                    ? matchedCombo.OverriddenPrice.Value
                    : p.Price);

            var baseOldPrice = matchedCombo?.OldPrice.HasValue == true && matchedCombo.OldPrice.Value > 0
                ? matchedCombo.OldPrice.Value
                : p.OldPrice;
            var oldPrice = baseOldPrice > unitPrice ? baseOldPrice : unitPrice;

            var attrDesc = string.Join(" / ", valueIds
                .Where(id => attrValuesMap.ContainsKey(id))
                .Select(id => attrValuesMap[id].Name)
                .Where(n => !string.IsNullOrWhiteSpace(n)));

            subtotal += unitPrice * item.Quantity;
            productDiscountTotal += (oldPrice - unitPrice) * item.Quantity;
            preparedItems.Add((item, p, matchedCombo, unitPrice, oldPrice, attrDesc));
        }

        // Shipping fee
        var shipOption = ShippingMethods.FirstOrDefault(s =>
            string.Equals(s.Id, request.ShippingMethodId, StringComparison.OrdinalIgnoreCase)) ?? ShippingMethods[0];
        var shippingCost = shipOption.Cost;
        var pickupInStore = shipOption.Id == "pickup";

        // Update customer buyer info if provided in Step 2 (persisted to Customer table -> Admin Panel)
        if (request.BuyerInfo != null)
        {
            if (!string.IsNullOrWhiteSpace(request.BuyerInfo.FirstName))
                customer.Firstname = request.BuyerInfo.FirstName.Trim();
            if (!string.IsNullOrWhiteSpace(request.BuyerInfo.LastName))
                customer.Lastname = request.BuyerInfo.LastName.Trim();
            if (!string.IsNullOrWhiteSpace(request.BuyerInfo.NationalCode))
                customer.NationalCode = ToAsciiDigits(request.BuyerInfo.NationalCode).Trim();
            customer.UseLegalInfo = request.BuyerType == "legal";
            if (request.BuyerType == "legal")
            {
                if (!string.IsNullOrWhiteSpace(request.BuyerInfo.Company))
                    customer.Company = request.BuyerInfo.Company.Trim();
                if (!string.IsNullOrWhiteSpace(request.BuyerInfo.EconomicCode))
                    customer.EconomicCode = ToAsciiDigits(request.BuyerInfo.EconomicCode).Trim();
            }
        }

        // Loyalty / Customer Club tier discount & points (consistent with Product.CustomerClubPoint)
        var orderProductPointsSum = preparedItems.Sum(x =>
            (x.Product.CustomerClubPoint > 0
                ? x.Product.CustomerClubPoint
                : (x.UnitPrice > 0 ? Math.Max(5, (int)(x.UnitPrice / 1_000_000m)) : 0)) * x.Cart.Quantity);
        var (tierName, prevPointsBalance, clubDiscount, earnedPoints) = await ComputeLoyaltyAsync(
            customer.Id, subtotal, orderProductPointsSum);

        // Cross-sell 5% extra discount when ordering 2+ distinct products
        var distinctOrderProducts = preparedItems.Select(x => x.Product.Id).Distinct().Count();
        decimal upsellExtraDiscount = distinctOrderProducts >= 2
            ? Math.Round(preparedItems.Min(x => x.UnitPrice * x.Cart.Quantity) * 0.05m, 0, MidpointRounding.AwayFromZero)
            : 0m;

        // Optional coupon discount
        decimal couponDiscount = 0m;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var (discount, amount, error) = await EvaluateCouponAsync(request.CouponCode, subtotal);
            if (discount == null)
                return BadRequest(new { message = error });
            couponDiscount = amount;
        }

        // Optional Gift Card deduction
        GiftCard? appliedGiftCard = null;
        decimal giftCardApplied = 0m;
        var amountBeforeGiftCard = Math.Max(0m, subtotal + shippingCost - couponDiscount - clubDiscount - upsellExtraDiscount);
        if (!string.IsNullOrWhiteSpace(request.GiftCardCode))
        {
            var (card, _, applied, error) = await EvaluateGiftCardAsync(request.GiftCardCode, amountBeforeGiftCard);
            if (card == null)
                return BadRequest(new { message = error });
            appliedGiftCard = card;
            giftCardApplied = applied;
        }

        var orderTotal = Math.Max(0m, amountBeforeGiftCard - giftCardApplied);

        // Payment method & gateway (resolved dynamically from Admin -> Payment -> Methods)
        var configuredMethods = await LoadConfiguredPaymentMethodsAsync();
        var activeMethods = configuredMethods.Where(m => m.IsActive).ToList();

        var paymentMethod = (request.PaymentMethod ?? "online").Trim().ToLowerInvariant();
        var gateway = (request.PaymentGateway ?? string.Empty).Trim().ToLowerInvariant();

        PaymentMethodConfig? selectedConfig = null;
        if (paymentMethod == "online" || paymentMethod == "online_gateway")
        {
            if (!string.IsNullOrWhiteSpace(gateway))
                selectedConfig = activeMethods.FirstOrDefault(m =>
                    m.Id.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                    m.SystemName.Equals(gateway, StringComparison.OrdinalIgnoreCase));

            selectedConfig ??= activeMethods.FirstOrDefault(m => m.Category == "online_gateway" && m.IsDefault)
                ?? activeMethods.FirstOrDefault(m => m.Category == "online_gateway");
        }
        else
        {
            selectedConfig = activeMethods.FirstOrDefault(m =>
                m.Id.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase) ||
                m.ProviderType.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase) ||
                m.SystemName.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase));
        }

        var paymentAdditionalFee = selectedConfig?.AdditionalFee ?? 0m;
        var orderTotalWithFee = orderTotal + paymentAdditionalFee;

        var isSandboxRedirect = selectedConfig != null &&
            (selectedConfig.ProviderType.Equals("sandbox", StringComparison.OrdinalIgnoreCase) ||
             (selectedConfig.Category == "online_gateway" && selectedConfig.IsSandbox));

        string paymentSystemName;
        int paymentStatusId;
        int orderStatusId;

        if (selectedConfig != null)
        {
            paymentSystemName = selectedConfig.SystemName;
            if (isSandboxRedirect || selectedConfig.Category == "offline")
            {
                paymentStatusId = 10; // Pending (awaits sandbox verify or COD payment)
                orderStatusId = 10;   // Pending
            }
            else
            {
                paymentStatusId = 30; // Paid
                orderStatusId = 20;   // Processing
            }
        }
        else
        {
            (paymentSystemName, paymentStatusId, orderStatusId) = paymentMethod switch
            {
                "cod" => ("Payments.CashOnDelivery", 10, 10),
                "bank_transfer" => ("Payments.BankTransfer", 10, 10),
                "wallet" => ("Payments.Wallet", 30, 20),
                "snapppay" => ("Payments.SnappPay", 30, 20),
                _ => gateway == "saman"
                    ? ("Payments.SamanKish", 30, 20)
                    : ("Payments.BehpardakhtMellat", 30, 20)
            };
        }

        var now = DateTime.UtcNow;
        var customOrderNumber = $"DT-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        var sandboxToken = isSandboxRedirect ? $"SBX-{Guid.NewGuid():N}"[..16].ToUpperInvariant() : null;
        var directTxCode = (!isSandboxRedirect && paymentStatusId == 30)
            ? $"TX-{Random.Shared.Next(10000000, 99999999)}"
            : null;

        var notesParts = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.BuyerType))
            notesParts.Add($"نوع خریدار: {(request.BuyerType == "legal" ? "حقوقی" : "حقیقی")}");
        if (!string.IsNullOrWhiteSpace(request.DeliveryDate))
            notesParts.Add($"بازه تحویل: {request.DeliveryDate.Trim()}");
        if (!string.IsNullOrWhiteSpace(request.ShippingNotes))
            notesParts.Add($"توضیحات ارسال: {request.ShippingNotes.Trim()}");
        if (appliedGiftCard != null && giftCardApplied > 0)
            notesParts.Add($"کارت هدیه {appliedGiftCard.GiftCardCouponCode}: {giftCardApplied:N0} تومان");
        if (upsellExtraDiscount > 0)
            notesParts.Add($"تخفیف ۵٪ کالای مکمل: {upsellExtraDiscount:N0} تومان");

        var order = new Order
        {
            OrderGuid = Guid.NewGuid(),
            CustomOrderNumber = customOrderNumber,
            StoreId = 1,
            CustomerId = customer.Id,
            BillingAddressId = billingAddress.Id,
            ShippingAddressId = pickupInStore ? null : shippingAddress.Id,
            PickupAddressId = pickupInStore ? shippingAddress.Id : null,
            PickupInStore = pickupInStore,
            OrderStatusId = orderStatusId,
            ShippingStatusId = pickupInStore ? 10 : 20,
            PaymentStatusId = paymentStatusId,
            PaymentMethodSystemName = paymentSystemName,
            AuthorizationTransactionId = sandboxToken ?? directTxCode,
            AuthorizationTransactionCode = directTxCode,
            CustomerCurrencyCode = "IRR",
            CurrencyRate = 1m,
            CustomerTaxDisplayTypeId = 0,
            VatNumber = string.Empty,
            OrderSubtotalInclTax = subtotal,
            OrderSubtotalExclTax = subtotal,
            OrderSubTotalDiscountInclTax = productDiscountTotal,
            OrderSubTotalDiscountExclTax = productDiscountTotal,
            OrderShippingInclTax = shippingCost,
            OrderShippingExclTax = shippingCost,
            PaymentMethodAdditionalFeeInclTax = paymentAdditionalFee,
            PaymentMethodAdditionalFeeExclTax = paymentAdditionalFee,
            TaxRates = string.Empty,
            OrderTax = 0m,
            OrderDiscount = couponDiscount + upsellExtraDiscount,
            CustomerClubDiscount = clubDiscount,
            OrderTotal = orderTotalWithFee,
            RefundedAmount = 0m,
            CheckoutAttributeDescription = string.Join(" | ", notesParts),
            CheckoutAttributesXml = string.Empty,
            CustomerLanguageId = 3,
            AffiliateId = 0,
            CustomerIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
            AllowStoringCreditCardNumber = false,
            ShippingMethod = shipOption.Title,
            ShippingRateComputationMethodSystemName = $"Shipping.{shipOption.Id}",
            Deleted = false,
            CreatedOnUtc = now,
            PaidDateUtc = paymentStatusId == 30 ? now : null,
            NPSSmsSent = false
        };

        await _orderRepository.InsertAsync(order, publishEvent: false);

        // Record GiftCardUsageHistory if a gift card was used (visible in Admin -> Gift Cards)
        if (appliedGiftCard != null && giftCardApplied > 0m)
        {
            await _giftCardUsageRepository.InsertAsync(new GiftCardUsageHistory
            {
                GiftCardId = appliedGiftCard.Id,
                UsedWithOrderId = order.Id,
                UsedValue = giftCardApplied
            }, publishEvent: false);
        }

        // Credit earned RewardPointsHistory (visible in Admin -> Customers -> Edit -> Reward Points)
        if (earnedPoints > 0)
        {
            var rph = new RewardPointsHistory
            {
                CustomerId = customer.Id,
                StoreId = 1,
                Points = earnedPoints,
                PointsBalance = prevPointsBalance + earnedPoints,
                ValidPoints = earnedPoints,
                UsedAmount = 0m,
                Message = $"امتیاز خرید سفارش {customOrderNumber}",
                UsedWithOrder = order.OrderGuid,
                CreatedOnUtc = now
            };
            await _rewardPointsRepository.InsertAsync(rph, publishEvent: false);
            order.RewardPointsHistoryEntryId = rph.Id;
            await _orderRepository.UpdateAsync(order, publishEvent: false);
        }

        // Insert OrderItems & deduct inventory
        var responseItems = new List<object>();
        foreach (var entry in preparedItems)
        {
            var oi = new OrderItem
            {
                OrderItemGuid = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = entry.Product.Id,
                Quantity = entry.Cart.Quantity,
                UnitPriceInclTax = entry.UnitPrice,
                UnitPriceExclTax = entry.UnitPrice,
                PriceInclTax = entry.UnitPrice * entry.Cart.Quantity,
                PriceExclTax = entry.UnitPrice * entry.Cart.Quantity,
                DiscountAmountInclTax = (entry.OldPrice - entry.UnitPrice) * entry.Cart.Quantity,
                DiscountAmountExclTax = (entry.OldPrice - entry.UnitPrice) * entry.Cart.Quantity,
                OriginalProductCost = entry.Product.ProductCost,
                AttributeDescription = entry.AttrDesc,
                AttributesXml = entry.Cart.AttributesXml ?? string.Empty,
                DownloadCount = 0,
                IsDownloadActivated = false
            };
            await _orderItemRepository.InsertAsync(oi, publishEvent: false);

            // Deduct stock quantity
            if (entry.Product.ManageInventoryMethodId == 2 && entry.Combo != null)
            {
                entry.Combo.StockQuantity = Math.Max(0, entry.Combo.StockQuantity - entry.Cart.Quantity);
                await _productAttributeCombinationRepository.UpdateAsync(entry.Combo, publishEvent: false);

                entry.Product.StockQuantity = Math.Max(0, entry.Product.StockQuantity - entry.Cart.Quantity);
                await _productRepository.UpdateAsync(entry.Product, publishEvent: false);
            }
            else if (entry.Product.ManageInventoryMethodId == 1)
            {
                entry.Product.StockQuantity = Math.Max(0, entry.Product.StockQuantity - entry.Cart.Quantity);
                await _productRepository.UpdateAsync(entry.Product, publishEvent: false);
            }

            // Delete from shopping cart
            await _cartRepository.DeleteAsync(entry.Cart, publishEvent: false);

            responseItems.Add(new
            {
                productId = entry.Product.Id,
                title = entry.Product.Name,
                sku = !string.IsNullOrWhiteSpace(entry.Combo?.Sku) ? entry.Combo.Sku : entry.Product.Sku,
                variantLabel = entry.AttrDesc,
                quantity = entry.Cart.Quantity,
                unitPrice = entry.UnitPrice,
                lineTotal = entry.UnitPrice * entry.Cart.Quantity,
                image = await ResolveProductImageAsync(entry.Product)
            });
        }

        customer.HasShoppingCartItems = false;
        customer.LastActivityDateUtc = now;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);

        return Ok(new
        {
            requiresPaymentRedirect = isSandboxRedirect,
            paymentRedirectUrl = isSandboxRedirect ? $"/payment/sandbox?orderId={order.Id}&token={sandboxToken}" : null,
            paymentToken = sandboxToken,
            order = new
            {
                id = order.Id,
                orderNumber = order.CustomOrderNumber,
                createdOnUtc = order.CreatedOnUtc,
                orderStatusId = order.OrderStatusId,
                orderStatus = TranslateOrderStatus(order.OrderStatusId),
                paymentStatusId = order.PaymentStatusId,
                paymentStatus = TranslatePaymentStatus(order.PaymentStatusId),
                transactionCode = order.AuthorizationTransactionCode,
                shippingStatusId = order.ShippingStatusId,
                shippingStatus = TranslateShippingStatus(order.ShippingStatusId),
                shippingMethod = order.ShippingMethod,
                paymentMethod = selectedConfig?.Title ?? TranslatePaymentMethod(order.PaymentMethodSystemName),
                subtotal = order.OrderSubtotalInclTax,
                productDiscount = order.OrderSubTotalDiscountInclTax,
                shippingCost = order.OrderShippingInclTax,
                paymentAdditionalFee = order.PaymentMethodAdditionalFeeInclTax,
                couponDiscount,
                upsellExtraDiscount,
                clubDiscount = order.CustomerClubDiscount,
                giftCardDiscount = giftCardApplied,
                earnedPoints,
                total = order.OrderTotal,
                notes = order.CheckoutAttributeDescription,
                address = MapAddressDto(shippingAddress),
                shippingAddress = MapAddressDto(shippingAddress),
                billingAddress = MapAddressDto(billingAddress),
                items = responseItems
            }
        });
    }

    [HttpGet("/api/checkout/sandbox/{orderId:int}")]
    public async Task<IActionResult> GetSandboxSession(int orderId, [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new { message = "توکن درگاه پرداخت نامعتبر است." });

        var order = await _orderRepository.GetByIdAsync(orderId, includeDeleted: false);
        if (order == null || order.Deleted)
            return NotFound(new { message = "سفارش مورد نظر یافت نشد." });

        if (!string.Equals(order.AuthorizationTransactionId, token.Trim(), StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "توکن پرداخت با سفارش مطابقت ندارد." });

        var billingAddress = await _addressRepository.GetByIdAsync(order.BillingAddressId, includeDeleted: false);
        var items = await _orderItemRepository.GetAllAsync(
            q => q.Where(i => i.OrderId == order.Id),
            includeDeleted: false);

        var configured = await LoadConfiguredPaymentMethodsAsync();
        var methodCfg = configured.FirstOrDefault(m =>
            m.SystemName.Equals(order.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));

        return Ok(new
        {
            orderId = order.Id,
            orderNumber = order.CustomOrderNumber,
            amount = order.OrderTotal,
            merchantName = "فروشگاه اینترنتی دای‌تک",
            merchantId = methodCfg?.MerchantId ?? "SANDBOX-DAITECH-001",
            gatewayTitle = methodCfg?.Title ?? TranslatePaymentMethod(order.PaymentMethodSystemName),
            customerName = billingAddress != null ? $"{billingAddress.FirstName} {billingAddress.LastName}".Trim() : "مشتری دای‌تک",
            itemsCount = items.Sum(i => i.Quantity),
            paymentStatusId = order.PaymentStatusId,
            paymentStatus = TranslatePaymentStatus(order.PaymentStatusId),
            transactionCode = order.AuthorizationTransactionCode,
            isPaid = order.PaymentStatusId == 30
        });
    }

    [HttpPost("/api/checkout/sandbox/verify")]
    public async Task<IActionResult> VerifySandboxPayment([FromBody] SandboxVerifyRequest request)
    {
        if (request == null || request.OrderId <= 0 || string.IsNullOrWhiteSpace(request.Token))
            return BadRequest(new { message = "اطلاعات تایید پرداخت ناقص است." });

        var order = await _orderRepository.GetByIdAsync(request.OrderId, includeDeleted: false);
        if (order == null || order.Deleted)
            return NotFound(new { message = "سفارش یافت نشد." });

        if (!string.Equals(order.AuthorizationTransactionId, request.Token.Trim(), StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "توکن پرداخت نامعتبر است." });

        var isSuccess = string.Equals(request.Status, "success", StringComparison.OrdinalIgnoreCase);

        if (isSuccess)
        {
            if (order.PaymentStatusId != 30)
            {
                var refCode = $"{Random.Shared.Next(100000, 999999)}{Random.Shared.Next(1000, 9999)}";
                order.AuthorizationTransactionCode = refCode;
                order.AuthorizationTransactionResult = string.IsNullOrWhiteSpace(request.CardNumber)
                    ? "Sandbox Approved"
                    : $"Sandbox Approved (Card: {request.CardNumber.Trim()})";
                order.PaymentStatusId = 30; // Paid
                order.OrderStatusId = 20;   // Processing
                order.PaidDateUtc = DateTime.UtcNow;
                await _orderRepository.UpdateAsync(order, publishEvent: false);
            }

            return Ok(new
            {
                success = true,
                message = "پرداخت با موفقیت انجام شد.",
                orderId = order.Id,
                orderNumber = order.CustomOrderNumber,
                transactionCode = order.AuthorizationTransactionCode,
                amount = order.OrderTotal,
                paymentStatus = TranslatePaymentStatus(order.PaymentStatusId),
                orderStatus = TranslateOrderStatus(order.OrderStatusId),
                paymentMethod = TranslatePaymentMethod(order.PaymentMethodSystemName)
            });
        }
        else
        {
            order.AuthorizationTransactionResult = "Sandbox Payment Cancelled / Failed";
            await _orderRepository.UpdateAsync(order, publishEvent: false);

            return Ok(new
            {
                success = false,
                message = "پرداخت ناموفق بود یا توسط کاربر لغو شد.",
                orderId = order.Id,
                orderNumber = order.CustomOrderNumber,
                paymentStatus = TranslatePaymentStatus(order.PaymentStatusId)
            });
        }
    }

    [HttpGet("/api/orders")]
    public async Task<IActionResult> GetOrders()
    {
        var customer = await ResolveCustomerAsync();
        var orders = (await _orderRepository.GetAllAsync(
            q => q.Where(o => o.CustomerId == customer.Id && !o.Deleted).OrderByDescending(o => o.Id),
            includeDeleted: false)).ToList();

        if (orders.Count == 0)
            return Ok(new { orders = Array.Empty<object>() });

        var orderIds = orders.Select(o => o.Id).ToList();
        var allOrderItems = (await _orderItemRepository.GetAllAsync(
            q => q.Where(oi => orderIds.Contains(oi.OrderId)))).ToList();

        var productIds = allOrderItems.Select(oi => oi.ProductId).Distinct().ToList();
        var products = productIds.Count > 0
            ? (await _productRepository.GetAllAsync(
                q => q.Where(p => productIds.Contains(p.Id)),
                includeDeleted: true)).ToDictionary(p => p.Id)
            : new Dictionary<int, Product>();

        var itemsByOrder = allOrderItems.GroupBy(oi => oi.OrderId).ToDictionary(g => g.Key, g => g.ToList());

        var addressIds = orders
            .SelectMany(o => new[] { o.BillingAddressId, o.ShippingAddressId ?? 0, o.PickupAddressId ?? 0 })
            .Where(id => id > 0)
            .Distinct()
            .ToList();
        var addressesById = addressIds.Count > 0
            ? (await _addressRepository.GetAllAsync(q => q.Where(a => addressIds.Contains(a.Id)))).ToDictionary(a => a.Id)
            : new Dictionary<int, Address>();

        var result = new List<object>();
        foreach (var o in orders)
        {
            itemsByOrder.TryGetValue(o.Id, out var oItems);
            var mappedItems = new List<object>();
            if (oItems != null)
            {
                foreach (var oi in oItems)
                {
                    products.TryGetValue(oi.ProductId, out var p);
                    mappedItems.Add(new
                    {
                        id = oi.Id,
                        productId = oi.ProductId,
                        title = p?.Name ?? $"محصول #{oi.ProductId}",
                        variantLabel = oi.AttributeDescription ?? string.Empty,
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPriceInclTax,
                        lineTotal = oi.PriceInclTax,
                        image = p != null ? await ResolveProductImageAsync(p) : "/images/blog1.png"
                    });
                }
            }

            addressesById.TryGetValue(o.BillingAddressId, out var billAddr);
            var shipId = o.ShippingAddressId ?? o.PickupAddressId ?? o.BillingAddressId;
            addressesById.TryGetValue(shipId, out var shipAddr);

            result.Add(new
            {
                id = o.Id,
                orderNumber = o.CustomOrderNumber,
                createdOnUtc = o.CreatedOnUtc,
                orderStatusId = o.OrderStatusId,
                orderStatus = TranslateOrderStatus(o.OrderStatusId),
                paymentStatusId = o.PaymentStatusId,
                paymentStatus = TranslatePaymentStatus(o.PaymentStatusId),
                shippingStatus = TranslateShippingStatus(o.ShippingStatusId),
                shippingMethod = o.ShippingMethod ?? string.Empty,
                paymentMethod = TranslatePaymentMethod(o.PaymentMethodSystemName),
                subtotal = o.OrderSubtotalInclTax,
                shippingCost = o.OrderShippingInclTax,
                couponDiscount = o.OrderDiscount,
                clubDiscount = o.CustomerClubDiscount,
                total = o.OrderTotal,
                billingAddress = billAddr != null ? MapAddressDto(billAddr) : null,
                shippingAddress = shipAddr != null ? MapAddressDto(shipAddr) : null,
                itemsCount = mappedItems.Count,
                items = mappedItems
            });
        }

        return Ok(new { orders = result });
    }

    private async Task<Address> InsertCustomerAddressAsync(Customer customer, CreateAddressRequest input)
    {
        var buyerType = string.Equals(input.BuyerType?.Trim(), "legal", StringComparison.OrdinalIgnoreCase)
            ? "legal"
            : "individual";
        var addr = new Address
        {
            FirstName = input.FirstName.Trim(),
            LastName = (input.LastName ?? string.Empty).Trim(),
            Email = (input.Email ?? customer.Email ?? string.Empty).Trim(),
            PhoneNumber = ToAsciiDigits(input.PhoneNumber).Trim(),
            LandlinePhone = ToAsciiDigits(input.LandlinePhone ?? string.Empty).Trim(),
            City = string.IsNullOrWhiteSpace(input.City) ? "تهران" : input.City.Trim(),
            County = (input.Province ?? string.Empty).Trim(),
            Address1 = input.Address1.Trim(),
            Address2 = BuildAddress2(input.Address2, input.Plaque, input.Unit),
            ZipPostalCode = ToAsciiDigits(input.ZipPostalCode ?? string.Empty).Trim(),
            Company = buyerType == "legal" ? (input.Company ?? string.Empty).Trim() : string.Empty,
            NationalCode = ToAsciiDigits(input.NationalCode ?? string.Empty).Trim(),
            CustomAttributes = SerializeBuyerMetadata(
                buyerType,
                ToAsciiDigits(input.EconomicCode ?? string.Empty).Trim(),
                ToAsciiDigits(input.CompanyNationalId ?? string.Empty).Trim(),
                ToAsciiDigits(input.RegistrationNumber ?? string.Empty).Trim()),
            CreatedOnUtc = DateTime.UtcNow
        };
        await _addressRepository.InsertAsync(addr, publishEvent: false);
        await _customerAddressRepository.InsertAsync(new CustomerAddressMapping
        {
            CustomerId = customer.Id,
            AddressId = addr.Id
        }, publishEvent: false);
        return addr;
    }

    #endregion

    private async Task<string> ResolveProductImageAsync(Product product)
    {
        var pic = (await _productPictureRepository.GetAllAsync(
            q => q.Where(pp => pp.ProductId == product.Id).OrderBy(pp => pp.DisplayOrder)))
            .FirstOrDefault();

        if (pic != null)
            return $"/api/pictures/{pic.PictureId}";

        return !string.IsNullOrWhiteSpace(product.AdminComment) && product.AdminComment.StartsWith("/")
            ? product.AdminComment
            : "/images/blog1.png";
    }

    private static List<int> ExtractAttributeValueIds(string? xml)
    {
        var ids = new List<int>();
        if (string.IsNullOrWhiteSpace(xml)) return ids;
        try
        {
            var doc = XDocument.Parse(xml);
            foreach (var el in doc.Descendants("Value"))
            {
                if (int.TryParse(el.Value?.Trim(), out var id))
                    ids.Add(id);
            }
        }
        catch { }
        ids.Sort();
        return ids;
    }

    private static string ToAsciiDigits(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (ch >= '\u06F0' && ch <= '\u06F9') sb.Append((char)('0' + (ch - '\u06F0')));
            else if (ch >= '\u0660' && ch <= '\u0669') sb.Append((char)('0' + (ch - '\u0660')));
            else sb.Append(ch);
        }
        return sb.ToString();
    }

    private static string BuildAddress2(string? address2, string? plaque, string? unit)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(address2)) parts.Add(address2.Trim());
        if (!string.IsNullOrWhiteSpace(plaque)) parts.Add($"پلاک {plaque.Trim()}");
        if (!string.IsNullOrWhiteSpace(unit)) parts.Add($"واحد {unit.Trim()}");
        return string.Join("، ", parts);
    }

    private static string SerializeBuyerMetadata(string buyerType, string economicCode, string companyNationalId, string registrationNumber)
    {
        return JsonConvert.SerializeObject(new
        {
            buyerType,
            economicCode = buyerType == "legal" ? economicCode : string.Empty,
            companyNationalId = buyerType == "legal" ? companyNationalId : string.Empty,
            registrationNumber = buyerType == "legal" ? registrationNumber : string.Empty
        });
    }

    private static (string BuyerType, string EconomicCode, string CompanyNationalId, string RegistrationNumber) ParseBuyerMetadata(Address a)
    {
        var defaultType = !string.IsNullOrWhiteSpace(a.Company) ? "legal" : "individual";
        if (string.IsNullOrWhiteSpace(a.CustomAttributes))
            return (defaultType, string.Empty, string.Empty, string.Empty);

        try
        {
            var obj = JsonConvert.DeserializeObject<Dictionary<string, string>>(a.CustomAttributes);
            if (obj != null)
            {
                var bt = obj.TryGetValue("buyerType", out var vBt) && !string.IsNullOrWhiteSpace(vBt) ? vBt : defaultType;
                var ec = obj.TryGetValue("economicCode", out var vEc) ? vEc ?? string.Empty : string.Empty;
                var cn = obj.TryGetValue("companyNationalId", out var vCn) ? vCn ?? string.Empty : string.Empty;
                var rn = obj.TryGetValue("registrationNumber", out var vRn) ? vRn ?? string.Empty : string.Empty;
                return (bt, ec, cn, rn);
            }
        }
        catch { }

        return (defaultType, string.Empty, string.Empty, string.Empty);
    }

    private static object MapAddressDto(Address a)
    {
        var meta = ParseBuyerMetadata(a);
        return new
        {
            id = a.Id,
            buyerType = meta.BuyerType,
            firstName = a.FirstName ?? string.Empty,
            lastName = a.LastName ?? string.Empty,
            receiver = $"{a.FirstName} {a.LastName}".Trim(),
            phoneNumber = a.PhoneNumber ?? string.Empty,
            landlinePhone = a.LandlinePhone ?? string.Empty,
            email = a.Email ?? string.Empty,
            province = a.County ?? string.Empty,
            city = a.City ?? string.Empty,
            address1 = a.Address1 ?? string.Empty,
            address2 = a.Address2 ?? string.Empty,
            zipPostalCode = a.ZipPostalCode ?? string.Empty,
            company = a.Company ?? string.Empty,
            nationalCode = a.NationalCode ?? string.Empty,
            economicCode = meta.EconomicCode,
            companyNationalId = meta.CompanyNationalId,
            registrationNumber = meta.RegistrationNumber
        };
    }

    private static string TranslateOrderStatus(int id) => id switch
    {
        10 => "در انتظار بررسی",
        20 => "در حال پردازش",
        30 => "تکمیل‌شده",
        40 => "لغوشده",
        _ => "ثبت‌شده"
    };

    private static string TranslatePaymentStatus(int id) => id switch
    {
        10 => "در انتظار پرداخت",
        20 => "تأیید شده",
        30 => "پرداخت‌شده",
        40 => "مستردشده",
        50 => "باطل‌شده",
        _ => "نامشخص"
    };

    private static string TranslateShippingStatus(int id) => id switch
    {
        10 => "تحویل حضوری",
        20 => "آماده‌سازی جهت ارسال",
        25 => "ارسال جزئی",
        30 => "ارسال‌شده",
        40 => "تحویل‌داده‌شده",
        _ => "در انتظار ارسال"
    };

    private static string TranslatePaymentMethod(string? sysName) => sysName switch
    {
        "Payments.Sandbox" => "درگاه بانکی تست (سندباکس)",
        "Payments.BehpardakhtMellat" => "درگاه آنلاین به‌پرداخت ملت",
        "Payments.SamanKish" => "درگاه آنلاین سامان کیش",
        "Payments.ZarinPal" => "درگاه آنلاین زرین‌پال",
        "Payments.Parsian" => "درگاه آنلاین پارسیان",
        "Payments.Pasargad" => "درگاه آنلاین پاسارگاد",
        "Payments.IDPay" => "درگاه آنلاین آیدی‌پی",
        "Payments.Wallet" => "کیف پول دای‌تک",
        "Payments.SnappPay" => "پرداخت اقساطی اسنپ‌پی",
        "Payments.CashOnDelivery" => "پرداخت در محل",
        "Payments.BankTransfer" => "کارت به کارت / حواله بانکی",
        _ => string.IsNullOrWhiteSpace(sysName) ? "پرداخت آنلاین اینترنتی" : sysName
    };

    public sealed class SandboxVerifyRequest
    {
        [JsonProperty("orderId")]
        public int OrderId { get; set; }

        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = "success";

        [JsonProperty("cardNumber")]
        public string? CardNumber { get; set; }
    }

    public sealed record ShippingMethodOption(
        [property: JsonProperty("id")] string Id,
        [property: JsonProperty("title")] string Title,
        [property: JsonProperty("description")] string Description,
        [property: JsonProperty("cost")] decimal Cost);

    public sealed class CreateAddressRequest
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; } = string.Empty;
        [JsonProperty("lastName")]
        public string LastName { get; set; } = string.Empty;
        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; } = string.Empty;
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("province")]
        public string Province { get; set; } = string.Empty;
        [JsonProperty("city")]
        public string City { get; set; } = string.Empty;
        [JsonProperty("address1")]
        public string Address1 { get; set; } = string.Empty;
        [JsonProperty("address2")]
        public string Address2 { get; set; } = string.Empty;
        [JsonProperty("zipPostalCode")]
        public string ZipPostalCode { get; set; } = string.Empty;
        [JsonProperty("company")]
        public string Company { get; set; } = string.Empty;
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; } = string.Empty;
        [JsonProperty("buyerType")]
        public string BuyerType { get; set; } = "individual";
        [JsonProperty("economicCode")]
        public string EconomicCode { get; set; } = string.Empty;
        [JsonProperty("companyNationalId")]
        public string CompanyNationalId { get; set; } = string.Empty;
        [JsonProperty("registrationNumber")]
        public string RegistrationNumber { get; set; } = string.Empty;
        [JsonProperty("landlinePhone")]
        public string LandlinePhone { get; set; } = string.Empty;
        [JsonProperty("plaque")]
        public string Plaque { get; set; } = string.Empty;
        [JsonProperty("unit")]
        public string Unit { get; set; } = string.Empty;
    }

    public sealed class ValidateCouponRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;
        [JsonProperty("subtotal")]
        public decimal Subtotal { get; set; }
    }

    public sealed class BuyerInfoRequest
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; } = string.Empty;
        [JsonProperty("lastName")]
        public string LastName { get; set; } = string.Empty;
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; } = string.Empty;
        [JsonProperty("company")]
        public string Company { get; set; } = string.Empty;
        [JsonProperty("economicCode")]
        public string EconomicCode { get; set; } = string.Empty;
    }

    public sealed class PlaceOrderRequest
    {
        [JsonProperty("addressId")]
        public int? AddressId { get; set; }
        [JsonProperty("newAddress")]
        public CreateAddressRequest? NewAddress { get; set; }
        [JsonProperty("shippingAddressId")]
        public int? ShippingAddressId { get; set; }
        [JsonProperty("newShippingAddress")]
        public CreateAddressRequest? NewShippingAddress { get; set; }
        [JsonProperty("billingSameAsShipping")]
        public bool? BillingSameAsShipping { get; set; }
        [JsonProperty("billingAddressId")]
        public int? BillingAddressId { get; set; }
        [JsonProperty("newBillingAddress")]
        public CreateAddressRequest? NewBillingAddress { get; set; }
        [JsonProperty("shippingMethodId")]
        public string ShippingMethodId { get; set; } = "post";
        [JsonProperty("paymentMethod")]
        public string PaymentMethod { get; set; } = "online";
        [JsonProperty("paymentGateway")]
        public string PaymentGateway { get; set; } = "behpardakht";
        [JsonProperty("couponCode")]
        public string CouponCode { get; set; } = string.Empty;
        [JsonProperty("giftCardCode")]
        public string GiftCardCode { get; set; } = string.Empty;
        [JsonProperty("buyerType")]
        public string BuyerType { get; set; } = "individual";
        [JsonProperty("buyerInfo")]
        public BuyerInfoRequest? BuyerInfo { get; set; }
        [JsonProperty("deliveryDate")]
        public string DeliveryDate { get; set; } = string.Empty;
        [JsonProperty("shippingNotes")]
        public string ShippingNotes { get; set; } = string.Empty;
    }
}
