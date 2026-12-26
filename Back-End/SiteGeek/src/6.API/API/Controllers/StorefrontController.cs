using API.Security;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Entities.Guaranties;
using Domain.Entities.Media;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Newtonsoft.Json;
using System.Xml.Linq;

namespace API.Controllers;

[ApiController]
public class StorefrontController : ControllerBase
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ShoppingCartItem> _cartRepository;
    private readonly IRepository<ProductReview> _reviewRepository;
    private readonly IRepository<Picture> _pictureRepository;
    private readonly IRepository<PictureBinary> _pictureBinaryRepository;
    private readonly IRepository<ProductPicture> _productPictureRepository;
    private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
    private readonly IRepository<ProductAttributeMapping> _productAttributeMappingRepository;
    private readonly IRepository<ProductAttributeCombination> _productAttributeCombinationRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<ProductReviewHelpfulness> _reviewHelpfulnessRepository;
    private readonly IRepository<Guaranty> _guarantyRepository;
    private readonly IRepository<CrossSellProduct> _crossSellRepository;
    private readonly IRepository<GiftProduct> _giftProductRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Discount> _discountRepository;
    private readonly IRepository<DiscountProductMapping> _discountProductMappingRepository;
    private readonly IConfiguration _configuration;

    public StorefrontController(
        IRepository<Customer> customerRepository,
        IRepository<Product> productRepository,
        IRepository<ShoppingCartItem> cartRepository,
        IRepository<ProductReview> reviewRepository,
        IRepository<Picture> pictureRepository,
        IRepository<PictureBinary> pictureBinaryRepository,
        IRepository<ProductPicture> productPictureRepository,
        IRepository<ProductAttributeValue> productAttributeValueRepository,
        IRepository<ProductAttributeMapping> productAttributeMappingRepository,
        IRepository<ProductAttributeCombination> productAttributeCombinationRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<ProductReviewHelpfulness> reviewHelpfulnessRepository,
        IRepository<Guaranty> guarantyRepository,
        IRepository<CrossSellProduct> crossSellRepository,
        IRepository<GiftProduct> giftProductRepository,
        IRepository<Setting> settingRepository,
        IRepository<Discount> discountRepository,
        IRepository<DiscountProductMapping> discountProductMappingRepository,
        IConfiguration configuration)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _cartRepository = cartRepository;
        _reviewRepository = reviewRepository;
        _pictureRepository = pictureRepository;
        _pictureBinaryRepository = pictureBinaryRepository;
        _productPictureRepository = productPictureRepository;
        _productAttributeValueRepository = productAttributeValueRepository;
        _productAttributeMappingRepository = productAttributeMappingRepository;
        _productAttributeCombinationRepository = productAttributeCombinationRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _reviewHelpfulnessRepository = reviewHelpfulnessRepository;
        _guarantyRepository = guarantyRepository;
        _crossSellRepository = crossSellRepository;
        _giftProductRepository = giftProductRepository;
        _settingRepository = settingRepository;
        _discountRepository = discountRepository;
        _discountProductMappingRepository = discountProductMappingRepository;
        _configuration = configuration;
    }

    private async Task<Dictionary<int, decimal>> LoadActiveProductDiscountMapAsync(IEnumerable<Product> products)
    {
        var prodList = products.ToList();
        var result = new Dictionary<int, decimal>();
        if (prodList.Count == 0) return result;

        var now = DateTime.UtcNow;
        var activeDiscounts = (await _discountRepository.GetAllAsync(
            q => q.Where(d => d.IsActive && !d.RequiresCouponCode && d.DiscountTypeId == (int)DiscountType.AssignedToSkus)))
            .Where(d => (!d.StartDateUtc.HasValue || d.StartDateUtc.Value <= now)
                     && (!d.EndDateUtc.HasValue || d.EndDateUtc.Value >= now))
            .ToDictionary(d => d.Id);

        if (activeDiscounts.Count == 0) return result;

        var prodIds = prodList.Select(p => p.Id).ToHashSet();
        var mappings = (await _discountProductMappingRepository.GetAllAsync(
            q => q.Where(m => prodIds.Contains(m.EntityId))))
            .Where(m => activeDiscounts.ContainsKey(m.DiscountId))
            .GroupBy(m => m.EntityId)
            .ToDictionary(g => g.Key, g => g.Select(x => activeDiscounts[x.DiscountId]).ToList());

        foreach (var p in prodList)
        {
            if (p.Price <= 0 || !mappings.TryGetValue(p.Id, out var dList) || dList.Count == 0) continue;
            decimal best = 0m;
            foreach (var d in dList)
            {
                decimal amt = d.UsePercentage
                    ? Math.Round(p.Price * d.DiscountPercentage / 100m, 0, MidpointRounding.AwayFromZero)
                    : d.DiscountAmount;
                if (d.UsePercentage && d.MaximumDiscountAmount.HasValue && d.MaximumDiscountAmount.Value > 0 && amt > d.MaximumDiscountAmount.Value)
                    amt = d.MaximumDiscountAmount.Value;
                if (amt > best) best = amt;
            }
            if (best > 0m) result[p.Id] = Math.Min(p.Price, best);
        }
        return result;
    }

    private const string GuestSessionCookieName = "dt_guest_sid";
    private const string ResolvedCustomerItemKey = "_dt_resolved_customer";

    private async Task<Customer> GetOrCreateGuestCustomerAsync()
    {
        if (HttpContext.Items.TryGetValue(ResolvedCustomerItemKey, out var cached) && cached is Customer cachedCust)
            return cachedCust;

        // Prefer authenticated Bearer token user if present and valid
        var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (authCustomerId.HasValue)
        {
            var authCustomer = await _customerRepository.GetByIdAsync(authCustomerId.Value, includeDeleted: false);
            if (authCustomer != null && authCustomer.Active && !authCustomer.Deleted)
            {
                HttpContext.Items[ResolvedCustomerItemKey] = authCustomer;
                return authCustomer;
            }
        }

        // Resolve per-browser guest identity from HMAC-signed HttpOnly cookie first,
        // or a caller-provided non-static X-Guest-Id, never falling back to a shared global GUID.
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
        {
            HttpContext.Items[ResolvedCustomerItemKey] = existing;
            return existing;
        }

        var now = DateTime.UtcNow;
        var customer = new Customer
        {
            CustomerGuid = guestGuid,
            Active = true,
            CreatedOnUtc = now,
            LastActivityDateUtc = now,
            Email = string.Empty,
            Username = string.Empty,
            SystemName = string.Empty
        };

        await _customerRepository.InsertAsync(customer, publishEvent: false);
        HttpContext.Items[ResolvedCustomerItemKey] = customer;
        return customer;
    }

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

    #region Pictures

    [HttpGet("/api/pictures/{pictureId:int}")]
    public async Task<IActionResult> GetPicture(int pictureId)
    {
        // Protect private official invoice stamp picture from public unauthenticated access
        var invoiceSetting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SharedKernel.Settings.Orders.InvoiceSellerConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();
        if (invoiceSetting != null && !string.IsNullOrWhiteSpace(invoiceSetting.Value))
        {
            var sellerCfg = SharedKernel.Settings.Orders.InvoiceSellerConfig.DeserializeOrDefault(invoiceSetting.Value);
            if (sellerCfg.StampPictureId.HasValue && sellerCfg.StampPictureId.Value == pictureId)
            {
                var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
                if (!authCustomerId.HasValue)
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی به مهر رسمی فاکتور مجاز نیست." });
            }
        }

        var picture = await _pictureRepository.GetByIdAsync(pictureId);
        if (picture == null)
            return NotFound();

        var binary = (await _pictureBinaryRepository.GetAllAsync(
            q => q.Where(b => b.PictureId == pictureId))).FirstOrDefault();

        if (binary == null || binary.BinaryData == null || binary.BinaryData.Length == 0)
            return NotFound();

        var mime = string.IsNullOrWhiteSpace(picture.MimeType) ? "image/jpeg" : picture.MimeType.Trim().ToLowerInvariant();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'";
        Response.Headers["Cache-Control"] = "public, max-age=86400";

        // Never render untrusted SVG inline (prevents Stored XSS)
        if (mime.Contains("svg", StringComparison.OrdinalIgnoreCase))
            return File(binary.BinaryData, "application/octet-stream", $"asset-{pictureId}.svg");

        return File(binary.BinaryData, mime);
    }

    #endregion

    #region Wishlist (Favorites)

    [HttpGet("/api/wishlist")]
    public async Task<IActionResult> GetWishlist()
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var wishlistItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.Wishlist)))
            .OrderByDescending(i => i.CreatedOnUtc)
            .ToList();

        var productIds = wishlistItems.Select(i => i.ProductId).Distinct().ToList();
        var products = productIds.Count > 0
            ? (await _productRepository.GetAllAsync(
                q => q.Where(p => productIds.Contains(p.Id) && p.Published && !p.Deleted),
                includeDeleted: false)).ToDictionary(p => p.Id)
            : new Dictionary<int, Product>();

        var resultItems = new List<object>();
        foreach (var item in wishlistItems)
        {
            if (!products.TryGetValue(item.ProductId, out var p))
                continue;

            var hasDiscount = p.OldPrice > p.Price && p.Price > 0;
            var offPercent = hasDiscount
                ? (int?)Math.Round((double)((p.OldPrice - p.Price) / p.OldPrice * 100m))
                : null;

            resultItems.Add(new
            {
                cartItemId = item.Id,
                id = p.Id,
                title = p.Name,
                sku = p.Sku,
                image = await ResolveProductImageAsync(p),
                price = hasDiscount ? p.OldPrice : p.Price,
                off = hasDiscount ? (decimal?)p.Price : null,
                offPercent,
                effectivePrice = p.Price,
                isOutOfStock = p.StockQuantity <= 0,
                hasWarranty = p.GuarantyId.HasValue && p.GuarantyId.Value > 0
            });
        }

        return Ok(new
        {
            productIds = resultItems.Select(x => (int)x.GetType().GetProperty("id")!.GetValue(x)!).ToList(),
            count = resultItems.Count,
            items = resultItems
        });
    }

    [HttpPost("/api/wishlist/toggle/{productId:int}")]
    public async Task<IActionResult> ToggleWishlist(int productId)
    {
        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        if (product.DisableWishlistButton)
            return BadRequest(new { message = "افزودن این محصول به علاقه‌مندی‌ها توسط مدیر غیرفعال شده است" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var existing = (await _cartRepository.GetAllAsync(
            q => q.Where(i =>
                i.CustomerId == customer.Id &&
                i.ProductId == productId &&
                i.ShoppingCartTypeId == (int)ShoppingCartType.Wishlist))).FirstOrDefault();

        bool isFavorite;
        if (existing != null)
        {
            await _cartRepository.DeleteAsync(existing, publishEvent: false);
            isFavorite = false;
        }
        else
        {
            var now = DateTime.UtcNow;
            await _cartRepository.InsertAsync(new ShoppingCartItem
            {
                StoreId = 1,
                ShoppingCartTypeId = (int)ShoppingCartType.Wishlist,
                CustomerId = customer.Id,
                ProductId = productId,
                Quantity = 1,
                CurrentPrice = product.Price,
                CreatedOnUtc = now,
                UpdatedOnUtc = now
            }, publishEvent: false);
            isFavorite = true;
        }

        var remainingIds = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.Wishlist)))
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        return Ok(new
        {
            productId,
            isFavorite,
            count = remainingIds.Count,
            productIds = remainingIds
        });
    }

    #endregion

    #region Shopping Cart

    [HttpGet("/api/cart")]
    public async Task<IActionResult> GetCart()
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var cartItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart)))
            .OrderByDescending(i => i.CreatedOnUtc)
            .ToList();

        var productIds = cartItems.Select(i => i.ProductId).Distinct().ToList();
        var products = productIds.Count > 0
            ? (await _productRepository.GetAllAsync(
                q => q.Where(p => productIds.Contains(p.Id) && !p.Deleted),
                includeDeleted: false)).ToDictionary(p => p.Id)
            : new Dictionary<int, Product>();

        var allCombos = productIds.Count > 0
            ? (await _productAttributeCombinationRepository.GetAllAsync(
                q => q.Where(c => productIds.Contains(c.ProductId)))).ToList()
            : new List<ProductAttributeCombination>();

        var allAttrValueIds = cartItems
            .SelectMany(i => ExtractAttributeValueIds(i.AttributesXml))
            .Distinct()
            .ToList();

        var attrValuesMap = allAttrValueIds.Count > 0
            ? (await _productAttributeValueRepository.GetAllAsync(
                q => q.Where(v => allAttrValueIds.Contains(v.Id)))).ToDictionary(v => v.Id)
            : new Dictionary<int, ProductAttributeValue>();

        var allGuaranties = (await _guarantyRepository.GetAllAsync(
            q => q.Where(g => !g.IsDeleted))).ToList();
        var guarantyById = allGuaranties.ToDictionary(g => g.Id);
        var guarantyMap = new Dictionary<int, string>();
        foreach (var g in allGuaranties)
        {
            if (string.IsNullOrWhiteSpace(g.Name)) continue;
            var nm = g.Name.Trim();
            if (g.ParentId.HasValue && guarantyById.TryGetValue(g.ParentId.Value, out var par) && !string.IsNullOrWhiteSpace(par.Name))
            {
                var pnm = par.Name.Trim();
                guarantyMap[g.Id] = nm.Contains(pnm, StringComparison.OrdinalIgnoreCase)
                    ? (nm.Contains("گارانتی") ? nm : $"گارانتی {nm}")
                    : (nm.Contains("گارانتی") ? $"{nm} ({pnm})" : $"گارانتی {nm} ({pnm})");
            }
            else
            {
                guarantyMap[g.Id] = nm.Contains("گارانتی") ? nm : $"گارانتی {nm}";
            }
        }
        var activeProdDiscounts = await LoadActiveProductDiscountMapAsync(products.Values);

        // Load linked GiftProducts for all cart products (ProductId1 == main product -> ProductId2 == free gift)
        var giftMappingsByMainProduct = new Dictionary<int, List<GiftProduct>>();
        var giftProductsMap = new Dictionary<int, Product>();
        if (productIds.Count > 0)
        {
            var giftMappings = (await _giftProductRepository.GetAllAsync(
                q => q.Where(gp => productIds.Contains(gp.ProductId1)).OrderBy(gp => gp.DisplayOrder).ThenBy(gp => gp.Id)))
                .ToList();
            foreach (var gm in giftMappings)
            {
                if (!giftMappingsByMainProduct.TryGetValue(gm.ProductId1, out var list))
                {
                    list = new List<GiftProduct>();
                    giftMappingsByMainProduct[gm.ProductId1] = list;
                }
                list.Add(gm);
            }

            var giftProductIds = giftMappings.Select(gm => gm.ProductId2).Distinct().ToList();
            if (giftProductIds.Count > 0)
            {
                giftProductsMap = (await _productRepository.GetAllAsync(
                    q => q.Where(p => giftProductIds.Contains(p.Id) && !p.Deleted && p.Published),
                    includeDeleted: false)).ToDictionary(p => p.Id);
            }
        }

        var items = new List<object>();
        var lineTotalsByProduct = new List<(int ProductId, decimal LineTotal)>();
        decimal totalPrice = 0;
        decimal totalOriginalPrice = 0;
        decimal totalDiscount = 0;
        int totalItems = 0;
        int estimatedClubPoints = 0;

        foreach (var item in cartItems)
        {
            if (!products.TryGetValue(item.ProductId, out var p))
                continue;

            var valueIds = ExtractAttributeValueIds(item.AttributesXml);
            var matchedCombo = valueIds.Count > 0
                ? allCombos.FirstOrDefault(c => c.ProductId == p.Id && ExtractAttributeValueIds(c.AttributesXml).SequenceEqual(valueIds))
                : null;

            var variantNames = valueIds
                .Where(id => attrValuesMap.ContainsKey(id))
                .Select(id => attrValuesMap[id].Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .ToList();
            var variantLabel = string.Join(" / ", variantNames);

            var mappedDisc = activeProdDiscounts.TryGetValue(p.Id, out var md) ? md : 0m;
            var rawBasePrice = await ResolveEffectiveBundlePriceAsync(p);
            var baseProductUnitPrice = mappedDisc > 0m ? Math.Max(0m, rawBasePrice - mappedDisc) : rawBasePrice;
            // Always recompute live price from product + validated attributes/combination (never trust stale CurrentPrice)
            var (_, liveVariantPrice, _) = valueIds.Count > 0
                ? await ResolveProductVariantAsync(p, valueIds)
                : (string.Empty, baseProductUnitPrice, p.StockQuantity);
            var unitPrice = matchedCombo?.OverriddenPrice.HasValue == true && matchedCombo.OverriddenPrice.Value > 0
                ? matchedCombo.OverriddenPrice.Value
                : (liveVariantPrice > 0 ? liveVariantPrice : baseProductUnitPrice);

            var baseOldPrice = matchedCombo?.OldPrice.HasValue == true && matchedCombo.OldPrice.Value > 0
                ? matchedCombo.OldPrice.Value
                : (mappedDisc > 0m ? Math.Max(p.OldPrice, p.Price) : p.OldPrice);
            var oldPrice = baseOldPrice > unitPrice ? baseOldPrice : unitPrice;

            var stockQty = matchedCombo != null ? matchedCombo.StockQuantity : p.StockQuantity;
            var sku = !string.IsNullOrWhiteSpace(matchedCombo?.Sku) ? matchedCombo.Sku : p.Sku;

            var lineTotal = unitPrice * item.Quantity;
            totalPrice += lineTotal;
            totalOriginalPrice += oldPrice * item.Quantity;
            totalDiscount += (oldPrice - unitPrice) * item.Quantity;
            totalItems += item.Quantity;
            lineTotalsByProduct.Add((p.Id, lineTotal));

            var perUnitPoints = p.CustomerClubPoint > 0
                ? p.CustomerClubPoint
                : (unitPrice > 0 ? Math.Max(5, (int)(unitPrice / 1_000_000m)) : 0);
            estimatedClubPoints += perUnitPoints * item.Quantity;

            var warrantyTitle = p.GuarantyId.HasValue && p.GuarantyId.Value > 0
                ? (guarantyMap.TryGetValue(p.GuarantyId.Value, out var gName) && !string.IsNullOrWhiteSpace(gName)
                    ? gName
                    : "گارانتی خدمات ۲۴ ماهه دای‌تک")
                : "تضمین سلامت فیزیکی کالا";

            items.Add(new
            {
                id = item.Id,
                productId = p.Id,
                title = p.Name,
                sku,
                variantLabel,
                attributesXml = item.AttributesXml ?? string.Empty,
                image = await ResolveProductImageAsync(p),
                price = oldPrice,
                effectivePrice = unitPrice,
                quantity = item.Quantity,
                stockQuantity = stockQty,
                isBundle = p.ProductTypeId == (int)ProductType.GroupedProduct,
                warrantyTitle,
                lineTotal,
                isGift = false
            });

            if (giftMappingsByMainProduct.TryGetValue(p.Id, out var linkedGifts))
            {
                foreach (var gm in linkedGifts)
                {
                    if (!giftProductsMap.TryGetValue(gm.ProductId2, out var gp))
                        continue;

                    var giftUnitOriginal = gp.OldPrice > gp.Price ? gp.OldPrice : gp.Price;
                    items.Add(new
                    {
                        id = $"gift-{item.Id}-{gp.Id}",
                        productId = gp.Id,
                        title = gp.Name,
                        sku = gp.Sku ?? string.Empty,
                        variantLabel = string.Empty,
                        attributesXml = string.Empty,
                        image = await ResolveProductImageAsync(gp),
                        price = giftUnitOriginal,
                        effectivePrice = 0m,
                        quantity = item.Quantity,
                        stockQuantity = gp.StockQuantity,
                        isBundle = false,
                        warrantyTitle = "هدیه رایگان همراه با خرید محصول اصلی",
                        lineTotal = 0m,
                        isGift = true,
                        giftForProductId = p.Id,
                        giftForTitle = p.Name
                    });
                }
            }
        }

        // Cross-sell / multi-product 5% extra discount on the complementary (lower-priced) line item
        var distinctProductCount = lineTotalsByProduct.Select(x => x.ProductId).Distinct().Count();
        var upsellDiscountPercent = 5;
        var upsellDiscountEligible = distinctProductCount >= 2;
        decimal upsellExtraDiscount = 0m;
        if (upsellDiscountEligible)
        {
            var complementaryLine = lineTotalsByProduct.Min(x => x.LineTotal);
            upsellExtraDiscount = Math.Round(complementaryLine * 0.05m, 0, MidpointRounding.AwayFromZero);
        }

        return Ok(new
        {
            items,
            totalItems,
            totalOriginalPrice,
            totalPrice,
            totalDiscount,
            upsellDiscountPercent,
            upsellDiscountEligible,
            upsellExtraDiscount,
            estimatedClubPoints
        });
    }

    [HttpDelete("/api/cart")]
    public async Task<IActionResult> ClearCart()
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var cartItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == customer.Id && i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart)))
            .ToList();

        foreach (var item in cartItems)
        {
            await _cartRepository.DeleteAsync(item, publishEvent: false);
        }

        return Ok(new { ok = true, removed = cartItems.Count });
    }

    private static List<int> ExtractAttributeValueIds(string xml)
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

    public sealed class AddCartItemRequest
    {
        [JsonProperty("productId")]
        public int ProductId { get; set; }
        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;
        [JsonProperty("selectedAttributeValueIds")]
        public List<int> SelectedAttributeValueIds { get; set; } = new();
    }

    private async Task<decimal> ResolveEffectiveBundlePriceAsync(Product product)
    {
        if (product.Price > 0 || product.ProductTypeId != (int)ProductType.GroupedProduct)
            return product.Price;

        var childIds = new List<int>();
        if (!string.IsNullOrWhiteSpace(product.RequiredProductIds))
        {
            foreach (var part in product.RequiredProductIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(part, out var pid) && pid > 0 && pid != product.Id && !childIds.Contains(pid))
                    childIds.Add(pid);
            }
        }

        var legacyChildren = await _productRepository.GetAllAsync(
            q => q.Where(p => p.ParentGroupedProductId == product.Id && p.Published && !p.Deleted),
            includeDeleted: false);
        foreach (var lc in legacyChildren)
            if (!childIds.Contains(lc.Id)) childIds.Add(lc.Id);

        if (childIds.Count == 0)
            return 0m;

        var children = await _productRepository.GetAllAsync(
            q => q.Where(p => childIds.Contains(p.Id) && p.Published && !p.Deleted),
            includeDeleted: false);
        return children.Sum(c => c.Price);
    }

    private async Task<(string AttributesXml, decimal EffectivePrice, int AvailableStock)> ResolveProductVariantAsync(
        Product product,
        List<int>? selectedAttributeValueIds)
    {
        var selectedIds = (selectedAttributeValueIds ?? new List<int>()).Distinct().OrderBy(x => x).ToList();
        var attributesXml = string.Empty;
        var prodDiscMap = await LoadActiveProductDiscountMapAsync(new[] { product });
        var mappedDisc = prodDiscMap.TryGetValue(product.Id, out var md) ? md : 0m;
        var rawBasePrice = await ResolveEffectiveBundlePriceAsync(product);
        decimal effectivePrice = mappedDisc > 0m ? Math.Max(0m, rawBasePrice - mappedDisc) : rawBasePrice;
        int availableStock = product.StockQuantity;

        if (selectedIds.Count > 0)
        {
            // Strictly scope attribute values to mappings belonging to THIS product (prevents cross-product PriceAdjustment tampering)
            var validMappingIds = (await _productAttributeMappingRepository.GetAllAsync(
                q => q.Where(m => m.ProductId == product.Id)))
                .Select(m => m.Id)
                .ToHashSet();

            var selectedValues = validMappingIds.Count > 0
                ? (await _productAttributeValueRepository.GetAllAsync(
                    q => q.Where(v => selectedIds.Contains(v.Id) && validMappingIds.Contains(v.ProductAttributeMappingId)))).ToList()
                : new List<ProductAttributeValue>();

            if (selectedValues.Count > 0)
            {
                var validSelectedIds = selectedValues.Select(v => v.Id).Distinct().OrderBy(x => x).ToList();
                var doc = new XElement("Attributes",
                    selectedValues
                        .GroupBy(v => v.ProductAttributeMappingId)
                        .OrderBy(g => g.Key)
                        .Select(g => new XElement("ProductAttribute",
                            new XAttribute("ID", g.Key),
                            g.Select(v => new XElement("ProductAttributeValue", new XElement("Value", v.Id))))));
                attributesXml = doc.ToString(SaveOptions.DisableFormatting);

                foreach (var v in selectedValues)
                {
                    effectivePrice += v.PriceAdjustmentUsePercentage
                        ? product.Price * v.PriceAdjustment / 100m
                        : v.PriceAdjustment;
                }
                effectivePrice = Math.Max(0m, effectivePrice);

                var combos = await _productAttributeCombinationRepository.GetAllAsync(
                    q => q.Where(c => c.ProductId == product.Id));
                var matchedCombo = combos.FirstOrDefault(c =>
                {
                    if (string.IsNullOrWhiteSpace(c.AttributesXml)) return false;
                    try
                    {
                        var comboIds = XDocument.Parse(c.AttributesXml)
                            .Descendants("Value")
                            .Select(e => int.TryParse(e.Value?.Trim(), out var v) ? v : -1)
                            .Where(v => v > 0)
                            .OrderBy(v => v)
                            .ToList();
                        return comboIds.SequenceEqual(validSelectedIds);
                    }
                    catch { return false; }
                });

                if (matchedCombo != null)
                {
                    if (matchedCombo.OverriddenPrice.HasValue && matchedCombo.OverriddenPrice.Value > 0)
                        effectivePrice = matchedCombo.OverriddenPrice.Value;
                    availableStock = matchedCombo.StockQuantity;
                }
            }
        }

        return (attributesXml, effectivePrice, availableStock);
    }

    [HttpPost("/api/cart/items")]
    public async Task<IActionResult> AddToCart([FromBody] AddCartItemRequest request)
    {
        if (request == null || request.ProductId <= 0)
            return BadRequest(new { message = "شناسه محصول نامعتبر است" });

        var product = await _productRepository.GetByIdAsync(request.ProductId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        if (product.DisableBuyButton || product.CallForPrice)
            return BadRequest(new { message = "امکان خرید آنلاین این محصول توسط مدیر غیرفعال شده است" });

        var (attributesXml, effectivePrice, availableStock) =
            await ResolveProductVariantAsync(product, request.SelectedAttributeValueIds);

        if (effectivePrice <= 0)
            return BadRequest(new { message = "قیمت این محصول هنوز ثبت نشده و امکان افزودن به سبد خرید وجود ندارد" });

        if (availableStock <= 0)
            return BadRequest(new { message = "این تنوع محصول در حال حاضر ناموجود است" });

        var qty = Math.Max(1, request.Quantity);
        var customer = await GetOrCreateGuestCustomerAsync();

        var existing = (await _cartRepository.GetAllAsync(
            q => q.Where(i =>
                i.CustomerId == customer.Id &&
                i.ProductId == request.ProductId &&
                i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart &&
                (i.AttributesXml ?? string.Empty) == attributesXml))).FirstOrDefault();

        var now = DateTime.UtcNow;
        if (existing != null)
        {
            existing.Quantity = Math.Min(availableStock, existing.Quantity + qty);
            existing.CurrentPrice = effectivePrice;
            existing.UpdatedOnUtc = now;
            await _cartRepository.UpdateAsync(existing, publishEvent: false);
        }
        else
        {
            await _cartRepository.InsertAsync(new ShoppingCartItem
            {
                StoreId = 1,
                ShoppingCartTypeId = (int)ShoppingCartType.ShoppingCart,
                CustomerId = customer.Id,
                ProductId = request.ProductId,
                AttributesXml = attributesXml,
                Quantity = Math.Min(availableStock, qty),
                CurrentPrice = effectivePrice,
                CreatedOnUtc = now,
                UpdatedOnUtc = now
            }, publishEvent: false);
        }

        return await GetCart();
    }

    public sealed class BatchAddCartItemsRequest
    {
        [JsonProperty("items")]
        public List<AddCartItemRequest> Items { get; set; } = new();
    }

    [HttpPost("/api/cart/items/batch")]
    public async Task<IActionResult> AddBatchToCart([FromBody] BatchAddCartItemsRequest request)
    {
        if (request?.Items == null || request.Items.Count == 0)
            return BadRequest(new { message = "لیست کالاهای انتخابی خالی است" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var now = DateTime.UtcNow;
        var addedCount = 0;

        foreach (var entry in request.Items.Take(20))
        {
            if (entry == null || entry.ProductId <= 0)
                continue;

            var product = await _productRepository.GetByIdAsync(entry.ProductId, includeDeleted: false);
            if (product == null || !product.Published || product.DisableBuyButton || product.CallForPrice)
                continue;

            var (attributesXml, effectivePrice, availableStock) =
                await ResolveProductVariantAsync(product, entry.SelectedAttributeValueIds);

            if (effectivePrice <= 0 || availableStock <= 0)
                continue;

            var qty = Math.Max(1, entry.Quantity);
            var existing = (await _cartRepository.GetAllAsync(
                q => q.Where(i =>
                    i.CustomerId == customer.Id &&
                    i.ProductId == entry.ProductId &&
                    i.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart &&
                    (i.AttributesXml ?? string.Empty) == attributesXml))).FirstOrDefault();

            if (existing != null)
            {
                existing.Quantity = Math.Min(availableStock, existing.Quantity + qty);
                existing.CurrentPrice = effectivePrice;
                existing.UpdatedOnUtc = now;
                await _cartRepository.UpdateAsync(existing, publishEvent: false);
            }
            else
            {
                await _cartRepository.InsertAsync(new ShoppingCartItem
                {
                    StoreId = 1,
                    ShoppingCartTypeId = (int)ShoppingCartType.ShoppingCart,
                    CustomerId = customer.Id,
                    ProductId = entry.ProductId,
                    AttributesXml = attributesXml,
                    Quantity = Math.Min(availableStock, qty),
                    CurrentPrice = effectivePrice,
                    CreatedOnUtc = now,
                    UpdatedOnUtc = now
                }, publishEvent: false);
            }

            addedCount++;
        }

        if (addedCount == 0)
            return BadRequest(new { message = "هیچ کالای قابل خریدی در لیست انتخابی یافت نشد" });

        return await GetCart();
    }

    public sealed class UpdateCartItemRequest
    {
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    [HttpPatch("/api/cart/items/{id:int}")]
    public async Task<IActionResult> UpdateCartItem(int id, [FromBody] UpdateCartItemRequest request)
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var item = await _cartRepository.GetByIdAsync(id);
        if (item == null || item.CustomerId != customer.Id || item.ShoppingCartTypeId != (int)ShoppingCartType.ShoppingCart)
            return NotFound(new { message = "آیتم سبد خرید یافت نشد" });

        if (request.Quantity <= 0)
        {
            await _cartRepository.DeleteAsync(item, publishEvent: false);
        }
        else
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, includeDeleted: false);
            var maxStock = product?.StockQuantity ?? 0;

            var valueIds = ExtractAttributeValueIds(item.AttributesXml);
            if (product != null && valueIds.Count > 0)
            {
                var combos = await _productAttributeCombinationRepository.GetAllAsync(
                    q => q.Where(c => c.ProductId == product.Id));
                var matchedCombo = combos.FirstOrDefault(c => ExtractAttributeValueIds(c.AttributesXml).SequenceEqual(valueIds));
                if (matchedCombo != null)
                    maxStock = matchedCombo.StockQuantity;
            }

            if (product == null || !product.Published || maxStock <= 0)
                return BadRequest(new { message = "این محصول در حال حاضر ناموجود است" });

            if (request.Quantity > maxStock)
                return BadRequest(new { message = "تعداد انتخابی بیشتر از موجودی انبار است" });

            item.Quantity = request.Quantity;
            item.UpdatedOnUtc = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(item, publishEvent: false);
        }

        return await GetCart();
    }

    [HttpDelete("/api/cart/items/{id:int}")]
    public async Task<IActionResult> RemoveCartItem(int id)
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var item = await _cartRepository.GetByIdAsync(id);
        if (item == null || item.CustomerId != customer.Id || item.ShoppingCartTypeId != (int)ShoppingCartType.ShoppingCart)
            return NotFound(new { message = "آیتم سبد خرید یافت نشد" });

        await _cartRepository.DeleteAsync(item, publishEvent: false);
        return await GetCart();
    }

    #endregion

    #region Product Reviews

    [HttpGet("/api/products/{productId:int}/reviews")]
    public async Task<IActionResult> GetProductReviews(int productId, [FromQuery] string sort = "newest")
    {
        var customer = await GetOrCreateGuestCustomerAsync();
        var reviews = (await _reviewRepository.GetAllAsync(
            q => q.Where(r => r.ProductId == productId && r.IsApproved)))
            .ToList();

        reviews = (sort ?? "newest").Trim().ToLowerInvariant() switch
        {
            "helpful" => reviews.OrderByDescending(r => r.HelpfulYesTotal).ThenByDescending(r => r.Id).ToList(),
            "oldest" => reviews.OrderBy(r => r.CreatedOnUtc).ThenBy(r => r.Id).ToList(),
            _ => reviews.OrderByDescending(r => r.CreatedOnUtc).ThenByDescending(r => r.Id).ToList()
        };

        var customerIds = reviews.Select(r => r.CustomerId).Distinct().ToList();
        var customers = customerIds.Count > 0
            ? (await _customerRepository.GetAllAsync(
                q => q.Where(c => customerIds.Contains(c.Id))))
                .ToDictionary(c => c.Id)
            : new Dictionary<int, Customer>();

        var reviewIds = reviews.Select(r => r.Id).ToHashSet();
        var customerVotes = reviewIds.Count > 0
            ? (await _reviewHelpfulnessRepository.GetAllAsync(
                q => q.Where(h => h.CustomerId == customer.Id && reviewIds.Contains(h.ProductReviewId))))
                .ToDictionary(h => h.ProductReviewId, h => h.WasHelpful)
            : new Dictionary<int, bool>();

        var result = reviews.Select(r =>
        {
            customers.TryGetValue(r.CustomerId, out var c);
            var fullName = c != null ? $"{c.Firstname} {c.Lastname}".Trim() : string.Empty;
            var author = !string.IsNullOrWhiteSpace(r.Title)
                ? r.Title
                : (!string.IsNullOrWhiteSpace(fullName)
                    ? fullName
                    : (!string.IsNullOrWhiteSpace(c?.Username) ? c.Username : "کاربر دای‌تک"));

            return new
            {
                id = r.Id,
                author,
                text = r.ReviewText,
                replyText = r.ReplyText ?? string.Empty,
                rating = r.Rating,
                helpfulYesTotal = r.HelpfulYesTotal,
                helpfulNoTotal = r.HelpfulNoTotal,
                userVotedHelpful = customerVotes.TryGetValue(r.Id, out var wasHelpful) && wasHelpful,
                createdOnUtc = r.CreatedOnUtc
            };
        }).ToList();

        return Ok(new
        {
            total = result.Count,
            reviews = result
        });
    }

    public sealed class CreateReviewRequest
    {
        [JsonProperty("author")]
        public string Author { get; set; } = string.Empty;
        [JsonProperty("text")]
        public string Text { get; set; } = string.Empty;
        [JsonProperty("rating")]
        public int Rating { get; set; } = 5;
        [JsonProperty("replyToReviewId")]
        public int? ReplyToReviewId { get; set; }
        [JsonProperty("replyToAuthor")]
        public string? ReplyToAuthor { get; set; }
    }

    [HttpPost("/api/products/{productId:int}/reviews")]
    [EnableRateLimiting("public-form")]
    public async Task<IActionResult> CreateProductReview(int productId, [FromBody] CreateReviewRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { message = "متن دیدگاه نمی‌تواند خالی باشد" });

        if (request.Text.Trim().Length > 3000)
            return BadRequest(new { message = "متن دیدگاه نمی‌تواند بیشتر از ۳۰۰۰ کاراکتر باشد" });

        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        if (!product.AllowCustomerReviews)
            return BadRequest(new { message = "ثبت دیدگاه برای این محصول توسط مدیر غیرفعال شده است" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var rating = Math.Clamp(request.Rating, 1, 5);
        var now = DateTime.UtcNow;

        var fallbackAuthor = $"{customer.Firstname} {customer.Lastname}".Trim();
        if (string.IsNullOrWhiteSpace(fallbackAuthor))
            fallbackAuthor = !string.IsNullOrWhiteSpace(customer.Username) ? customer.Username : "کاربر دای‌تک";

        var reviewText = request.Text.Trim();
        if (!string.IsNullOrWhiteSpace(request.ReplyToAuthor) && !reviewText.StartsWith("در پاسخ به", StringComparison.Ordinal))
        {
            reviewText = $"در پاسخ به {request.ReplyToAuthor.Trim()}: {reviewText}";
        }

        var review = new ProductReview
        {
            CustomerId = customer.Id,
            ProductId = productId,
            StoreId = 1,
            IsApproved = false,
            Title = string.IsNullOrWhiteSpace(request.Author) ? fallbackAuthor : request.Author.Trim(),
            ReviewText = reviewText,
            ReplyText = string.Empty,
            Rating = rating,
            HelpfulYesTotal = 0,
            HelpfulNoTotal = 0,
            CreatedOnUtc = now
        };

        await _reviewRepository.InsertAsync(review, publishEvent: false);

        // Track pending (unapproved) review counts until Admin approves in /Admin/ProductReview/List
        product.NotApprovedRatingSum += rating;
        product.NotApprovedTotalReviews += 1;
        await _productRepository.UpdateAsync(product, publishEvent: false);

        return Ok(new
        {
            id = review.Id,
            author = review.Title,
            text = review.ReviewText,
            replyText = review.ReplyText,
            rating = review.Rating,
            isApproved = false,
            requiresApproval = true,
            message = "دیدگاه شما با موفقیت ثبت شد و پس از تایید مدیر در سایت نمایش داده خواهد شد.",
            helpfulYesTotal = review.HelpfulYesTotal,
            helpfulNoTotal = review.HelpfulNoTotal,
            userVotedHelpful = false,
            createdOnUtc = review.CreatedOnUtc
        });
    }

    public sealed class VoteReviewRequest
    {
        [JsonProperty("isHelpful")]
        public bool IsHelpful { get; set; } = true;
    }

    [HttpPost("/api/products/{productId:int}/reviews/{reviewId:int}/helpful")]
    public async Task<IActionResult> VoteReviewHelpful(int productId, int reviewId, [FromBody] VoteReviewRequest request)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId);
        if (review == null || review.ProductId != productId || !review.IsApproved)
            return NotFound(new { message = "دیدگاه یافت نشد" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var wantsHelpful = request?.IsHelpful != false;

        var existingVote = (await _reviewHelpfulnessRepository.GetAllAsync(
            q => q.Where(h => h.ProductReviewId == reviewId && h.CustomerId == customer.Id)))
            .FirstOrDefault();

        bool userVotedHelpful;
        if (existingVote != null)
        {
            if (existingVote.WasHelpful == wantsHelpful)
            {
                // Toggle off existing vote
                await _reviewHelpfulnessRepository.DeleteAsync(existingVote, publishEvent: false);
                userVotedHelpful = false;
            }
            else
            {
                existingVote.WasHelpful = wantsHelpful;
                await _reviewHelpfulnessRepository.UpdateAsync(existingVote, publishEvent: false);
                userVotedHelpful = wantsHelpful;
            }
        }
        else
        {
            await _reviewHelpfulnessRepository.InsertAsync(new ProductReviewHelpfulness
            {
                ProductReviewId = reviewId,
                CustomerId = customer.Id,
                WasHelpful = wantsHelpful,
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);
            userVotedHelpful = wantsHelpful;
        }

        // Recompute accurate totals from ProductReviewHelpfulness
        var allVotes = (await _reviewHelpfulnessRepository.GetAllAsync(
            q => q.Where(h => h.ProductReviewId == reviewId))).ToList();
        review.HelpfulYesTotal = allVotes.Count(v => v.WasHelpful);
        review.HelpfulNoTotal = allVotes.Count(v => !v.WasHelpful);
        await _reviewRepository.UpdateAsync(review, publishEvent: false);

        return Ok(new
        {
            id = review.Id,
            helpfulYesTotal = review.HelpfulYesTotal,
            helpfulNoTotal = review.HelpfulNoTotal,
            userVotedHelpful
        });
    }

    #endregion

    #region Product Satisfaction & Dissatisfaction Feedback

    private async Task<(int SatisfiedCount, int DissatisfiedCount, string? UserVote)> ComputeProductSatisfactionAsync(
        Product product, int customerId)
    {
        var satVotes = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.EntityId == product.Id)))
            .ToList();

        var voteLikes = satVotes.Count(v => string.Equals(v.Value, "like", StringComparison.OrdinalIgnoreCase));
        var voteDislikes = satVotes.Count(v => string.Equals(v.Value, "dislike", StringComparison.OrdinalIgnoreCase));

        var myVoteAttr = satVotes.FirstOrDefault(v => v.Key == $"vote:{customerId}");
        var userVote = myVoteAttr != null && (myVoteAttr.Value == "like" || myVoteAttr.Value == "dislike")
            ? myVoteAttr.Value
            : null;

        var approvedReviews = (await _reviewRepository.GetAllAsync(
            q => q.Where(r => r.ProductId == product.Id && r.IsApproved))).ToList();
        var reviewPositive = approvedReviews.Count(r => r.Rating >= 4);
        var reviewNegative = approvedReviews.Count(r => r.Rating <= 2);
        var rating = product.ApprovedTotalReviews > 0
            ? Math.Round((double)product.ApprovedRatingSum / product.ApprovedTotalReviews, 1)
            : 4.5;
        var baselineSatisfied = Math.Max(reviewPositive, product.ApprovedTotalReviews > 0 ? Math.Max(1, (int)Math.Round(rating * 4)) : 12);

        return (baselineSatisfied + voteLikes, reviewNegative + voteDislikes, userVote);
    }

    [HttpGet("/api/products/{productId:int}/satisfaction")]
    public async Task<IActionResult> GetProductSatisfaction(int productId)
    {
        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var (satisfiedCount, dissatisfiedCount, userVote) = await ComputeProductSatisfactionAsync(product, customer.Id);

        return Ok(new
        {
            productId,
            satisfiedCount,
            dissatisfiedCount,
            userVote
        });
    }

    public sealed class SatisfactionVoteRequest
    {
        [JsonProperty("action")]
        public string Action { get; set; } = "like";
    }

    [HttpPost("/api/products/{productId:int}/satisfaction")]
    public async Task<IActionResult> VoteProductSatisfaction(int productId, [FromBody] SatisfactionVoteRequest request)
    {
        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var action = (request?.Action ?? "like").Trim().ToLowerInvariant();
        if (action != "like" && action != "dislike" && action != "clear")
            return BadRequest(new { message = "عملیات رضایت‌سنجی نامعتبر است" });

        var voteKey = $"vote:{customer.Id}";
        var existing = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.EntityId == productId && a.Key == voteKey)))
            .FirstOrDefault();

        if (action == "clear" || (existing != null && string.Equals(existing.Value, action, StringComparison.OrdinalIgnoreCase)))
        {
            if (existing != null)
                await _genericAttributeRepository.DeleteAsync(existing, publishEvent: false);
        }
        else if (existing != null)
        {
            existing.Value = action;
            existing.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
            await _genericAttributeRepository.UpdateAsync(existing, publishEvent: false);
        }
        else
        {
            await _genericAttributeRepository.InsertAsync(new GenericAttribute
            {
                EntityId = productId,
                KeyGroup = "ProductSatisfaction",
                Key = voteKey,
                Value = action,
                StoreId = 1,
                CreatedOrUpdatedDateUtc = DateTime.UtcNow,
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);
        }

        var (satisfiedCount, dissatisfiedCount, userVote) = await ComputeProductSatisfactionAsync(product, customer.Id);
        return Ok(new
        {
            productId,
            satisfiedCount,
            dissatisfiedCount,
            userVote
        });
    }

    public sealed class DissatisfactionReportRequest
    {
        [JsonProperty("reason")]
        public string Reason { get; set; } = string.Empty;
        [JsonProperty("author")]
        public string? Author { get; set; }
    }

    [HttpPost("/api/products/{productId:int}/dissatisfaction")]
    public async Task<IActionResult> SubmitDissatisfactionFeedback(int productId, [FromBody] DissatisfactionReportRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Reason))
            return BadRequest(new { message = "لطفاً دلیل نارضایتی خود را بنویسید." });

        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var now = DateTime.UtcNow;

        var authorName = !string.IsNullOrWhiteSpace(request.Author)
            ? request.Author.Trim()
            : ($"{customer.Firstname} {customer.Lastname}".Trim() is { Length: > 0 } full
                ? full
                : (!string.IsNullOrWhiteSpace(customer.Phone) ? customer.Phone : "کاربر دای‌تک"));

        var payload = JsonConvert.SerializeObject(new
        {
            customerId = customer.Id,
            productId,
            productTitle = product.Name,
            author = authorName,
            reason = request.Reason.Trim(),
            createdOnUtc = now
        });

        var feedbackRecord = new GenericAttribute
        {
            EntityId = productId,
            KeyGroup = "ProductDissatisfaction",
            Key = $"feedback:{customer.Id}:{now.Ticks}",
            Value = payload,
            StoreId = 1,
            CreatedOrUpdatedDateUtc = now,
            CreatedOnUtc = now
        };
        await _genericAttributeRepository.InsertAsync(feedbackRecord, publishEvent: false);

        // Mark customer's satisfaction vote as dislike
        var voteKey = $"vote:{customer.Id}";
        var existingVote = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.EntityId == productId && a.Key == voteKey)))
            .FirstOrDefault();
        if (existingVote != null)
        {
            existingVote.Value = "dislike";
            existingVote.CreatedOrUpdatedDateUtc = now;
            await _genericAttributeRepository.UpdateAsync(existingVote, publishEvent: false);
        }
        else
        {
            await _genericAttributeRepository.InsertAsync(new GenericAttribute
            {
                EntityId = productId,
                KeyGroup = "ProductSatisfaction",
                Key = voteKey,
                Value = "dislike",
                StoreId = 1,
                CreatedOrUpdatedDateUtc = now,
                CreatedOnUtc = now
            }, publishEvent: false);
        }

        var (satisfiedCount, dissatisfiedCount, userVote) = await ComputeProductSatisfactionAsync(product, customer.Id);
        return Ok(new
        {
            ok = true,
            id = feedbackRecord.Id,
            productId,
            satisfiedCount,
            dissatisfiedCount,
            userVote,
            message = "پیام شما با موفقیت ثبت شد"
        });
    }

    #endregion

    #region Storefront Homepage Config

    [HttpGet("/api/storefront/home-config")]
    public async Task<IActionResult> GetHomeConfig()
    {
        var settings = (await _settingRepository.GetAllAsync(q => q)).ToList();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in settings)
        {
            if (!string.IsNullOrWhiteSpace(s.Name) && !map.ContainsKey(s.Name))
                map[s.Name] = s.Value ?? string.Empty;
        }

        object? TryParseJson(string key)
        {
            if (!map.TryGetValue(key, out var raw) || string.IsNullOrWhiteSpace(raw))
                return null;
            try { return JsonConvert.DeserializeObject<object>(raw); }
            catch { return null; }
        }

        var promoBanners = TryParseJson("daitech.home.promobanners") ?? new object[]
        {
            new
            {
                id = "screens-accessories",
                badge = "پرده نمایش و لوازم جانبی",
                title = "کیفیت تصویرت رو دو برابر کن!",
                subtitle = "انواع پرده نمایش برقی، دستی و پایه سقفی اورجینال",
                image = "/images/parde_namayesh.png",
                href = "/store",
                theme = "light"
            },
            new
            {
                id = "corporate-sales",
                badge = "فروش سازمانی و دانشگاهی",
                title = "تجهیز حرفه‌ای سالن کنفرانس و کلاس درس",
                subtitle = "فاکتور رسمی، مشاوره نصب و شرایط ویژه سازمان‌ها",
                image = "/images/salon_projector.png",
                href = "/corporate-sales",
                theme = "dark"
            }
        };

        var fullWidthBanner = TryParseJson("daitech.home.fullwidthbanner") ?? new
        {
            badge = "تضمین اصالت + گارانتی ۲۴ ماهه دای‌تک",
            title = "پیشنهادهای شگفت‌انگیز ویدئو پروژکتور با ارسال سریع به سراسر ایران",
            ctaLabel = "مشاهده تخفیف‌ها",
            image = "/images/khanegi_projector.png",
            href = "/store?discounted=true"
        };

        var categoryRows = TryParseJson("daitech.home.categoryrows") ?? new object[]
        {
            new { sliderId = "educational", title = "پرفروش‌های آموزشی", category = "پروژکتور اداری", bannerSrc = "/images/banner-educational.png", bannerAlt = "پروژکتور آموزشی", href = "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%A7%D8%AF%D8%A7%D8%B1%DB%8C" },
            new { sliderId = "salon", title = "پرفروش‌های سالنی", category = "پروژکتور سالنی", bannerSrc = "/images/banner-salon.png", bannerAlt = "پروژکتور سالنی", href = "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%B3%D8%A7%D9%84%D9%86%DB%8C" },
            new { sliderId = "home", title = "پرفروش‌های خانگی", category = "پروژکتور خانگی", bannerSrc = "/images/banner-home.png", bannerAlt = "پروژکتور خانگی", href = "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%AE%D8%A7%D9%86%DA%AF%DB%8C" },
            new { sliderId = "accessories", title = "لوازم جانبی", category = "لوازم جانبی", bannerSrc = "/images/banner-accessories.png", bannerAlt = "لوازم جانبی", href = "/store?category=%D9%84%D9%88%D8%A7%D8%B2%D9%85%20%D8%AC%D8%A7%D9%86%D8%A8%DB%8C" }
        };

        return Ok(new
        {
            promoBanners,
            fullWidthBanner,
            categoryRows
        });
    }

    #endregion
}
