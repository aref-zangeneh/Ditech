using API.Security;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Entities.Guaranties;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.PickupInSStore;
using Domain.Entities.Shipping;
using Domain.Entities.Wallet;
using Domain.Entities.Wallet.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Integrations;
using SharedKernel.Settings.Orders;
using SharedKernel.Settings.Payment;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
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
    private readonly IRepository<Guaranty> _guarantyRepository;
    private readonly IRepository<ProductPicture> _productPictureRepository;
    private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
    private readonly IRepository<ProductAttributeMapping> _productAttributeMappingRepository;
    private readonly IRepository<ProductAttributeCombination> _productAttributeCombinationRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<Discount> _discountRepository;
    private readonly IRepository<DiscountProductMapping> _discountProductMappingRepository;
    private readonly IRepository<DiscountUsageHistory> _discountUsageRepository;
    private readonly IRepository<ShippingMethod> _shippingMethodRepository;
    private readonly IRepository<ShippingByWeightByTotalRecord> _shippingRateRepository;
    private readonly IRepository<ShippingMethodStateProvinceMapping> _shippingRestrictionRepository;
    private readonly IRepository<StorePickupPoint> _pickupPointRepository;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly IRepository<GiftCard> _giftCardRepository;
    private readonly IRepository<GiftCardUsageHistory> _giftCardUsageRepository;
    private readonly IRepository<RewardPointsHistory> _rewardPointsRepository;
    private readonly IRepository<WalletHistory> _walletHistoryRepository;
    private readonly IRepository<CrossSellProduct> _crossSellRepository;
    private readonly IRepository<GiftProduct> _giftProductRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _env;

    private static readonly SemaphoreSlim OrderPlacementLock = new(1, 1);
    private const string GuestSessionCookieName = "dt_guest_sid";

    private static readonly List<ShippingMethodOption> ShippingMethods = new()
    {
        new ShippingMethodOption("post", "ارسال با پست پیشتاز", "تحویل ۲ تا ۴ روز کاری در سراسر کشور", 100000m, false),
        new ShippingMethodOption("tipax", "ارسال با تیپاکس", "پرداخت هزینه ارسال هنگام تحویل (پس‌کرایه)", 0m, false),
        new ShippingMethodOption("express", "اکسپرس ویژه تهران", "تحویل فوری همان‌روز با پیک اختصاصی دای‌تک", 200000m, true),
        new ShippingMethodOption("pickup", "تحویل حضوری از فروشگاه دای‌تک", "رایگان — مراجعه حضوری با کد سفارش", 0m, false),
    };

    private static bool IsTehranDestination(string? province, string? city)
    {
        var p = (province ?? string.Empty).Trim();
        var c = (city ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(p) && string.IsNullOrWhiteSpace(c))
            return true;
        return p.Contains("تهران", StringComparison.OrdinalIgnoreCase)
            || c.Contains("تهران", StringComparison.OrdinalIgnoreCase)
            || p.Contains("tehran", StringComparison.OrdinalIgnoreCase)
            || c.Contains("tehran", StringComparison.OrdinalIgnoreCase);
    }

    public CheckoutController(
        IRepository<Customer> customerRepository,
        IRepository<Address> addressRepository,
        IRepository<CustomerAddressMapping> customerAddressRepository,
        IRepository<ShoppingCartItem> cartRepository,
        IRepository<Product> productRepository,
        IRepository<Guaranty> guarantyRepository,
        IRepository<ProductPicture> productPictureRepository,
        IRepository<ProductAttributeValue> productAttributeValueRepository,
        IRepository<ProductAttributeMapping> productAttributeMappingRepository,
        IRepository<ProductAttributeCombination> productAttributeCombinationRepository,
        IRepository<Order> orderRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<Discount> discountRepository,
        IRepository<DiscountProductMapping> discountProductMappingRepository,
        IRepository<DiscountUsageHistory> discountUsageRepository,
        IRepository<ShippingMethod> shippingMethodRepository,
        IRepository<ShippingByWeightByTotalRecord> shippingRateRepository,
        IRepository<ShippingMethodStateProvinceMapping> shippingRestrictionRepository,
        IRepository<StorePickupPoint> pickupPointRepository,
        IRepository<StateProvince> stateProvinceRepository,
        IRepository<GiftCard> giftCardRepository,
        IRepository<GiftCardUsageHistory> giftCardUsageRepository,
        IRepository<RewardPointsHistory> rewardPointsRepository,
        IRepository<WalletHistory> walletHistoryRepository,
        IRepository<CrossSellProduct> crossSellRepository,
        IRepository<GiftProduct> giftProductRepository,
        IRepository<Setting> settingRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        _customerRepository = customerRepository;
        _addressRepository = addressRepository;
        _customerAddressRepository = customerAddressRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _guarantyRepository = guarantyRepository;
        _productPictureRepository = productPictureRepository;
        _productAttributeValueRepository = productAttributeValueRepository;
        _productAttributeMappingRepository = productAttributeMappingRepository;
        _productAttributeCombinationRepository = productAttributeCombinationRepository;
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _discountRepository = discountRepository;
        _discountProductMappingRepository = discountProductMappingRepository;
        _discountUsageRepository = discountUsageRepository;
        _shippingMethodRepository = shippingMethodRepository;
        _shippingRateRepository = shippingRateRepository;
        _shippingRestrictionRepository = shippingRestrictionRepository;
        _pickupPointRepository = pickupPointRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _giftCardRepository = giftCardRepository;
        _giftCardUsageRepository = giftCardUsageRepository;
        _rewardPointsRepository = rewardPointsRepository;
        _walletHistoryRepository = walletHistoryRepository;
        _crossSellRepository = crossSellRepository;
        _giftProductRepository = giftProductRepository;
        _settingRepository = settingRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _configuration = configuration;
        _env = env;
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
                categoryLabel = PaymentMethodConfig.GetCategoryLabel(m.Category),
                providerType = m.ProviderType,
                logoUrl = m.ResolveEffectiveLogoUrl(),
                logoPictureId = m.LogoPictureId,
                isSandbox = m.IsSandbox,
                isDefault = m.IsDefault,
                displayOrder = m.DisplayOrder,
                additionalFee = m.AdditionalFee,
                commissionPercent = m.CommissionPercent,
                minOrderAmount = m.MinOrderAmount,
                maxOrderAmount = m.MaxOrderAmount,
                installmentCount = m.Category == "installment" ? Math.Max(2, m.InstallmentCount) : 1,
                installmentSubtitle = m.InstallmentSubtitle,
                bnplPurchaseType = m.BnplPurchaseType,
                iconKey = m.IconKey
            })
            .ToList();

        var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        var walletBalance = 0m;
        if (authCustomerId.HasValue)
        {
            var latestWallet = (await _walletHistoryRepository.GetAllAsync(
                q => q.Where(w => w.CustomerId == authCustomerId.Value)))
                .OrderByDescending(w => w.CreatedOnUtc)
                .ThenByDescending(w => w.Id)
                .FirstOrDefault();
            walletBalance = latestWallet?.Balance ?? 0m;
        }

        return Ok(new { paymentMethods = active, walletBalance });
    }

    [HttpPost("/api/checkout/bnpl/eligibility")]
    public async Task<IActionResult> CheckBnplEligibility([FromBody] BnplEligibilityRequest request)
    {
        var amount = request?.Amount ?? 0m;
        if (amount <= 0m)
            return BadRequest(new { message = "مبلغ سفارش برای استعلام اقساط باید بزرگ‌تر از صفر باشد." });

        var configured = await LoadConfiguredPaymentMethodsAsync();
        var bnplGateways = configured
            .Where(m => m.IsActive && string.Equals(m.Category, "installment", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!string.IsNullOrWhiteSpace(request?.GatewayId))
        {
            bnplGateways = bnplGateways
                .Where(m => m.Id.Equals(request.GatewayId.Trim(), StringComparison.OrdinalIgnoreCase)
                         || m.ProviderType.Equals(request.GatewayId.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var results = bnplGateways.Select(gw =>
        {
            var count = Math.Max(2, gw.InstallmentCount);
            var commission = gw.CommissionPercent > 0m
                ? Math.Round(amount * gw.CommissionPercent / 100m, 0, MidpointRounding.AwayFromZero)
                : 0m;
            var totalWithFee = amount + gw.AdditionalFee + commission;
            var monthlyAmount = Math.Round(totalWithFee / count, 0, MidpointRounding.AwayFromZero);

            var eligible = true;
            var reason = string.Empty;
            if (gw.MinOrderAmount.HasValue && amount < gw.MinOrderAmount.Value)
            {
                eligible = false;
                reason = $"حداقل مبلغ خرید اقساطی با {gw.Title} برابر {gw.MinOrderAmount.Value:N0} تومان است.";
            }
            else if (gw.MaxOrderAmount.HasValue && amount > gw.MaxOrderAmount.Value)
            {
                eligible = false;
                reason = $"حداکثر سقف خرید اقساطی با {gw.Title} برابر {gw.MaxOrderAmount.Value:N0} تومان است.";
            }

            var mode = gw.IsSandbox
                ? "sandbox"
                : (gw.HasConfiguredCredentials() ? "live_ready" : "credentials_required");

            return new
            {
                id = gw.Id,
                systemName = gw.SystemName,
                providerType = gw.ProviderType,
                title = gw.Title,
                logoUrl = gw.ResolveEffectiveLogoUrl(),
                eligible,
                reason,
                installmentCount = count,
                monthlyAmount,
                totalAmount = totalWithFee,
                amountRials = totalWithFee * 10m,
                installmentSubtitle = string.IsNullOrWhiteSpace(gw.InstallmentSubtitle)
                    ? $"پرداخت در {count} قسط ماهانه (هر قسط {monthlyAmount:N0} تومان)"
                    : gw.InstallmentSubtitle,
                bnplPurchaseType = gw.BnplPurchaseType,
                minOrderAmount = gw.MinOrderAmount,
                maxOrderAmount = gw.MaxOrderAmount,
                isSandbox = gw.IsSandbox,
                mode,
                baseUrl = gw.BaseUrl
            };
        }).ToList();

        return Ok(new { amount, gateways = results });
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

        Guid guestGuid = Guid.Empty;
        var signedCookie = Request.Cookies[GuestSessionCookieName];
        var verifiedCookieGuid = AuthTokenHelper.VerifyGuestToken(signedCookie, _configuration);
        if (verifiedCookieGuid.HasValue)
        {
            guestGuid = verifiedCookieGuid.Value;
        }
        else
        {
            var rawGuid = Request.Headers["X-Guest-Id"].FirstOrDefault();
            if (Guid.TryParse(rawGuid, out var parsed) && parsed != Guid.Empty && parsed != Guid.Parse("11111111-1111-1111-1111-111111111111"))
                guestGuid = parsed;
            else
                guestGuid = Guid.NewGuid();

            Response.Cookies.Append(GuestSessionCookieName, AuthTokenHelper.SignGuestToken(guestGuid, _configuration), new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }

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

    private async Task<bool> IsCallerAuthorizedForOrderAsync(Order order)
    {
        var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (authCustomerId.HasValue)
        {
            if (authCustomerId.Value == order.CustomerId)
                return true;
            var cust = await _customerRepository.GetByIdAsync(authCustomerId.Value, includeDeleted: false);
            if (cust != null && cust.Active && !cust.Deleted)
            {
                var roleRepo = HttpContext.RequestServices.GetService<IRepository<CustomerRole>>();
                var roleMapRepo = HttpContext.RequestServices.GetService<IRepository<CustomerCustomerRoleMapping>>();
                if (roleRepo != null && roleMapRepo != null)
                {
                    var adminRoleIds = (await roleRepo.GetAllAsync(q => q.Where(r => r.SystemName == "Administrators" && r.Active)))
                        .Select(r => r.Id).ToHashSet();
                    var mappings = await roleMapRepo.GetAllAsync(q => q.Where(m => m.CustomerId == cust.Id));
                    if (mappings.Any(m => adminRoleIds.Contains(m.CustomerRoleId)))
                        return true;
                }
            }
            return false;
        }

        var signedCookie = Request.Cookies[GuestSessionCookieName];
        var verifiedGuest = AuthTokenHelper.VerifyGuestToken(signedCookie, _configuration);
        if (verifiedGuest.HasValue)
        {
            var guestCustomer = (await _customerRepository.GetAllAsync(
                q => q.Where(c => c.CustomerGuid == verifiedGuest.Value && !c.Deleted),
                includeDeleted: false)).FirstOrDefault();
            return guestCustomer != null && guestCustomer.Id == order.CustomerId;
        }

        return false;
    }

    #region Addresses (Ship To / Delivery Recipients)

    [HttpGet("/api/addresses")]
    public async Task<IActionResult> GetAddresses()
    {
        var customer = await ResolveCustomerAsync();
        var mappings = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id))).ToList();

        var addressIds = mappings.Select(m => m.AddressId).Distinct().ToList();
        if (addressIds.Count == 0)
            return Ok(new { addresses = Array.Empty<object>(), defaultAddressId = (int?)null });

        var addresses = (await _addressRepository.GetAllAsync(
            q => q.Where(a => addressIds.Contains(a.Id)))).OrderByDescending(a => a.Id).ToList();

        var defaultShipId = customer.ShippingAddressId.HasValue && addressIds.Contains(customer.ShippingAddressId.Value)
            ? customer.ShippingAddressId.Value
            : addresses.FirstOrDefault()?.Id;

        var ordered = addresses
            .OrderByDescending(a => a.Id == defaultShipId)
            .ThenByDescending(a => a.Id)
            .ToList();

        var geoMap = await LoadAddressGeoMapAsync(ordered.Select(a => a.Id));

        return Ok(new
        {
            defaultAddressId = defaultShipId,
            addresses = ordered.Select(a => MapAddressDto(
                a,
                isDefault: a.Id == defaultShipId,
                geo: geoMap.TryGetValue(a.Id, out var g) ? g : null))
        });
    }

    [HttpPost("/api/addresses")]
    public async Task<IActionResult> CreateAddress([FromBody] CreateAddressRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات آدرس ارسال نشده است." });

        var validationError = ValidateRecipientAddressInput(request);
        if (!string.IsNullOrEmpty(validationError))
            return BadRequest(new { message = validationError });

        var customer = await ResolveCustomerAsync();
        var addr = await InsertCustomerAddressAsync(customer, request);

        if (!customer.ShippingAddressId.HasValue || request.SetAsDefault == true)
        {
            customer.ShippingAddressId = addr.Id;
            await _customerRepository.UpdateAsync(customer, publishEvent: false);
        }

        var geo = NormalizeGeoCoords(request.Latitude, request.Longitude);
        return Ok(new { address = MapAddressDto(addr, isDefault: customer.ShippingAddressId == addr.Id, geo: geo) });
    }

    [HttpPut("/api/addresses/{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] CreateAddressRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات آدرس ارسال نشده است." });

        var validationError = ValidateRecipientAddressInput(request);
        if (!string.IsNullOrEmpty(validationError))
            return BadRequest(new { message = validationError });

        var customer = await ResolveCustomerAsync();
        var mapping = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == id))).FirstOrDefault();

        if (mapping == null)
            return NotFound(new { message = "آدرس مورد نظر یافت نشد." });

        var existing = await _addressRepository.GetByIdAsync(id);
        if (existing == null)
            return NotFound(new { message = "آدرس مورد نظر یافت نشد." });

        // Immutability protection: if any historical Order references this Address row,
        // clone-on-write so past orders' shipping/billing records are NEVER mutated!
        var referencedByOrder = (await _orderRepository.GetAllAsync(
            q => q.Where(o => o.BillingAddressId == id || o.ShippingAddressId == id || o.PickupAddressId == id),
            includeDeleted: true)).Any();

        var wasDefault = customer.ShippingAddressId == id;
        Address resultAddress;

        if (referencedByOrder)
        {
            resultAddress = BuildAddressEntity(customer, request);
            await _addressRepository.InsertAsync(resultAddress, publishEvent: false);

            var prevGeoMap = await LoadAddressGeoMapAsync(new[] { existing.Id });
            var effectiveGeo = NormalizeGeoCoords(request.Latitude, request.Longitude)
                ?? (prevGeoMap.TryGetValue(existing.Id, out var oldG) ? oldG : ((double Lat, double Lng)?)null);
            if (effectiveGeo.HasValue)
                await SaveAddressGeoAsync(resultAddress.Id, effectiveGeo.Value.Lat, effectiveGeo.Value.Lng);

            await _customerAddressRepository.DeleteAsync(mapping, publishEvent: false);
            await _customerAddressRepository.InsertAsync(new CustomerAddressMapping
            {
                CustomerId = customer.Id,
                AddressId = resultAddress.Id
            }, publishEvent: false);

            if (wasDefault || request.SetAsDefault == true)
            {
                customer.ShippingAddressId = resultAddress.Id;
                await _customerRepository.UpdateAsync(customer, publishEvent: false);
            }
        }
        else
        {
            ApplyAddressUpdates(existing, customer, request);
            await _addressRepository.UpdateAsync(existing, publishEvent: false);
            resultAddress = existing;

            if (request.Latitude.HasValue && request.Longitude.HasValue)
                await SaveAddressGeoAsync(resultAddress.Id, request.Latitude, request.Longitude);

            if (request.SetAsDefault == true && customer.ShippingAddressId != existing.Id)
            {
                customer.ShippingAddressId = existing.Id;
                await _customerRepository.UpdateAsync(customer, publishEvent: false);
            }
        }

        var updatedGeoMap = await LoadAddressGeoMapAsync(new[] { resultAddress.Id });
        return Ok(new
        {
            address = MapAddressDto(
                resultAddress,
                isDefault: customer.ShippingAddressId == resultAddress.Id,
                geo: updatedGeoMap.TryGetValue(resultAddress.Id, out var ug) ? ug : null)
        });
    }

    [HttpPatch("/api/addresses/{id:int}/default")]
    public async Task<IActionResult> SetDefaultAddress(int id)
    {
        var customer = await ResolveCustomerAsync();
        var mapping = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == id))).FirstOrDefault();

        if (mapping == null)
            return NotFound(new { message = "آدرس مورد نظر یافت نشد." });

        customer.ShippingAddressId = id;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);

        return Ok(new { ok = true, defaultAddressId = id });
    }

    [HttpDelete("/api/addresses/{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var customer = await ResolveCustomerAsync();
        var mapping = (await _customerAddressRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == id))).FirstOrDefault();

        if (mapping == null)
            return NotFound(new { message = "آدرس مورد نظر یافت نشد." });

        // Unlink only from customer's address book; keep Address row intact for historical order FK integrity.
        await _customerAddressRepository.DeleteAsync(mapping, publishEvent: false);

        if (customer.ShippingAddressId == id)
        {
            var nextMapping = (await _customerAddressRepository.GetAllAsync(
                q => q.Where(m => m.CustomerId == customer.Id && m.AddressId != id).OrderByDescending(m => m.AddressId)))
                .FirstOrDefault();
            customer.ShippingAddressId = nextMapping?.AddressId;
            await _customerRepository.UpdateAsync(customer, publishEvent: false);
        }

        return Ok(new { ok = true, defaultAddressId = customer.ShippingAddressId });
    }

    #endregion

    #region Shipping & Coupon

    private async Task<List<ShippingMethodOption>> LoadDynamicShippingMethodsAsync(string? province, string? city, decimal orderSubtotal = 0m, decimal totalWeight = 0m)
    {
        var allowTehran = IsTehranDestination(province, city);

        try
        {
            var dbMethods = (await _shippingMethodRepository.GetAllAsync(q => q.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id))).ToList();
            if (dbMethods.Count > 0)
            {
                var provinces = (await _stateProvinceRepository.GetAllAsync(q => q)).ToList();
                var matchedProvince = !string.IsNullOrWhiteSpace(province)
                    ? provinces.FirstOrDefault(p =>
                        string.Equals(p.Name?.Trim(), province.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        (p.Name != null && province.Trim().Contains(p.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                    : null;

                var restrictedMethodIds = new HashSet<int>();
                if (matchedProvince != null)
                {
                    var restrictions = await _shippingRestrictionRepository.GetAllAsync(
                        q => q.Where(r => r.StateProvinceId == matchedProvince.Id));
                    restrictedMethodIds = restrictions.Select(r => r.ShippingMethodId).ToHashSet();
                }

                var rateRules = (await _shippingRateRepository.GetAllAsync(q => q)).ToList();
                var dynamicOptions = new List<ShippingMethodOption>();

                foreach (var sm in dbMethods)
                {
                    if (restrictedMethodIds.Contains(sm.Id))
                        continue;

                    var nameLower = (sm.Name ?? string.Empty).Trim().ToLowerInvariant();
                    var isTehranOnly = nameLower.Contains("تهران") || nameLower.Contains("پیک") || nameLower.Contains("اکسپرس") || nameLower.Contains("express");
                    if (isTehranOnly && !allowTehran)
                        continue;

                    var slugId = nameLower.Contains("تیپاکس") || nameLower.Contains("tipax") ? "tipax"
                        : isTehranOnly ? "express"
                        : nameLower.Contains("پست") || nameLower.Contains("post") || nameLower.Contains("ground") ? "post"
                        : nameLower.Contains("حضوری") || nameLower.Contains("pickup") ? "pickup"
                        : $"method-{sm.Id}";

                    // Compute cost from Admin ShippingByWeightByTotalRecord rules if configured
                    var matchingRule = rateRules
                        .Where(r => r.ShippingMethodId == sm.Id
                            && (r.StateProvinceId == 0 || (matchedProvince != null && r.StateProvinceId == matchedProvince.Id))
                            && (r.WeightTo == 0 || (totalWeight >= r.WeightFrom && totalWeight <= r.WeightTo))
                            && (r.OrderSubtotalTo == 0 || (orderSubtotal >= r.OrderSubtotalFrom && orderSubtotal <= r.OrderSubtotalTo)))
                        .OrderByDescending(r => r.StateProvinceId > 0 ? 1 : 0)
                        .FirstOrDefault();

                    decimal cost;
                    if (matchingRule != null)
                    {
                        cost = matchingRule.AdditionalFixedCost
                            + (matchingRule.RatePerWeightUnit * Math.Max(0m, totalWeight - matchingRule.LowerWeightLimit))
                            + Math.Round(orderSubtotal * matchingRule.PercentageRateOfSubtotal / 100m, 0);
                    }
                    else
                    {
                        cost = slugId switch
                        {
                            "express" => 200000m,
                            "post" => 100000m,
                            _ => 0m
                        };
                    }

                    var title = sm.Name switch
                    {
                        "Ground" => "ارسال با پست پیشتاز",
                        "Next Day Air" => "اکسپرس ویژه تهران",
                        "2nd Day Air" => "ارسال با تیپاکس",
                        _ => sm.Name ?? "ارسال استاندارد"
                    };
                    var desc = !string.IsNullOrWhiteSpace(sm.Description)
                        ? sm.Description
                        : (slugId == "tipax" ? "پرداخت هزینه ارسال هنگام تحویل (پس‌کرایه)"
                            : slugId == "express" ? "تحویل فوری همان‌روز با پیک اختصاصی دای‌تک"
                            : "تحویل ۲ تا ۴ روز کاری در سراسر کشور");

                    dynamicOptions.Add(new ShippingMethodOption(slugId, title, desc, Math.Max(0m, cost), isTehranOnly));
                }

                // Append configured StorePickupPoints if not already present
                var pickupPoints = (await _pickupPointRepository.GetAllAsync(q => q.OrderBy(p => p.DisplayOrder))).ToList();
                if (pickupPoints.Count > 0 && !dynamicOptions.Any(o => o.Id == "pickup"))
                {
                    var pp = pickupPoints[0];
                    dynamicOptions.Add(new ShippingMethodOption(
                        "pickup",
                        string.IsNullOrWhiteSpace(pp.Name) ? "تحویل حضوری از فروشگاه دای‌تک" : pp.Name,
                        string.IsNullOrWhiteSpace(pp.Description) ? "رایگان — مراجعه حضوری با کد سفارش" : pp.Description,
                        Math.Max(0m, pp.PickupFee),
                        false));
                }
                else if (!dynamicOptions.Any(o => o.Id == "pickup"))
                {
                    dynamicOptions.Add(ShippingMethods.First(s => s.Id == "pickup"));
                }

                if (dynamicOptions.Count > 0)
                    return dynamicOptions;
            }
        }
        catch
        {
            // Fall through to default options if DB shipping tables are unavailable
        }

        return ShippingMethods.Where(m => !m.TehranOnly || allowTehran).ToList();
    }

    [HttpGet("/api/checkout/shipping-methods")]
    public async Task<IActionResult> GetShippingMethods([FromQuery] string? province = null, [FromQuery] string? city = null, [FromQuery] decimal subtotal = 0m)
    {
        var methods = await LoadDynamicShippingMethodsAsync(province, city, subtotal);
        return Ok(new { methods });
    }

    [HttpPost("/api/checkout/validate-coupon")]
    public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request)
    {
        var code = (request?.Code ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { message = "لطفاً کد تخفیف را وارد کنید." });

        var customer = await ResolveCustomerAsync();
        var subtotal = request?.Subtotal ?? 0m;
        var (discount, amount, error) = await EvaluateCouponAsync(code, subtotal, customer.Id);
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

    private async Task<(Discount? Discount, decimal Amount, string Error)> EvaluateCouponAsync(string code, decimal subtotal, int customerId = 0)
    {
        var now = DateTime.UtcNow;
        var discount = (await _discountRepository.GetAllAsync(
            q => q.Where(d => d.RequiresCouponCode && d.CouponCode != null)))
            .FirstOrDefault(d => string.Equals(d.CouponCode?.Trim(), code.Trim(), StringComparison.OrdinalIgnoreCase));

        if (discount == null)
            return (null, 0m, "کد تخفیف واردشده معتبر نیست.");

        if (!discount.IsActive)
            return (null, 0m, "این کد تخفیف در حال حاضر غیرفعال است.");

        if (discount.StartDateUtc.HasValue && discount.StartDateUtc.Value > now)
            return (null, 0m, "زمان استفاده از این کد تخفیف هنوز فرا نرسیده است.");

        if (discount.EndDateUtc.HasValue && discount.EndDateUtc.Value < now)
            return (null, 0m, "مهلت استفاده از این کد تخفیف به پایان رسیده است.");

        // Enforce DiscountLimitation (NTimesOnly / NTimesPerCustomer)
        if (discount.DiscountLimitationId == (int)DiscountLimitationType.NTimesOnly && discount.LimitationTimes > 0)
        {
            var totalUses = (await _discountUsageRepository.GetAllAsync(
                q => q.Where(u => u.DiscountId == discount.Id))).Count;
            if (totalUses >= discount.LimitationTimes)
                return (null, 0m, "سقف تعداد مجاز استفاده از این کد تخفیف تکمیل شده است.");
        }
        else if (discount.DiscountLimitationId == (int)DiscountLimitationType.NTimesPerCustomer && discount.LimitationTimes > 0 && customerId > 0)
        {
            var customerOrderIds = (await _orderRepository.GetAllAsync(
                q => q.Where(o => o.CustomerId == customerId && !o.Deleted),
                includeDeleted: false)).Select(o => o.Id).ToHashSet();
            var customerUses = customerOrderIds.Count > 0
                ? (await _discountUsageRepository.GetAllAsync(
                    q => q.Where(u => u.DiscountId == discount.Id && customerOrderIds.Contains(u.OrderId)))).Count
                : 0;
            if (customerUses >= discount.LimitationTimes)
                return (null, 0m, "شما قبلاً حداکثر دفعات مجاز از این کد تخفیف استفاده کرده‌اید.");
        }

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

        var walletClaims = await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == WalletController.GiftCardWalletRedemptionKeyGroup && a.EntityId == card.Id));
        decimal walletRedeemed = 0m;
        foreach (var wc in walletClaims)
        {
            try
            {
                dynamic? parsed = JsonConvert.DeserializeObject<dynamic>(wc.Value);
                if (parsed?.redeemedAmount != null)
                    walletRedeemed += (decimal)parsed.redeemedAmount;
            }
            catch { }
        }

        var remaining = Math.Max(0m, card.Amount - usedTotal - walletRedeemed);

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
        else if (pointsBalance >= 100)
        {
            tierName = "سطح برنزی";
            tierDiscount = subtotal >= 1_000_000m ? 50_000m : 0m;
        }
        else
        {
            tierName = "سطح برنزی";
            tierDiscount = 0m;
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

        // 1. Resolve or create ShipTo (Delivery Recipient — can be ANY person chosen or added at checkout)
        Address? sourceShippingAddress = null;
        var effectiveShipId = request.ShippingAddressId ?? request.AddressId;
        if (effectiveShipId.HasValue && effectiveShipId.Value > 0)
        {
            var mapping = (await _customerAddressRepository.GetAllAsync(
                q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == effectiveShipId.Value))).FirstOrDefault();
            if (mapping != null)
                sourceShippingAddress = await _addressRepository.GetByIdAsync(mapping.AddressId);
        }

        var shipInput = request.NewShippingAddress ?? request.NewAddress;
        if (sourceShippingAddress == null && shipInput != null)
        {
            var shipErr = ValidateRecipientAddressInput(shipInput);
            if (!string.IsNullOrEmpty(shipErr))
                return BadRequest(new { message = shipErr });

            sourceShippingAddress = shipInput.SaveToAddressBook == false
                ? await InsertUnmappedAddressAsync(BuildAddressEntity(customer, shipInput))
                : await InsertCustomerAddressAsync(customer, shipInput);
            if (shipInput.SaveToAddressBook == false && shipInput.Latitude.HasValue && shipInput.Longitude.HasValue)
                await SaveAddressGeoAsync(sourceShippingAddress.Id, shipInput.Latitude, shipInput.Longitude);
        }

        if (sourceShippingAddress == null)
            return BadRequest(new { message = "لطفاً آدرس و مشخصات گیرنده را انتخاب یا ثبت کنید." });

        // 2. Resolve BillTo (Single Buyer's chosen tax/invoice identity: Individual vs Legal)
        var effectiveBuyerType = string.Equals(request.BuyerType?.Trim(), "legal", StringComparison.OrdinalIgnoreCase)
            ? "legal"
            : "individual";
        var isLegalInvoice = effectiveBuyerType == "legal";
        var bi = request.BuyerInfo;

        // Load optional customer-level legal province attribute
        var customerLegalProvince = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderBillingSnapshot.CustomerKeyGroup
                && a.EntityId == customer.Id
                && a.Key == OrderBillingSnapshot.LegalProvinceKey)))
            .FirstOrDefault()?.Value ?? string.Empty;

        // Optional separate registered billing postal address (when billingSameAsShipping == false)
        Address? billingLocationSource = null;
        if (request.BillingSameAsShipping == false)
        {
            if (request.BillingAddressId.HasValue && request.BillingAddressId.Value > 0)
            {
                var bMap = (await _customerAddressRepository.GetAllAsync(
                    q => q.Where(m => m.CustomerId == customer.Id && m.AddressId == request.BillingAddressId.Value))).FirstOrDefault();
                if (bMap != null)
                    billingLocationSource = await _addressRepository.GetByIdAsync(bMap.AddressId);
            }

            if (billingLocationSource == null && request.NewBillingAddress != null)
            {
                var ba = request.NewBillingAddress;
                if (string.IsNullOrWhiteSpace(ba.Address1))
                    return BadRequest(new { message = "لطفاً نشانی پستی خریدار را کامل وارد کنید." });

                billingLocationSource = BuildAddressEntity(customer, ba);
            }

            if (billingLocationSource == null)
                return BadRequest(new { message = "لطفاً آدرس خریدار را انتخاب یا ثبت کنید." });
        }

        var billingMetaFromLoc = billingLocationSource != null
            ? ParseBuyerMetadata(billingLocationSource)
            : ("individual", string.Empty, string.Empty, string.Empty);

        var buyerFirstName = FirstNonEmpty(bi?.FirstName, customer.Firstname, billingLocationSource?.FirstName, sourceShippingAddress.FirstName);
        var buyerLastName = FirstNonEmpty(bi?.LastName, customer.Lastname, billingLocationSource?.LastName, sourceShippingAddress.LastName);
        var buyerPhone = FirstNonEmpty(DigitsOnly(bi?.Phone), DigitsOnly(customer.Phone), billingLocationSource?.PhoneNumber, sourceShippingAddress.PhoneNumber);
        var buyerEmail = FirstNonEmpty(bi?.Email?.Trim(), customer.Email, billingLocationSource?.Email, sourceShippingAddress.Email);
        var buyerNationalCode = FirstNonEmpty(DigitsOnly(bi?.NationalCode), DigitsOnly(customer.NationalCode), DigitsOnly(billingLocationSource?.NationalCode));

        var buyerCompany = isLegalInvoice
            ? FirstNonEmpty(bi?.Company, customer.Company, billingLocationSource?.Company)
            : string.Empty;
        var buyerEconomicCode = isLegalInvoice
            ? FirstNonEmpty(DigitsOnly(bi?.EconomicCode), DigitsOnly(customer.EconomicCode), DigitsOnly(billingMetaFromLoc.Item2))
            : string.Empty;
        var buyerCompanyNationalId = isLegalInvoice
            ? FirstNonEmpty(DigitsOnly(bi?.CompanyNationalId ?? bi?.NationalId), DigitsOnly(customer.NationalId), DigitsOnly(billingMetaFromLoc.Item3))
            : string.Empty;
        var buyerRegistrationNumber = isLegalInvoice
            ? FirstNonEmpty(DigitsOnly(bi?.RegistrationNumber), DigitsOnly(customer.RegistrationNumber), DigitsOnly(billingMetaFromLoc.Item4))
            : string.Empty;
        var buyerLandlinePhone = isLegalInvoice
            ? FirstNonEmpty(DigitsOnly(bi?.LandlinePhone), DigitsOnly(customer.Fax), DigitsOnly(billingLocationSource?.LandlinePhone))
            : FirstNonEmpty(DigitsOnly(bi?.LandlinePhone), DigitsOnly(billingLocationSource?.LandlinePhone));

        // Strict Iranian Tax & Legal Compliance Validation for Bill-To
        if (!string.IsNullOrWhiteSpace(buyerNationalCode) && !Regex.IsMatch(buyerNationalCode, @"^\d{10}$"))
            return BadRequest(new { message = "کد ملی خریدار باید دقیقاً ۱۰ رقم باشد." });

        if (isLegalInvoice)
        {
            if (string.IsNullOrWhiteSpace(buyerCompany))
                return BadRequest(new { message = "برای صدور فاکتور رسمی حقوقی، وارد کردن نام شرکت یا سازمان الزامی است." });

            if (string.IsNullOrWhiteSpace(buyerEconomicCode) && string.IsNullOrWhiteSpace(buyerCompanyNationalId))
                return BadRequest(new { message = "برای صدور فاکتور رسمی حقوقی، وارد کردن شناسه ملی شرکت یا کد اقتصادی الزامی است." });

            if (!string.IsNullOrWhiteSpace(buyerCompanyNationalId) && !Regex.IsMatch(buyerCompanyNationalId, @"^\d{11}$"))
                return BadRequest(new { message = "شناسه ملی شرکت باید دقیقاً ۱۱ رقم باشد." });

            if (!string.IsNullOrWhiteSpace(buyerEconomicCode) && !Regex.IsMatch(buyerEconomicCode, @"^\d{8,14}$"))
                return BadRequest(new { message = "کد اقتصادی باید بین ۸ تا ۱۴ رقم باشد." });
        }

        // Resolve Bill-To postal address (explicit billing address -> saved legal address -> shipping address location)
        var billProvince = FirstNonEmpty(
            bi?.Province,
            billingLocationSource?.County,
            isLegalInvoice ? customerLegalProvince : string.Empty,
            sourceShippingAddress.County);
        var billCity = FirstNonEmpty(
            bi?.City,
            billingLocationSource?.City,
            isLegalInvoice ? customer.City : string.Empty,
            sourceShippingAddress.City,
            "تهران");
        var billAddress1 = FirstNonEmpty(
            bi?.Address1,
            billingLocationSource?.Address1,
            isLegalInvoice ? customer.StreetAddress : string.Empty,
            sourceShippingAddress.Address1);
        var billAddress2 = FirstNonEmpty(
            bi?.Address2,
            billingLocationSource?.Address2,
            isLegalInvoice && !string.IsNullOrWhiteSpace(customer.StreetAddress) ? string.Empty : sourceShippingAddress.Address2);
        var billZip = FirstNonEmpty(
            DigitsOnly(bi?.ZipPostalCode),
            DigitsOnly(billingLocationSource?.ZipPostalCode),
            isLegalInvoice ? DigitsOnly(customer.ZipPostalCode) : string.Empty,
            DigitsOnly(sourceShippingAddress.ZipPostalCode));

        if (!string.IsNullOrWhiteSpace(billZip) && !Regex.IsMatch(billZip, @"^\d{10}$"))
            return BadRequest(new { message = "کد پستی صورت‌حساب باید دقیقاً ۱۰ رقم باشد." });

        // Prepare immutable Shipping & Billing snapshot entities in memory first; insert ONLY after all stock/coupon/giftcard/wallet checks pass!
        var srcGeoMap = await LoadAddressGeoMapAsync(new[] { sourceShippingAddress.Id });
        var shipGeo = srcGeoMap.TryGetValue(sourceShippingAddress.Id, out var sg)
            ? sg
            : NormalizeGeoCoords(shipInput?.Latitude, shipInput?.Longitude);

        var shippingAddress = new Address
        {
            FirstName = sourceShippingAddress.FirstName ?? string.Empty,
            LastName = sourceShippingAddress.LastName ?? string.Empty,
            Email = sourceShippingAddress.Email ?? string.Empty,
            PhoneNumber = sourceShippingAddress.PhoneNumber ?? string.Empty,
            LandlinePhone = sourceShippingAddress.LandlinePhone ?? string.Empty,
            County = sourceShippingAddress.County ?? string.Empty,
            City = string.IsNullOrWhiteSpace(sourceShippingAddress.City) ? "تهران" : sourceShippingAddress.City,
            Address1 = sourceShippingAddress.Address1 ?? string.Empty,
            Address2 = sourceShippingAddress.Address2 ?? string.Empty,
            ZipPostalCode = sourceShippingAddress.ZipPostalCode ?? string.Empty,
            Company = string.Empty,
            NationalCode = sourceShippingAddress.NationalCode ?? string.Empty,
            CustomAttributes = string.Empty,
            CreatedOnUtc = DateTime.UtcNow
        };

        var billingAddress = new Address
        {
            FirstName = buyerFirstName,
            LastName = buyerLastName,
            Email = buyerEmail,
            PhoneNumber = buyerPhone,
            LandlinePhone = buyerLandlinePhone,
            County = billProvince,
            City = billCity,
            Address1 = billAddress1,
            Address2 = billAddress2,
            ZipPostalCode = billZip,
            Company = isLegalInvoice ? buyerCompany : string.Empty,
            NationalCode = buyerNationalCode,
            CustomAttributes = string.Empty,
            CreatedOnUtc = DateTime.UtcNow
        };

        await OrderPlacementLock.WaitAsync();
        try
        {

        var billingSnapshot = new OrderBillingSnapshot
        {
            BuyerType = effectiveBuyerType,
            LegalInvoice = isLegalInvoice,
            FirstName = buyerFirstName,
            LastName = buyerLastName,
            FullName = $"{buyerFirstName} {buyerLastName}".Trim(),
            Phone = buyerPhone,
            LandlinePhone = buyerLandlinePhone,
            Email = buyerEmail,
            NationalCode = buyerNationalCode,
            Company = buyerCompany,
            EconomicCode = buyerEconomicCode,
            CompanyNationalId = buyerCompanyNationalId,
            RegistrationNumber = buyerRegistrationNumber,
            Province = billProvince,
            City = billCity,
            Address1 = billAddress1,
            Address2 = billAddress2,
            ZipPostalCode = billZip,
            CapturedAtUtc = DateTime.UtcNow
        };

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

        var nowDiscUtc = DateTime.UtcNow;
        var activeSkuDiscounts = (await _discountRepository.GetAllAsync(
            q => q.Where(d => d.IsActive && !d.RequiresCouponCode && d.DiscountTypeId == (int)DiscountType.AssignedToSkus)))
            .Where(d => (!d.StartDateUtc.HasValue || d.StartDateUtc.Value <= nowDiscUtc)
                     && (!d.EndDateUtc.HasValue || d.EndDateUtc.Value >= nowDiscUtc))
            .ToDictionary(d => d.Id);
        var skuDiscountMappings = activeSkuDiscounts.Count > 0 && productIds.Count > 0
            ? (await _discountProductMappingRepository.GetAllAsync(
                q => q.Where(m => productIds.Contains(m.EntityId))))
                .Where(m => activeSkuDiscounts.ContainsKey(m.DiscountId))
                .GroupBy(m => m.EntityId)
                .ToDictionary(g => g.Key, g => g.Select(x => activeSkuDiscounts[x.DiscountId]).ToList())
            : new Dictionary<int, List<Discount>>();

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

            decimal mappedDisc = 0m;
            if (p.Price > 0m && skuDiscountMappings.TryGetValue(p.Id, out var dList))
            {
                foreach (var d in dList)
                {
                    var amt = d.UsePercentage
                        ? Math.Round(p.Price * d.DiscountPercentage / 100m, 0, MidpointRounding.AwayFromZero)
                        : d.DiscountAmount;
                    if (d.UsePercentage && d.MaximumDiscountAmount.HasValue && d.MaximumDiscountAmount.Value > 0 && amt > d.MaximumDiscountAmount.Value)
                        amt = d.MaximumDiscountAmount.Value;
                    if (amt > mappedDisc) mappedDisc = amt;
                }
                mappedDisc = Math.Min(p.Price, mappedDisc);
            }

            // Recompute LIVE price from current product price, active discount, and validated variant adjustments (never trust stale CurrentPrice!)
            var discountedBasePrice = mappedDisc > 0m ? Math.Max(0m, p.Price - mappedDisc) : p.Price;
            decimal liveVariantAdj = 0m;
            if (valueIds.Count > 0)
            {
                var validProdMappings = (await _productAttributeMappingRepository.GetAllAsync(
                    q => q.Where(m => m.ProductId == p.Id))).Select(m => m.Id).ToHashSet();
                foreach (var vid in valueIds)
                {
                    if (attrValuesMap.TryGetValue(vid, out var av) && validProdMappings.Contains(av.ProductAttributeMappingId))
                    {
                        liveVariantAdj += av.PriceAdjustmentUsePercentage
                            ? p.Price * av.PriceAdjustment / 100m
                            : av.PriceAdjustment;
                    }
                }
            }
            var unitPrice = matchedCombo?.OverriddenPrice.HasValue == true && matchedCombo.OverriddenPrice.Value > 0
                ? matchedCombo.OverriddenPrice.Value
                : Math.Max(0m, discountedBasePrice + liveVariantAdj);

            if (unitPrice <= 0m)
                return BadRequest(new { message = $"قیمت محصول «{p.Name}» نامعتبر است و امکان ثبت سفارش وجود ندارد." });

            var baseOldPrice = matchedCombo?.OldPrice.HasValue == true && matchedCombo.OldPrice.Value > 0
                ? matchedCombo.OldPrice.Value
                : (mappedDisc > 0m ? Math.Max(p.OldPrice, p.Price) : p.OldPrice);
            var oldPrice = baseOldPrice > unitPrice ? baseOldPrice : unitPrice;

            var attrDesc = string.Join(" / ", valueIds
                .Where(id => attrValuesMap.ContainsKey(id))
                .Select(id => attrValuesMap[id].Name)
                .Where(n => !string.IsNullOrWhiteSpace(n)));

            subtotal += unitPrice * item.Quantity;
            productDiscountTotal += (oldPrice - unitPrice) * item.Quantity;
            preparedItems.Add((item, p, matchedCombo, unitPrice, oldPrice, attrDesc));
        }

        // Shipping fee resolved dynamically from Admin shipping methods / weight rules / provincial restrictions
        var totalOrderWeight = preparedItems.Sum(x => x.Product.Weight * x.Cart.Quantity);
        var availableShipMethods = await LoadDynamicShippingMethodsAsync(shippingAddress.County, shippingAddress.City, subtotal, totalOrderWeight);
        var shipOption = availableShipMethods.FirstOrDefault(s =>
            string.Equals(s.Id, request.ShippingMethodId, StringComparison.OrdinalIgnoreCase))
            ?? availableShipMethods.FirstOrDefault()
            ?? ShippingMethods[0];
        if (shipOption.TehranOnly && !IsTehranDestination(shippingAddress.County, shippingAddress.City))
            return BadRequest(new { message = "روش «اکسپرس ویژه تهران» فقط برای آدرس‌های استان تهران قابل انتخاب است." });
        var shippingCost = shipOption.Cost;
        var pickupInStore = shipOption.Id == "pickup";

        // Non-destructively sync newly entered Bill-To buyer fields to Customer (Admin Panel)
        // without EVER erasing the other identity (Individual vs Legal coexist independently!).
        if (bi != null)
        {
            if (!string.IsNullOrWhiteSpace(bi.FirstName))
                customer.Firstname = bi.FirstName.Trim();
            if (!string.IsNullOrWhiteSpace(bi.LastName))
                customer.Lastname = bi.LastName.Trim();
            var cleanBiNat = DigitsOnly(bi.NationalCode);
            if (!string.IsNullOrWhiteSpace(cleanBiNat))
                customer.NationalCode = cleanBiNat;
            if (isLegalInvoice)
            {
                if (!string.IsNullOrWhiteSpace(bi.Company))
                    customer.Company = bi.Company.Trim();
                var cleanBiEco = DigitsOnly(bi.EconomicCode);
                if (!string.IsNullOrWhiteSpace(cleanBiEco))
                    customer.EconomicCode = cleanBiEco;
                var cleanBiCompNat = DigitsOnly(bi.CompanyNationalId ?? bi.NationalId);
                if (!string.IsNullOrWhiteSpace(cleanBiCompNat))
                    customer.NationalId = cleanBiCompNat;
                var cleanBiReg = DigitsOnly(bi.RegistrationNumber);
                if (!string.IsNullOrWhiteSpace(cleanBiReg))
                    customer.RegistrationNumber = cleanBiReg;
                var cleanBiLand = DigitsOnly(bi.LandlinePhone);
                if (!string.IsNullOrWhiteSpace(cleanBiLand))
                    customer.Fax = cleanBiLand;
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
        Discount? appliedCoupon = null;
        decimal couponDiscount = 0m;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var (discount, amount, error) = await EvaluateCouponAsync(request.CouponCode, subtotal, customer.Id);
            if (discount == null)
                return BadRequest(new { message = error });
            appliedCoupon = discount;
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
                    m.Category == "online_gateway" &&
                    (m.Id.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                     m.ProviderType.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                     m.SystemName.Equals(gateway, StringComparison.OrdinalIgnoreCase)));

            selectedConfig ??= activeMethods.FirstOrDefault(m => m.Category == "online_gateway" && m.IsDefault)
                ?? activeMethods.FirstOrDefault(m => m.Category == "online_gateway");
        }
        else if (paymentMethod == "installment" || paymentMethod == "bnpl")
        {
            if (!string.IsNullOrWhiteSpace(gateway))
                selectedConfig = activeMethods.FirstOrDefault(m =>
                    m.Category == "installment" &&
                    (m.Id.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                     m.ProviderType.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                     m.SystemName.Equals(gateway, StringComparison.OrdinalIgnoreCase)));

            selectedConfig ??= activeMethods.FirstOrDefault(m => m.Category == "installment" && m.IsDefault)
                ?? activeMethods.FirstOrDefault(m => m.Category == "installment");
        }
        else
        {
            selectedConfig = activeMethods.FirstOrDefault(m =>
                m.Id.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase) ||
                m.ProviderType.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase) ||
                m.SystemName.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase));

            if (selectedConfig == null && !string.IsNullOrWhiteSpace(gateway))
                selectedConfig = activeMethods.FirstOrDefault(m =>
                    m.Id.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                    m.ProviderType.Equals(gateway, StringComparison.OrdinalIgnoreCase) ||
                    m.SystemName.Equals(gateway, StringComparison.OrdinalIgnoreCase));
        }

        // Enforce Min/Max order amount rules configured in Admin Panel for IPG & BNPL gateways
        if (selectedConfig != null)
        {
            if (selectedConfig.MinOrderAmount.HasValue && orderTotal < selectedConfig.MinOrderAmount.Value)
                return BadRequest(new { message = $"حداقل مبلغ مجاز برای پرداخت با «{selectedConfig.Title}» برابر {selectedConfig.MinOrderAmount.Value:N0} تومان است." });

            if (selectedConfig.MaxOrderAmount.HasValue && orderTotal > selectedConfig.MaxOrderAmount.Value)
                return BadRequest(new { message = $"حداکثر مبلغ مجاز برای پرداخت با «{selectedConfig.Title}» برابر {selectedConfig.MaxOrderAmount.Value:N0} تومان است." });
        }

        var commissionFee = (selectedConfig != null && selectedConfig.CommissionPercent > 0m)
            ? Math.Round(orderTotal * selectedConfig.CommissionPercent / 100m, 0, MidpointRounding.AwayFromZero)
            : 0m;
        var paymentAdditionalFee = (selectedConfig?.AdditionalFee ?? 0m) + commissionFee;
        var orderTotalWithFee = orderTotal + paymentAdditionalFee;

        var isSandboxRedirect = selectedConfig != null &&
            (selectedConfig.ProviderType.Equals("sandbox", StringComparison.OrdinalIgnoreCase) ||
             (selectedConfig.Category == "online_gateway" && selectedConfig.IsSandbox) ||
             (selectedConfig.Category == "installment" && selectedConfig.IsSandbox));

        string paymentSystemName;
        int paymentStatusId;
        int orderStatusId;

        if (selectedConfig != null)
        {
            paymentSystemName = selectedConfig.SystemName;
            var isConfigWallet = string.Equals(selectedConfig.SystemName, "Payments.Wallet", StringComparison.OrdinalIgnoreCase)
                || string.Equals(selectedConfig.ProviderType, "wallet", StringComparison.OrdinalIgnoreCase);

            if (isConfigWallet)
            {
                paymentStatusId = 30; // Paid via verified wallet balance check below
                orderStatusId = 20;   // Processing
            }
            else
            {
                // Online IPGs, BNPL gateways (both Sandbox & Live), and Offline methods NEVER auto-mark Paid without verified settlement!
                paymentStatusId = 10; // Pending
                orderStatusId = 10;   // Pending
            }
        }
        else
        {
            (paymentSystemName, paymentStatusId, orderStatusId) = paymentMethod switch
            {
                "cod" => ("Payments.CashOnDelivery", 10, 10),
                "bank_transfer" => ("Payments.BankTransfer", 10, 10),
                "wallet" => ("Payments.Wallet", 30, 20),
                "snapppay" => ("Payments.SnappPay", 10, 10),
                "digipay" => ("Payments.DigiPay", 10, 10),
                "torobpay" => ("Payments.TorobPay", 10, 10),
                _ => gateway == "saman"
                    ? ("Payments.SamanKish", 10, 10)
                    : ("Payments.BehpardakhtMellat", 10, 10)
            };
        }

        var isWalletPayment = string.Equals(paymentSystemName, "Payments.Wallet", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(paymentMethod, "wallet", StringComparison.OrdinalIgnoreCase);

        var currentWalletBalance = 0m;
        if (isWalletPayment)
        {
            var latestWallet = (await _walletHistoryRepository.GetAllAsync(
                q => q.Where(w => w.CustomerId == customer.Id)))
                .OrderByDescending(w => w.CreatedOnUtc)
                .ThenByDescending(w => w.Id)
                .FirstOrDefault();
            currentWalletBalance = latestWallet?.Balance ?? 0m;
            if (orderTotalWithFee > currentWalletBalance)
            {
                return BadRequest(new
                {
                    message = $"موجودی کیف پول شما ({currentWalletBalance:N0} تومان) برای پرداخت مبلغ {orderTotalWithFee:N0} تومان کافی نیست. لطفاً ابتدا کیف پول خود را شارژ کنید."
                });
            }
        }

        var now = DateTime.UtcNow;
        var customOrderNumber = $"DT-{now:yyyyMMdd}-{RandomNumberGenerator.GetInt32(100000, 999999)}";
        var tokenPrefix = selectedConfig?.Category == "installment" ? "BNPL-" : "SBX-";
        var sandboxToken = isSandboxRedirect ? $"{tokenPrefix}{Guid.NewGuid():N}"[..16].ToUpperInvariant() : null;
        var directTxCode = (!isSandboxRedirect && paymentStatusId == 30)
            ? $"TX-{RandomNumberGenerator.GetInt32(10000000, 99999999)}"
            : null;

        var paymentMeta = OrderPaymentMeta.FromConfig(
            selectedConfig,
            paymentSystemName,
            TranslatePaymentMethod(paymentSystemName),
            orderTotalWithFee,
            sandboxToken);
        if (!isSandboxRedirect && paymentStatusId == 30)
            paymentMeta.SettledOnUtc = now;

        var notesParts = new List<string>();
        notesParts.Add($"روش پرداخت: {paymentMeta.CategoryLabel} ({paymentMeta.Title})" +
            (paymentMeta.Category == "installment" ? $" - {paymentMeta.InstallmentCount} قسط" : string.Empty));
        notesParts.Add($"نوع فاکتور: {(isLegalInvoice ? "حقوقی (رسمی)" : "حقیقی")}");
        if (isLegalInvoice && !string.IsNullOrWhiteSpace(buyerCompany))
            notesParts.Add($"خریدار حقوقی: {buyerCompany}");
        if (!string.IsNullOrWhiteSpace(request.DeliveryDate))
            notesParts.Add($"بازه تحویل: {request.DeliveryDate.Trim()}");
        if (!string.IsNullOrWhiteSpace(request.ShippingNotes))
            notesParts.Add($"توضیحات ارسال: {request.ShippingNotes.Trim()}");
        if (appliedGiftCard != null && giftCardApplied > 0)
            notesParts.Add($"کارت هدیه {appliedGiftCard.GiftCardCouponCode}: {giftCardApplied:N0} تومان");
        if (upsellExtraDiscount > 0)
            notesParts.Add($"تخفیف ۵٪ کالای مکمل: {upsellExtraDiscount:N0} تومان");

        // All stock, coupon, gift-card, shipping, and wallet validations have passed — persist immutable address snapshots now!
        shippingAddress = await InsertUnmappedAddressAsync(shippingAddress);
        if (shipGeo.HasValue)
            await SaveAddressGeoAsync(shippingAddress.Id, shipGeo.Value.Lat, shipGeo.Value.Lng);
        billingAddress = await InsertUnmappedAddressAsync(billingAddress);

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
            LegalInvoice = isLegalInvoice,
            OrderStatusId = orderStatusId,
            ShippingStatusId = pickupInStore ? 10 : 20,
            PaymentStatusId = paymentStatusId,
            PaymentMethodSystemName = paymentSystemName,
            AuthorizationTransactionId = sandboxToken ?? directTxCode,
            AuthorizationTransactionCode = directTxCode,
            CustomerCurrencyCode = "IRR",
            CurrencyRate = 1m,
            CustomerTaxDisplayTypeId = 0,
            VatNumber = isLegalInvoice ? FirstNonEmpty(buyerEconomicCode, buyerCompanyNationalId) : buyerNationalCode,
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

        // Deduct wallet credit if paid via Payments.Wallet (immediately visible in Admin -> Customers -> Wallet)
        if (isWalletPayment && orderTotalWithFee > 0m)
        {
            var remainingWallet = Math.Max(0m, currentWalletBalance - orderTotalWithFee);
            await _walletHistoryRepository.InsertAsync(new WalletHistory
            {
                StoreId = 1,
                CustomerId = customer.Id,
                TransactionTypeId = (int)WalletTransactionType.OrderPayment,
                Amount = -orderTotalWithFee,
                Balance = remainingWallet,
                OrderId = order.Id,
                Description = $"پرداخت سفارش {customOrderNumber}",
                AdminComment = string.Empty,
                CreatedOnUtc = now
            }, publishEvent: false);
        }

        // Freeze immutable Bill-To tax/legal snapshot onto the Order in GenericAttribute
        await _genericAttributeRepository.InsertAsync(new GenericAttribute
        {
            EntityId = order.Id,
            KeyGroup = OrderBillingSnapshot.OrderKeyGroup,
            Key = OrderBillingSnapshot.GenericAttributeKey,
            Value = billingSnapshot.Serialize(),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        }, publishEvent: false);

        // Freeze structured Online IPG / BNPL Installment payment metadata onto the Order
        await _genericAttributeRepository.InsertAsync(new GenericAttribute
        {
            EntityId = order.Id,
            KeyGroup = OrderPaymentMeta.OrderKeyGroup,
            Key = OrderPaymentMeta.GenericAttributeKey,
            Value = paymentMeta.Serialize(),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        }, publishEvent: false);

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

        // Record DiscountUsageHistory if a coupon was applied
        if (appliedCoupon != null && couponDiscount > 0m)
        {
            await _discountUsageRepository.InsertAsync(new DiscountUsageHistory
            {
                DiscountId = appliedCoupon.Id,
                OrderId = order.Id,
                CreatedOnUtc = now
            }, publishEvent: false);
        }

        // Credit earned RewardPointsHistory ONLY when order is paid (unpaid COD/Pending orders earn points upon payment!)
        if (earnedPoints > 0 && paymentStatusId == 30)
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
                image = await ResolveProductImageAsync(entry.Product),
                isGift = false
            });

            // Attach free GiftProduct OrderItems linked to this main product (ProductId1 -> ProductId2)
            var giftMappingsForEntry = (await _giftProductRepository.GetAllAsync(
                q => q.Where(gp => gp.ProductId1 == entry.Product.Id).OrderBy(gp => gp.DisplayOrder).ThenBy(gp => gp.Id)))
                .ToList();
            if (giftMappingsForEntry.Count > 0)
            {
                var giftProdIds = giftMappingsForEntry.Select(g => g.ProductId2).Distinct().ToList();
                var giftProdLookup = (await _productRepository.GetAllAsync(
                    q => q.Where(p => giftProdIds.Contains(p.Id) && !p.Deleted && p.Published),
                    includeDeleted: false)).ToDictionary(p => p.Id);

                foreach (var gm in giftMappingsForEntry)
                {
                    if (!giftProdLookup.TryGetValue(gm.ProductId2, out var gp))
                        continue;

                    var giftOi = new OrderItem
                    {
                        OrderItemGuid = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductId = gp.Id,
                        Quantity = entry.Cart.Quantity,
                        UnitPriceInclTax = 0m,
                        UnitPriceExclTax = 0m,
                        PriceInclTax = 0m,
                        PriceExclTax = 0m,
                        DiscountAmountInclTax = gp.Price * entry.Cart.Quantity,
                        DiscountAmountExclTax = gp.Price * entry.Cart.Quantity,
                        OriginalProductCost = gp.ProductCost,
                        AttributeDescription = $"هدیه رایگان همراه با {entry.Product.Name}",
                        AttributesXml = string.Empty,
                        DownloadCount = 0,
                        IsDownloadActivated = false
                    };
                    await _orderItemRepository.InsertAsync(giftOi, publishEvent: false);

                    // Also deduct stock for tracked GiftProduct items
                    if (gp.ManageInventoryMethodId == 1 && gp.StockQuantity > 0)
                    {
                        gp.StockQuantity = Math.Max(0, gp.StockQuantity - entry.Cart.Quantity);
                        await _productRepository.UpdateAsync(gp, publishEvent: false);
                    }

                    responseItems.Add(new
                    {
                        productId = gp.Id,
                        title = gp.Name,
                        sku = gp.Sku ?? string.Empty,
                        variantLabel = $"هدیه رایگان همراه با {entry.Product.Name}",
                        quantity = entry.Cart.Quantity,
                        unitPrice = 0m,
                        lineTotal = 0m,
                        image = await ResolveProductImageAsync(gp),
                        isGift = true
                    });
                }
            }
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
                paymentMethod = paymentMeta.Title,
                paymentGateway = paymentMeta.Title,
                paymentMethodId = paymentMeta.MethodId,
                paymentCategory = paymentMeta.Category,
                paymentCategoryLabel = paymentMeta.CategoryLabel,
                paymentProviderType = paymentMeta.ProviderType,
                paymentLogoUrl = paymentMeta.LogoUrl,
                installmentCount = paymentMeta.InstallmentCount,
                installmentAmount = paymentMeta.InstallmentAmount,
                bnplPurchaseType = paymentMeta.BnplPurchaseType,
                isSandboxPayment = paymentMeta.IsSandbox,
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
                legalInvoice = order.LegalInvoice ?? false,
                buyerType = billingSnapshot.BuyerType,
                billingInfo = billingSnapshot,
                address = MapAddressDto(shippingAddress, geo: shipGeo),
                shippingAddress = MapAddressDto(shippingAddress, geo: shipGeo),
                billingAddress = MapAddressDto(billingAddress, snapshot: billingSnapshot),
                items = responseItems
            }
        });
        }
        finally
        {
            OrderPlacementLock.Release();
        }
    }

    [HttpGet("/api/checkout/sandbox/{orderId:int}")]
    public async Task<IActionResult> GetSandboxSession(int orderId, [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new { message = "توکن درگاه پرداخت نامعتبر است." });

        var order = await _orderRepository.GetByIdAsync(orderId, includeDeleted: false);
        if (order == null || order.Deleted)
            return NotFound(new { message = "سفارش مورد نظر یافت نشد." });

        if (!await IsCallerAuthorizedForOrderAsync(order))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجاز به مشاهده نشست پرداخت این سفارش نیستید." });

        if (!string.Equals(order.AuthorizationTransactionId, token.Trim(), StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "توکن پرداخت با سفارش مطابقت ندارد." });

        var billingAddress = await _addressRepository.GetByIdAsync(order.BillingAddressId, includeDeleted: false);
        var items = await _orderItemRepository.GetAllAsync(
            q => q.Where(i => i.OrderId == order.Id),
            includeDeleted: false);

        var configured = await LoadConfiguredPaymentMethodsAsync();
        var methodCfg = configured.FirstOrDefault(m =>
            m.SystemName.Equals(order.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));

        var rawPayMeta = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderPaymentMeta.OrderKeyGroup
                && a.Key == OrderPaymentMeta.GenericAttributeKey
                && a.EntityId == order.Id)))
            .FirstOrDefault()?.Value;
        var payMeta = OrderPaymentMeta.Deserialize(rawPayMeta)
            ?? OrderPaymentMeta.FromConfig(methodCfg, order.PaymentMethodSystemName, TranslatePaymentMethod(order.PaymentMethodSystemName), order.OrderTotal, order.AuthorizationTransactionId);

        var shipAddr = order.ShippingAddressId.HasValue
            ? await _addressRepository.GetByIdAsync(order.ShippingAddressId.Value, includeDeleted: false)
            : billingAddress;

        return Ok(new
        {
            orderId = order.Id,
            orderNumber = order.CustomOrderNumber,
            amount = order.OrderTotal,
            amountInRials = Math.Round(order.OrderTotal * 10m),
            currency = "IRR",
            shippingCost = order.OrderShippingInclTax,
            shippingCostInRials = Math.Round(order.OrderShippingInclTax * 10m),
            shippingMethod = order.ShippingMethod ?? "ارسال استاندارد",
            merchantName = "فروشگاه تخصصی دای‌تک",
            merchantId = !string.IsNullOrWhiteSpace(methodCfg?.MerchantId) ? methodCfg.MerchantId : $"SANDBOX-{payMeta.ProviderType.ToUpperInvariant()}",
            gatewayTitle = payMeta.Title,
            paymentMethodId = payMeta.MethodId,
            paymentCategory = payMeta.Category,
            paymentCategoryLabel = payMeta.CategoryLabel,
            providerType = payMeta.ProviderType,
            logoUrl = payMeta.LogoUrl,
            installmentCount = payMeta.InstallmentCount,
            installmentAmount = payMeta.InstallmentAmount,
            installmentAmountInRials = Math.Round(payMeta.InstallmentAmount * 10m),
            bnplPurchaseType = payMeta.BnplPurchaseType,
            customerName = shipAddr != null ? $"{shipAddr.FirstName} {shipAddr.LastName}".Trim() : "مشتری دای‌تک",
            customerPhone = shipAddr?.PhoneNumber ?? billingAddress?.PhoneNumber ?? string.Empty,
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

        if (!await IsCallerAuthorizedForOrderAsync(order))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجاز به تایید پرداخت این سفارش نیستید." });

        if (!string.Equals(order.AuthorizationTransactionId, request.Token.Trim(), StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "توکن پرداخت نامعتبر است." });

        var payMetaAttr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderPaymentMeta.OrderKeyGroup
                && a.Key == OrderPaymentMeta.GenericAttributeKey
                && a.EntityId == order.Id)))
            .FirstOrDefault();
        var configured = await LoadConfiguredPaymentMethodsAsync();
        var methodCfg = configured.FirstOrDefault(m =>
            m.SystemName.Equals(order.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));

        // Block sandbox verification for non-sandbox gateways in Production!
        if (methodCfg != null && !methodCfg.IsSandbox && !_env.IsDevelopment())
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "تایید آزمایشی برای درگاه غیرسندباکس در محیط عملیاتی مجاز نیست." });
        var payMeta = OrderPaymentMeta.Deserialize(payMetaAttr?.Value)
            ?? OrderPaymentMeta.FromConfig(methodCfg, order.PaymentMethodSystemName, TranslatePaymentMethod(order.PaymentMethodSystemName), order.OrderTotal, order.AuthorizationTransactionId);

        var isSuccess = string.Equals(request.Status, "success", StringComparison.OrdinalIgnoreCase);

        if (isSuccess)
        {
            if (order.PaymentStatusId != 30)
            {
                var prefix = payMeta.Category == "installment" ? "BNPL" : "IPG";
                var refCode = $"{prefix}-{Random.Shared.Next(100000, 999999)}{Random.Shared.Next(100, 999)}";
                order.AuthorizationTransactionCode = refCode;
                order.AuthorizationTransactionResult = payMeta.Category == "installment"
                    ? $"BNPL Verified & Settled ({payMeta.Title} — {payMeta.InstallmentCount} installments)"
                    : (string.IsNullOrWhiteSpace(request.CardNumber)
                        ? $"Sandbox IPG Approved ({payMeta.Title})"
                        : $"Sandbox IPG Approved ({payMeta.Title}, Card: {request.CardNumber.Trim()})");
                order.PaymentStatusId = 30; // Paid
                order.OrderStatusId = 20;   // Processing
                order.PaidDateUtc = DateTime.UtcNow;
                await _orderRepository.UpdateAsync(order, publishEvent: false);

                payMeta.SettledOnUtc = order.PaidDateUtc;
                if (payMetaAttr != null)
                {
                    payMetaAttr.Value = payMeta.Serialize();
                    payMetaAttr.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
                    await _genericAttributeRepository.UpdateAsync(payMetaAttr, publishEvent: false);
                }

                // Credit earned loyalty points upon verified payment settlement
                if (!order.RewardPointsHistoryEntryId.HasValue)
                {
                    var (_, prevPts, _, calcPts) = await ComputeLoyaltyAsync(order.CustomerId, order.OrderSubtotalInclTax);
                    if (calcPts > 0)
                    {
                        var rph = new RewardPointsHistory
                        {
                            CustomerId = order.CustomerId,
                            StoreId = 1,
                            Points = calcPts,
                            PointsBalance = prevPts + calcPts,
                            ValidPoints = calcPts,
                            UsedAmount = 0m,
                            Message = $"امتیاز خرید سفارش {order.CustomOrderNumber}",
                            UsedWithOrder = order.OrderGuid,
                            CreatedOnUtc = DateTime.UtcNow
                        };
                        await _rewardPointsRepository.InsertAsync(rph, publishEvent: false);
                        order.RewardPointsHistoryEntryId = rph.Id;
                        await _orderRepository.UpdateAsync(order, publishEvent: false);
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message = payMeta.Category == "installment"
                    ? $"پرداخت اقساطی از طریق {payMeta.Title} با موفقیت تایید و تسویه شد."
                    : "پرداخت با موفقیت انجام شد.",
                orderId = order.Id,
                orderNumber = order.CustomOrderNumber,
                transactionCode = order.AuthorizationTransactionCode,
                amount = order.OrderTotal,
                amountInRials = Math.Round(order.OrderTotal * 10m),
                currency = "IRR",
                shippingCost = order.OrderShippingInclTax,
                paymentStatus = TranslatePaymentStatus(order.PaymentStatusId),
                orderStatus = TranslateOrderStatus(order.OrderStatusId),
                paymentMethod = payMeta.Title,
                paymentGateway = payMeta.Title,
                paymentMethodId = payMeta.MethodId,
                paymentCategory = payMeta.Category,
                paymentCategoryLabel = payMeta.CategoryLabel,
                paymentProviderType = payMeta.ProviderType,
                paymentLogoUrl = payMeta.LogoUrl,
                installmentCount = payMeta.InstallmentCount,
                installmentAmount = payMeta.InstallmentAmount
            });
        }
        else
        {
            order.AuthorizationTransactionResult = payMeta.Category == "installment"
                ? $"BNPL Cancelled / Failed ({payMeta.Title})"
                : "Sandbox Payment Cancelled / Failed";
            await _orderRepository.UpdateAsync(order, publishEvent: false);

            return Ok(new
            {
                success = false,
                message = "پرداخت ناموفق بود یا توسط کاربر لغو شد.",
                orderId = order.Id,
                orderNumber = order.CustomOrderNumber,
                paymentStatus = TranslatePaymentStatus(order.PaymentStatusId),
                paymentMethod = payMeta.Title,
                paymentCategory = payMeta.Category,
                paymentCategoryLabel = payMeta.CategoryLabel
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
        var orderAddressGeoMap = await LoadAddressGeoMapAsync(addressIds);

        var snapshotAttrs = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderBillingSnapshot.OrderKeyGroup
                && a.Key == OrderBillingSnapshot.GenericAttributeKey
                && orderIds.Contains(a.EntityId))))
            .ToDictionary(a => a.EntityId, a => OrderBillingSnapshot.Deserialize(a.Value));

        var paymentMetaAttrs = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderPaymentMeta.OrderKeyGroup
                && a.Key == OrderPaymentMeta.GenericAttributeKey
                && orderIds.Contains(a.EntityId))))
            .GroupBy(a => a.EntityId)
            .ToDictionary(g => g.Key, g => OrderPaymentMeta.Deserialize(g.Last().Value));

        var configuredPayMethods = await LoadConfiguredPaymentMethodsAsync();

        var allGuaranties = (await _guarantyRepository.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToList();
        var guarantyById = allGuaranties.ToDictionary(g => g.Id);
        var warrantyLabels = new Dictionary<int, string>();
        foreach (var g in allGuaranties)
        {
            if (string.IsNullOrWhiteSpace(g.Name)) continue;
            var gName = g.Name.Trim();
            if (g.ParentId.HasValue && guarantyById.TryGetValue(g.ParentId.Value, out var par) && !string.IsNullOrWhiteSpace(par.Name))
            {
                var pName = par.Name.Trim();
                var full = gName.Contains(pName, StringComparison.OrdinalIgnoreCase) ? gName : $"{gName} ({pName})";
                warrantyLabels[g.Id] = full.StartsWith("گارانتی") ? full : $"گارانتی {full}";
            }
            else
            {
                warrantyLabels[g.Id] = gName.StartsWith("گارانتی") ? gName : $"گارانتی {gName}";
            }
        }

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
                    var itemWarranty = p?.GuarantyId.HasValue == true && warrantyLabels.TryGetValue(p.GuarantyId.Value, out var wLabel)
                        ? wLabel
                        : "گارانتی خدمات ۲۴ ماهه دای‌تک";
                    mappedItems.Add(new
                    {
                        id = oi.Id,
                        productId = oi.ProductId,
                        title = p?.Name ?? $"محصول #{oi.ProductId}",
                        warranty = itemWarranty,
                        variantLabel = oi.AttributeDescription ?? string.Empty,
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPriceInclTax,
                        discountAmount = oi.DiscountAmountInclTax,
                        lineTotal = oi.PriceInclTax,
                        image = p != null ? await ResolveProductImageAsync(p) : "/images/blog1.png"
                    });
                }
            }

            addressesById.TryGetValue(o.BillingAddressId, out var billAddr);
            var shipId = o.ShippingAddressId ?? o.PickupAddressId ?? o.BillingAddressId;
            addressesById.TryGetValue(shipId, out var shipAddr);
            snapshotAttrs.TryGetValue(o.Id, out var snap);

            var orderIsLegal = o.LegalInvoice ?? (snap?.LegalInvoice ?? !string.IsNullOrWhiteSpace(billAddr?.Company));
            var effectiveSnap = snap ?? (billAddr != null
                ? new OrderBillingSnapshot
                {
                    BuyerType = orderIsLegal ? "legal" : "individual",
                    LegalInvoice = orderIsLegal,
                    FirstName = billAddr.FirstName ?? string.Empty,
                    LastName = billAddr.LastName ?? string.Empty,
                    FullName = $"{billAddr.FirstName} {billAddr.LastName}".Trim(),
                    Phone = billAddr.PhoneNumber ?? string.Empty,
                    LandlinePhone = billAddr.LandlinePhone ?? string.Empty,
                    Email = billAddr.Email ?? string.Empty,
                    NationalCode = billAddr.NationalCode ?? string.Empty,
                    Company = billAddr.Company ?? string.Empty,
                    EconomicCode = ParseBuyerMetadata(billAddr).EconomicCode,
                    CompanyNationalId = ParseBuyerMetadata(billAddr).CompanyNationalId,
                    RegistrationNumber = ParseBuyerMetadata(billAddr).RegistrationNumber,
                    Province = billAddr.County ?? string.Empty,
                    City = billAddr.City ?? string.Empty,
                    Address1 = billAddr.Address1 ?? string.Empty,
                    Address2 = billAddr.Address2 ?? string.Empty,
                    ZipPostalCode = billAddr.ZipPostalCode ?? string.Empty,
                    CapturedAtUtc = o.CreatedOnUtc
                }
                : null);

            paymentMetaAttrs.TryGetValue(o.Id, out var payMeta);
            if (payMeta == null)
            {
                var matchedCfg = configuredPayMethods.FirstOrDefault(m =>
                    m.SystemName.Equals(o.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));
                payMeta = OrderPaymentMeta.FromConfig(
                    matchedCfg,
                    o.PaymentMethodSystemName,
                    TranslatePaymentMethod(o.PaymentMethodSystemName),
                    o.OrderTotal,
                    o.AuthorizationTransactionId);
            }

            result.Add(new
            {
                id = o.Id,
                orderNumber = o.CustomOrderNumber,
                createdOnUtc = o.CreatedOnUtc,
                paidDateUtc = o.PaidDateUtc,
                orderStatusId = o.OrderStatusId,
                orderStatus = TranslateOrderStatus(o.OrderStatusId),
                paymentStatusId = o.PaymentStatusId,
                paymentStatus = TranslatePaymentStatus(o.PaymentStatusId),
                shippingStatus = TranslateShippingStatus(o.ShippingStatusId),
                shippingMethod = o.ShippingMethod ?? string.Empty,
                paymentMethod = payMeta.Title,
                paymentGateway = payMeta.Title,
                paymentMethodId = payMeta.MethodId,
                paymentCategory = payMeta.Category,
                paymentCategoryLabel = payMeta.CategoryLabel,
                paymentProviderType = payMeta.ProviderType,
                paymentLogoUrl = payMeta.LogoUrl,
                installmentCount = payMeta.InstallmentCount,
                installmentAmount = payMeta.InstallmentAmount,
                bnplPurchaseType = payMeta.BnplPurchaseType,
                isSandboxPayment = payMeta.IsSandbox,
                transactionCode = o.AuthorizationTransactionCode ?? string.Empty,
                subtotal = o.OrderSubtotalInclTax,
                shippingCost = o.OrderShippingInclTax,
                productDiscount = o.OrderSubTotalDiscountInclTax,
                couponDiscount = o.OrderDiscount,
                clubDiscount = o.CustomerClubDiscount,
                discount = o.OrderSubTotalDiscountInclTax + o.OrderDiscount + o.CustomerClubDiscount,
                total = o.OrderTotal,
                legalInvoice = orderIsLegal,
                buyerType = effectiveSnap?.BuyerType ?? (orderIsLegal ? "legal" : "individual"),
                billingInfo = effectiveSnap,
                billingAddress = billAddr != null ? MapAddressDto(billAddr, snapshot: effectiveSnap, geo: orderAddressGeoMap.TryGetValue(billAddr.Id, out var bg) ? bg : null) : null,
                shippingAddress = shipAddr != null ? MapAddressDto(shipAddr, geo: orderAddressGeoMap.TryGetValue(shipAddr.Id, out var shg) ? shg : null) : null,
                itemsCount = mappedItems.Count,
                items = mappedItems
            });
        }

        return Ok(new { orders = result });
    }

    private static string ValidateRecipientAddressInput(CreateAddressRequest input)
    {
        var firstName = (input.FirstName ?? string.Empty).Trim();
        var phone = DigitsOnly(input.PhoneNumber);
        var address1 = (input.Address1 ?? string.Empty).Trim();
        var zip = DigitsOnly(input.ZipPostalCode);
        var natCode = DigitsOnly(input.NationalCode);

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address1))
            return "نام تحویل‌گیرنده، شماره تماس و نشانی پستی الزامی است.";

        var buyerType = string.Equals(input.BuyerType?.Trim(), "legal", StringComparison.OrdinalIgnoreCase)
            ? "legal"
            : "individual";
        if (buyerType == "legal" && string.IsNullOrWhiteSpace(input.Company))
            return "برای خریدار حقوقی، وارد کردن نام شرکت یا سازمان الزامی است.";

        if (!string.IsNullOrWhiteSpace(zip) && !Regex.IsMatch(zip, @"^\d{10}$"))
            return "کد پستی باید دقیقاً ۱۰ رقم باشد.";

        if (!string.IsNullOrWhiteSpace(natCode) && !Regex.IsMatch(natCode, @"^\d{10}$"))
            return "کد ملی تحویل‌گیرنده باید دقیقاً ۱۰ رقم باشد.";

        return string.Empty;
    }

    private static Address BuildAddressEntity(Customer customer, CreateAddressRequest input)
    {
        var addr = new Address { CreatedOnUtc = DateTime.UtcNow };
        ApplyAddressUpdates(addr, customer, input);
        return addr;
    }

    private static void ApplyAddressUpdates(Address addr, Customer customer, CreateAddressRequest input)
    {
        var buyerType = string.Equals(input.BuyerType?.Trim(), "legal", StringComparison.OrdinalIgnoreCase)
            ? "legal"
            : "individual";

        addr.FirstName = (input.FirstName ?? string.Empty).Trim();
        addr.LastName = (input.LastName ?? string.Empty).Trim();
        addr.Email = (input.Email ?? customer.Email ?? string.Empty).Trim();
        addr.PhoneNumber = DigitsOnly(input.PhoneNumber);
        addr.LandlinePhone = DigitsOnly(input.LandlinePhone);
        addr.City = string.IsNullOrWhiteSpace(input.City) ? "تهران" : input.City.Trim();
        addr.County = (input.Province ?? string.Empty).Trim();
        addr.Address1 = (input.Address1 ?? string.Empty).Trim();
        addr.Address2 = BuildAddress2(input.Address2, input.Plaque, input.Unit);
        addr.ZipPostalCode = DigitsOnly(input.ZipPostalCode);
        addr.Company = buyerType == "legal" ? (input.Company ?? string.Empty).Trim() : string.Empty;
        addr.NationalCode = DigitsOnly(input.NationalCode);
        addr.CustomAttributes = buyerType == "legal"
            ? SerializeBuyerMetadata(
                buyerType,
                DigitsOnly(input.EconomicCode),
                DigitsOnly(input.CompanyNationalId),
                DigitsOnly(input.RegistrationNumber))
            : string.Empty;
    }

    private async Task<Address> InsertUnmappedAddressAsync(Address addr)
    {
        await _addressRepository.InsertAsync(addr, publishEvent: false);
        return addr;
    }

    private async Task<Address> InsertCustomerAddressAsync(Customer customer, CreateAddressRequest input)
    {
        var addr = BuildAddressEntity(customer, input);
        await _addressRepository.InsertAsync(addr, publishEvent: false);
        await _customerAddressRepository.InsertAsync(new CustomerAddressMapping
        {
            CustomerId = customer.Id,
            AddressId = addr.Id
        }, publishEvent: false);
        if (input.Latitude.HasValue && input.Longitude.HasValue)
            await SaveAddressGeoAsync(addr.Id, input.Latitude, input.Longitude);
        return addr;
    }

    private static (double Lat, double Lng)? NormalizeGeoCoords(double? lat, double? lng)
    {
        if (!lat.HasValue || !lng.HasValue) return null;
        if (lat.Value is < -90 or > 90 || lng.Value is < -180 or > 180) return null;
        if (lat.Value == 0 && lng.Value == 0) return null;
        return (Math.Round(lat.Value, 6), Math.Round(lng.Value, 6));
    }

    private async Task SaveAddressGeoAsync(int addressId, double? lat, double? lng)
    {
        var geo = NormalizeGeoCoords(lat, lng);
        if (!geo.HasValue || addressId <= 0) return;

        var json = JsonConvert.SerializeObject(new { lat = geo.Value.Lat, lng = geo.Value.Lng });
        var existing = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == NeshanMapConfig.AddressKeyGroup
                && a.Key == NeshanMapConfig.AddressGeoAttributeKey
                && a.EntityId == addressId))).FirstOrDefault();

        if (existing == null)
        {
            await _genericAttributeRepository.InsertAsync(new GenericAttribute
            {
                EntityId = addressId,
                KeyGroup = NeshanMapConfig.AddressKeyGroup,
                Key = NeshanMapConfig.AddressGeoAttributeKey,
                Value = json,
                StoreId = 0,
                CreatedOrUpdatedDateUtc = DateTime.UtcNow
            }, publishEvent: false);
        }
        else
        {
            existing.Value = json;
            existing.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
            await _genericAttributeRepository.UpdateAsync(existing, publishEvent: false);
        }
    }

    private async Task<Dictionary<int, (double Lat, double Lng)>> LoadAddressGeoMapAsync(IEnumerable<int> addressIds)
    {
        var ids = addressIds.Where(id => id > 0).Distinct().ToList();
        var map = new Dictionary<int, (double Lat, double Lng)>();
        if (ids.Count == 0) return map;

        var attrs = await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == NeshanMapConfig.AddressKeyGroup
                && a.Key == NeshanMapConfig.AddressGeoAttributeKey
                && ids.Contains(a.EntityId)));

        foreach (var attr in attrs)
        {
            if (string.IsNullOrWhiteSpace(attr.Value)) continue;
            try
            {
                var obj = JsonConvert.DeserializeObject<Dictionary<string, double>>(attr.Value);
                if (obj != null && obj.TryGetValue("lat", out var lat) && obj.TryGetValue("lng", out var lng))
                {
                    var norm = NormalizeGeoCoords(lat, lng);
                    if (norm.HasValue)
                        map[attr.EntityId] = norm.Value;
                }
            }
            catch { }
        }

        return map;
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

    private static string DigitsOnly(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return Regex.Replace(ToAsciiDigits(input), @"[^\d]", "");
    }

    private static string FirstNonEmpty(params string?[] candidates)
    {
        foreach (var c in candidates)
        {
            if (!string.IsNullOrWhiteSpace(c))
                return c.Trim();
        }
        return string.Empty;
    }

    private static object MapAddressDto(Address a, bool isDefault = false, OrderBillingSnapshot? snapshot = null, (double Lat, double Lng)? geo = null)
    {
        var meta = ParseBuyerMetadata(a);
        var buyerType = snapshot?.BuyerType ?? meta.BuyerType;
        var economicCode = snapshot?.EconomicCode ?? meta.EconomicCode;
        var companyNationalId = snapshot?.CompanyNationalId ?? meta.CompanyNationalId;
        var registrationNumber = snapshot?.RegistrationNumber ?? meta.RegistrationNumber;

        return new
        {
            id = a.Id,
            isDefault,
            buyerType,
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
            economicCode,
            companyNationalId,
            registrationNumber,
            latitude = geo?.Lat,
            longitude = geo?.Lng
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
        "Payments.SnappPay" => "اسنپ‌پی (SnappPay)",
        "Payments.DigiPay" => "دیجی‌پی (DigiPay)",
        "Payments.TorobPay" => "ترب‌پی (TorobPay)",
        "Payments.CashOnDelivery" => "پرداخت در محل",
        "Payments.BankTransfer" => "کارت به کارت / حواله بانکی",
        _ => string.IsNullOrWhiteSpace(sysName) ? "پرداخت آنلاین اینترنتی" : sysName
    };

    public sealed class BnplEligibilityRequest
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("gatewayId")]
        public string? GatewayId { get; set; }
    }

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
        [property: JsonProperty("cost")] decimal Cost,
        [property: JsonProperty("tehranOnly")] bool TehranOnly = false);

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
        [JsonProperty("setAsDefault")]
        public bool? SetAsDefault { get; set; }
        [JsonProperty("saveToAddressBook")]
        public bool? SaveToAddressBook { get; set; }
        [JsonProperty("latitude")]
        public double? Latitude { get; set; }
        [JsonProperty("longitude")]
        public double? Longitude { get; set; }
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
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; } = string.Empty;
        [JsonProperty("company")]
        public string Company { get; set; } = string.Empty;
        [JsonProperty("economicCode")]
        public string EconomicCode { get; set; } = string.Empty;
        [JsonProperty("nationalId")]
        public string NationalId { get; set; } = string.Empty;
        [JsonProperty("companyNationalId")]
        public string CompanyNationalId { get; set; } = string.Empty;
        [JsonProperty("registrationNumber")]
        public string RegistrationNumber { get; set; } = string.Empty;
        [JsonProperty("landlinePhone")]
        public string LandlinePhone { get; set; } = string.Empty;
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
