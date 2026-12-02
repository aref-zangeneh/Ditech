using API.Security;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Media;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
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
    private readonly IRepository<ProductAttributeCombination> _productAttributeCombinationRepository;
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
        IRepository<ProductAttributeCombination> productAttributeCombinationRepository,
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
        _productAttributeCombinationRepository = productAttributeCombinationRepository;
        _configuration = configuration;
    }

    private async Task<Customer> GetOrCreateGuestCustomerAsync()
    {
        // Prefer authenticated Bearer token user if present and valid
        var authCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (authCustomerId.HasValue)
        {
            var authCustomer = await _customerRepository.GetByIdAsync(authCustomerId.Value, includeDeleted: false);
            if (authCustomer != null && authCustomer.Active && !authCustomer.Deleted)
                return authCustomer;
        }

        var rawGuid = Request.Headers["X-Guest-Id"].FirstOrDefault();
        if (!Guid.TryParse(rawGuid, out var guestGuid))
        {
            guestGuid = Guid.Parse("11111111-1111-1111-1111-111111111111");
        }

        var existing = (await _customerRepository.GetAllAsync(
            q => q.Where(c => c.CustomerGuid == guestGuid && !c.Deleted),
            includeDeleted: false)).FirstOrDefault();

        if (existing != null)
            return existing;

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
        var picture = await _pictureRepository.GetByIdAsync(pictureId);
        if (picture == null)
            return NotFound();

        var binary = (await _pictureBinaryRepository.GetAllAsync(
            q => q.Where(b => b.PictureId == pictureId))).FirstOrDefault();

        if (binary == null || binary.BinaryData == null || binary.BinaryData.Length == 0)
            return NotFound();

        Response.Headers["Cache-Control"] = "public, max-age=86400";
        return File(binary.BinaryData, string.IsNullOrWhiteSpace(picture.MimeType) ? "image/jpeg" : picture.MimeType);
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

        var items = new List<object>();
        decimal totalPrice = 0;
        decimal totalOriginalPrice = 0;
        decimal totalDiscount = 0;
        int totalItems = 0;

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

            var unitPrice = item.CurrentPrice.HasValue && item.CurrentPrice.Value > 0
                ? item.CurrentPrice.Value
                : (matchedCombo?.OverriddenPrice.HasValue == true && matchedCombo.OverriddenPrice.Value > 0
                    ? matchedCombo.OverriddenPrice.Value
                    : p.Price);

            var baseOldPrice = matchedCombo?.OldPrice.HasValue == true && matchedCombo.OldPrice.Value > 0
                ? matchedCombo.OldPrice.Value
                : p.OldPrice;
            var oldPrice = baseOldPrice > unitPrice ? baseOldPrice : unitPrice;

            var stockQty = matchedCombo != null ? matchedCombo.StockQuantity : p.StockQuantity;
            var sku = !string.IsNullOrWhiteSpace(matchedCombo?.Sku) ? matchedCombo.Sku : p.Sku;

            totalPrice += unitPrice * item.Quantity;
            totalOriginalPrice += oldPrice * item.Quantity;
            totalDiscount += (oldPrice - unitPrice) * item.Quantity;
            totalItems += item.Quantity;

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
                warrantyTitle = p.GuarantyId.HasValue && p.GuarantyId.Value > 0
                    ? "گارانتی خدمات ۲۴ ماهه دای‌تک"
                    : "تضمین سلامت فیزیکی کالا",
                lineTotal = unitPrice * item.Quantity
            });
        }

        return Ok(new
        {
            items,
            totalItems,
            totalOriginalPrice,
            totalPrice,
            totalDiscount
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

        var selectedIds = (request.SelectedAttributeValueIds ?? new List<int>()).Distinct().OrderBy(x => x).ToList();
        var attributesXml = string.Empty;
        decimal effectivePrice = product.Price;
        int availableStock = product.StockQuantity;

        if (selectedIds.Count > 0)
        {
            var selectedValues = (await _productAttributeValueRepository.GetAllAsync(
                q => q.Where(v => selectedIds.Contains(v.Id)))).ToList();

            var doc = new XElement("Attributes",
                selectedValues
                    .GroupBy(v => v.ProductAttributeMappingId)
                    .OrderBy(g => g.Key)
                    .Select(g => new XElement("ProductAttribute",
                        new XAttribute("ID", g.Key),
                        g.Select(v => new XElement("ProductAttributeValue", new XElement("Value", v.Id))))));
            attributesXml = doc.ToString(SaveOptions.DisableFormatting);

            // Calculate price adjustment from attribute values
            foreach (var v in selectedValues)
            {
                effectivePrice += v.PriceAdjustmentUsePercentage
                    ? product.Price * v.PriceAdjustment / 100m
                    : v.PriceAdjustment;
            }

            // Check if a ProductAttributeCombination overrides price & stock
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
                    return comboIds.SequenceEqual(selectedIds);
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
    public async Task<IActionResult> GetProductReviews(int productId)
    {
        var reviews = (await _reviewRepository.GetAllAsync(
            q => q.Where(r => r.ProductId == productId && r.IsApproved)
                  .OrderByDescending(r => r.Id)))
            .ToList();

        var customerIds = reviews.Select(r => r.CustomerId).Distinct().ToList();
        var customers = customerIds.Count > 0
            ? (await _customerRepository.GetAllAsync(
                q => q.Where(c => customerIds.Contains(c.Id))))
                .ToDictionary(c => c.Id)
            : new Dictionary<int, Customer>();

        var result = reviews.Select(r =>
        {
            customers.TryGetValue(r.CustomerId, out var c);
            var author = !string.IsNullOrWhiteSpace(r.Title)
                ? r.Title
                : (!string.IsNullOrWhiteSpace(c?.Username) ? c.Username : "کاربر دای‌تک");

            return new
            {
                id = r.Id,
                author,
                text = r.ReviewText,
                replyText = r.ReplyText ?? string.Empty,
                rating = r.Rating,
                helpfulYesTotal = r.HelpfulYesTotal,
                helpfulNoTotal = r.HelpfulNoTotal,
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
    }

    [HttpPost("/api/products/{productId:int}/reviews")]
    public async Task<IActionResult> CreateProductReview(int productId, [FromBody] CreateReviewRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { message = "متن دیدگاه نمی‌تواند خالی باشد" });

        var product = await _productRepository.GetByIdAsync(productId, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        if (!product.AllowCustomerReviews)
            return BadRequest(new { message = "ثبت دیدگاه برای این محصول توسط مدیر غیرفعال شده است" });

        var customer = await GetOrCreateGuestCustomerAsync();
        var rating = Math.Clamp(request.Rating, 1, 5);
        var now = DateTime.UtcNow;

        var review = new ProductReview
        {
            CustomerId = customer.Id,
            ProductId = productId,
            StoreId = 1,
            IsApproved = true,
            Title = string.IsNullOrWhiteSpace(request.Author) ? "کاربر دای‌تک" : request.Author.Trim(),
            ReviewText = request.Text.Trim(),
            ReplyText = string.Empty,
            Rating = rating,
            HelpfulYesTotal = 0,
            HelpfulNoTotal = 0,
            CreatedOnUtc = now
        };

        await _reviewRepository.InsertAsync(review, publishEvent: false);

        // Update product rating totals
        product.ApprovedRatingSum += rating;
        product.ApprovedTotalReviews += 1;
        await _productRepository.UpdateAsync(product, publishEvent: false);

        return Ok(new
        {
            id = review.Id,
            author = review.Title,
            text = review.ReviewText,
            replyText = review.ReplyText,
            rating = review.Rating,
            helpfulYesTotal = review.HelpfulYesTotal,
            helpfulNoTotal = review.HelpfulNoTotal,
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
        if (review == null || review.ProductId != productId)
            return NotFound(new { message = "دیدگاه یافت نشد" });

        if (request?.IsHelpful != false)
            review.HelpfulYesTotal += 1;
        else
            review.HelpfulNoTotal += 1;

        await _reviewRepository.UpdateAsync(review, publishEvent: false);

        return Ok(new
        {
            id = review.Id,
            helpfulYesTotal = review.HelpfulYesTotal,
            helpfulNoTotal = review.HelpfulNoTotal
        });
    }

    #endregion
}
