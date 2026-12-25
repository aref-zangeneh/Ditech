using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Entities.Festival;
using Domain.Entities.Guaranties;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Storefront;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Manufacturer> _manufacturerRepository;
    private readonly IRepository<ProductCategory> _productCategoryRepository;
    private readonly IRepository<ProductManufacturer> _productManufacturerRepository;
    private readonly IRepository<ProductPicture> _productPictureRepository;
    private readonly IRepository<ProductSpecificationAttribute> _productSpecRepository;
    private readonly IRepository<SpecificationAttributeOption> _specOptionRepository;
    private readonly IRepository<SpecificationAttribute> _specAttributeRepository;
    private readonly IRepository<RelatedProduct> _relatedProductRepository;
    private readonly IRepository<GiftProduct> _giftProductRepository;
    private readonly IRepository<Guaranty> _guarantyRepository;
    private readonly IRepository<ProductAttribute> _productAttributeRepository;
    private readonly IRepository<ProductAttributeMapping> _productAttributeMappingRepository;
    private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
    private readonly IRepository<ProductAttributeCombination> _productAttributeCombinationRepository;
    private readonly IRepository<ProductTag> _productTagRepository;
    private readonly IRepository<ProductProductTagMapping> _productTagMappingRepository;
    private readonly IRepository<Festival> _festivalRepository;
    private readonly IRepository<FestivalItem> _festivalItemRepository;
    private readonly IRepository<CrossSellProduct> _crossSellRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<ProductReview> _reviewRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Discount> _discountRepository;
    private readonly IRepository<DiscountProductMapping> _discountProductMappingRepository;

    public ProductsController(
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IRepository<Manufacturer> manufacturerRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<ProductManufacturer> productManufacturerRepository,
        IRepository<ProductPicture> productPictureRepository,
        IRepository<ProductSpecificationAttribute> productSpecRepository,
        IRepository<SpecificationAttributeOption> specOptionRepository,
        IRepository<SpecificationAttribute> specAttributeRepository,
        IRepository<RelatedProduct> relatedProductRepository,
        IRepository<GiftProduct> giftProductRepository,
        IRepository<Guaranty> guarantyRepository,
        IRepository<ProductAttribute> productAttributeRepository,
        IRepository<ProductAttributeMapping> productAttributeMappingRepository,
        IRepository<ProductAttributeValue> productAttributeValueRepository,
        IRepository<ProductAttributeCombination> productAttributeCombinationRepository,
        IRepository<ProductTag> productTagRepository,
        IRepository<ProductProductTagMapping> productTagMappingRepository,
        IRepository<Festival> festivalRepository,
        IRepository<FestivalItem> festivalItemRepository,
        IRepository<CrossSellProduct> crossSellRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<ProductReview> reviewRepository,
        IRepository<Setting> settingRepository,
        IRepository<Discount> discountRepository,
        IRepository<DiscountProductMapping> discountProductMappingRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _manufacturerRepository = manufacturerRepository;
        _productCategoryRepository = productCategoryRepository;
        _productManufacturerRepository = productManufacturerRepository;
        _productPictureRepository = productPictureRepository;
        _productSpecRepository = productSpecRepository;
        _specOptionRepository = specOptionRepository;
        _specAttributeRepository = specAttributeRepository;
        _relatedProductRepository = relatedProductRepository;
        _giftProductRepository = giftProductRepository;
        _guarantyRepository = guarantyRepository;
        _productAttributeRepository = productAttributeRepository;
        _productAttributeMappingRepository = productAttributeMappingRepository;
        _productAttributeValueRepository = productAttributeValueRepository;
        _productAttributeCombinationRepository = productAttributeCombinationRepository;
        _productTagRepository = productTagRepository;
        _productTagMappingRepository = productTagMappingRepository;
        _festivalRepository = festivalRepository;
        _festivalItemRepository = festivalItemRepository;
        _crossSellRepository = crossSellRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _reviewRepository = reviewRepository;
        _settingRepository = settingRepository;
        _discountRepository = discountRepository;
        _discountProductMappingRepository = discountProductMappingRepository;
    }

    private async Task<Dictionary<int, string>> LoadGuarantyLabelMapAsync()
    {
        var all = (await _guarantyRepository.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToList();
        var byId = all.ToDictionary(g => g.Id);
        var map = new Dictionary<int, string>();
        foreach (var g in all)
        {
            if (string.IsNullOrWhiteSpace(g.Name)) continue;
            var name = g.Name.Trim();
            if (g.ParentId.HasValue && byId.TryGetValue(g.ParentId.Value, out var parent) && !string.IsNullOrWhiteSpace(parent.Name))
            {
                var pName = parent.Name.Trim();
                map[g.Id] = name.Contains(pName, StringComparison.OrdinalIgnoreCase)
                    ? (name.Contains("گارانتی") ? name : $"گارانتی {name}")
                    : (name.Contains("گارانتی") ? $"{name} ({pName})" : $"گارانتی {name} ({pName})");
            }
            else
            {
                map[g.Id] = name.Contains("گارانتی") ? name : $"گارانتی {name}";
            }
        }
        return map;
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
            if (p.Price <= 0 || !mappings.TryGetValue(p.Id, out var dList) || dList.Count == 0)
                continue;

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

            if (best > 0m)
                result[p.Id] = Math.Min(p.Price, best);
        }

        return result;
    }

    private async Task<SearchAndOffersConfig> LoadSearchAndOffersConfigAsync()
    {
        var setting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SearchAndOffersConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();
        return SearchAndOffersConfig.DeserializeOrDefault(setting?.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] string sort = "latest",
        [FromQuery] string q = null,
        [FromQuery] string category = null,
        [FromQuery] string brand = null,
        [FromQuery] string tag = null,
        [FromQuery(Name = "min_price")] decimal? minPrice = null,
        [FromQuery(Name = "max_price")] decimal? maxPrice = null,
        [FromQuery] bool? inStock = null,
        [FromQuery] bool? hasWarranty = null,
        [FromQuery] bool? onlyDiscounted = null,
        [FromQuery] bool? bundlesOnly = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var workingProducts = (await _productRepository.GetAllAsync(
            query => query.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).ToList();

        var allCategories = (await _categoryRepository.GetAllAsync(
            q => q.Where(c => c.Published && !c.Deleted),
            includeDeleted: false)).ToList();
        var categories = allCategories.ToDictionary(c => c.Id, c => c.Name);
        var allManufacturers = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var brands = allManufacturers.ToDictionary(m => m.Id, m => m.Name);
        var manufacturerById = allManufacturers.ToDictionary(m => m.Id);

        var allProdCatMappings = await _productCategoryRepository.GetAllAsync(q => q);
        var prodCatIds = allProdCatMappings
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.CategoryId).ToHashSet());

        var prodCats = allProdCatMappings
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        var allProdBrandMappings = (await _productManufacturerRepository.GetAllAsync(q => q)).ToList();
        var prodBrands = allProdBrandMappings
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        var prodBrandImages = allProdBrandMappings
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => manufacturerById.TryGetValue(x.ManufacturerId, out var m) ? ResolveBrandImage(m) : string.Empty)
                      .FirstOrDefault(img => !string.IsNullOrWhiteSpace(img)) ?? string.Empty);

        var prodPictures = (await _productPictureRepository.GetAllAsync(q => q))
            .GroupBy(pp => pp.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

        var categoryFilter = ParseCsv(category);
        var brandFilter = ParseCsv(brand);

        // Expand selected category names to include all descendant subcategory IDs
        HashSet<int> expandedCategoryIds = null;
        if (categoryFilter.Count > 0)
        {
            var matchedIds = allCategories
                .Where(c => categoryFilter.Contains(c.Name, StringComparer.OrdinalIgnoreCase))
                .Select(c => c.Id)
                .ToList();

            expandedCategoryIds = new HashSet<int>(matchedIds);
            var queue = new Queue<int>(matchedIds);
            while (queue.Count > 0)
            {
                var parentId = queue.Dequeue();
                foreach (var child in allCategories.Where(c => c.ParentCategoryId == parentId))
                {
                    if (expandedCategoryIds.Add(child.Id))
                        queue.Enqueue(child.Id);
                }
            }
        }

        var guarantyLabels = await LoadGuarantyLabelMapAsync();
        var productDiscounts = await LoadActiveProductDiscountMapAsync(workingProducts);
        var productById = workingProducts.ToDictionary(p => p.Id);
        var allDtos = workingProducts
            .Select(p => MapToDto(p, prodCats, prodBrands, prodPictures, prodBrandImages, guarantyLabels, productDiscounts))
            .ToList();
        IEnumerable<ProductDto> filtered = allDtos;

        Dictionary<int, int> searchScores = null;
        if (!string.IsNullOrWhiteSpace(q))
        {
            var normalizedQuery = NormalizeSearchText(q);
            var tokens = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length > 0)
            {
                var productIds = workingProducts.Select(p => p.Id).ToHashSet();

                // Load all searchable metadata for published products
                var allSpecs = (await _productSpecRepository.GetAllAsync(
                    s => s.Where(x => productIds.Contains(x.ProductId)))).ToList();
                var specOptions = (await _specOptionRepository.GetAllAsync(x => x))
                    .ToDictionary(o => o.Id);
                var specAttrs = (await _specAttributeRepository.GetAllAsync(x => x))
                    .ToDictionary(a => a.Id);

                var allAttrMappings = (await _productAttributeMappingRepository.GetAllAsync(
                    m => m.Where(x => productIds.Contains(x.ProductId)))).ToList();
                var prodAttrs = (await _productAttributeRepository.GetAllAsync(x => x))
                    .ToDictionary(a => a.Id);
                var attrMappingIds = allAttrMappings.Select(m => m.Id).ToHashSet();
                var allAttrValues = attrMappingIds.Count > 0
                    ? (await _productAttributeValueRepository.GetAllAsync(
                        v => v.Where(x => attrMappingIds.Contains(x.ProductAttributeMappingId)))).ToList()
                    : new List<ProductAttributeValue>();

                var allCombos = (await _productAttributeCombinationRepository.GetAllAsync(
                    c => c.Where(x => productIds.Contains(x.ProductId)))).ToList();

                var allGuaranties = (await _guarantyRepository.GetAllAsync(x => x))
                    .Where(g => !g.IsDeleted)
                    .ToDictionary(g => g.Id, g => g.Name);

                var allTagMappings = (await _productTagMappingRepository.GetAllAsync(
                    tm => tm.Where(x => productIds.Contains(x.ProductId)))).ToList();
                var allTags = allTagMappings.Count > 0
                    ? (await _productTagRepository.GetAllAsync(x => x)).ToDictionary(t => t.Id, t => t.Name)
                    : new Dictionary<int, string>();

                var specsByProd = allSpecs.GroupBy(s => s.ProductId).ToDictionary(g => g.Key, g => g.ToList());
                var attrMappingsByProd = allAttrMappings.GroupBy(m => m.ProductId).ToDictionary(g => g.Key, g => g.ToList());
                var attrValuesByMapping = allAttrValues.GroupBy(v => v.ProductAttributeMappingId).ToDictionary(g => g.Key, g => g.ToList());
                var combosByProd = allCombos.GroupBy(c => c.ProductId).ToDictionary(g => g.Key, g => g.ToList());
                var tagsByProd = allTagMappings.GroupBy(tm => tm.ProductId).ToDictionary(g => g.Key, g => g.ToList());
                var categoriesById = allCategories.ToDictionary(c => c.Id);

                searchScores = new Dictionary<int, int>();
                var matchedProductIds = new HashSet<int>();

                foreach (var p in workingProducts)
                {
                    var sb = new StringBuilder();
                    void AppendPart(string text)
                    {
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            sb.Append(' ');
                            sb.Append(text);
                        }
                    }

                    // 1. Core product fields
                    AppendPart(p.Name);
                    AppendPart(p.ShortDescription);
                    AppendPart(p.FullDescription);
                    AppendPart(p.Sku);
                    AppendPart(p.ManufacturerPartNumber);
                    AppendPart(p.Gtin);
                    AppendPart(p.MetaTitle);
                    AppendPart(p.MetaKeywords);
                    AppendPart(p.MetaDescription);

                    // Compact alphanumeric form of Name & SKU so "ehtw7100" matches "EH-TW7100"
                    if (!string.IsNullOrWhiteSpace(p.Sku))
                        AppendPart(Regex.Replace(p.Sku, @"[^a-zA-Z0-9\u0600-\u06FF]+", ""));
                    if (!string.IsNullOrWhiteSpace(p.Name))
                        AppendPart(Regex.Replace(p.Name, @"[-_/]+", ""));

                    // 2. All Categories + Parent Categories
                    if (prodCatIds.TryGetValue(p.Id, out var cIds))
                    {
                        foreach (var cid in cIds)
                        {
                            var curId = cid;
                            var guard = 0;
                            while (curId > 0 && guard++ < 6 && categoriesById.TryGetValue(curId, out var cat))
                            {
                                AppendPart(cat.Name);
                                curId = cat.ParentCategoryId;
                            }
                        }
                    }

                    // 3. All Brands / Manufacturers
                    if (prodBrands.TryGetValue(p.Id, out var bNames))
                    {
                        foreach (var b in bNames) AppendPart(b);
                    }

                    // 4. Guaranty
                    if (p.GuarantyId.HasValue && allGuaranties.TryGetValue(p.GuarantyId.Value, out var gName))
                        AppendPart(gName);

                    // 5. Specification Attributes & Options & Custom Values
                    if (specsByProd.TryGetValue(p.Id, out var pSpecs))
                    {
                        foreach (var s in pSpecs)
                        {
                            AppendPart(s.CustomValue);
                            if (specOptions.TryGetValue(s.SpecificationAttributeOptionId, out var opt))
                            {
                                AppendPart(opt.Name);
                                if (specAttrs.TryGetValue(opt.SpecificationAttributeId, out var sa))
                                    AppendPart(sa.Name);
                            }
                        }
                    }

                    // 6. Product Attributes & Values (e.g., رنگ: آبی، قرمز)
                    if (attrMappingsByProd.TryGetValue(p.Id, out var pAttrMaps))
                    {
                        foreach (var m in pAttrMaps)
                        {
                            AppendPart(m.TextPrompt);
                            if (prodAttrs.TryGetValue(m.ProductAttributeId, out var pa))
                                AppendPart(pa.Name);
                            if (attrValuesByMapping.TryGetValue(m.Id, out var vals))
                            {
                                foreach (var v in vals) AppendPart(v.Name);
                            }
                        }
                    }

                    // 7. Attribute Combinations (variant SKUs, MPN, GTIN)
                    if (combosByProd.TryGetValue(p.Id, out var pCombos))
                    {
                        foreach (var combo in pCombos)
                        {
                            AppendPart(combo.Sku);
                            AppendPart(combo.ManufacturerPartNumber);
                            AppendPart(combo.Gtin);
                            if (!string.IsNullOrWhiteSpace(combo.Sku))
                                AppendPart(Regex.Replace(combo.Sku, @"[^a-zA-Z0-9\u0600-\u06FF]+", ""));
                        }
                    }

                    // 8. Product Tags
                    if (tagsByProd.TryGetValue(p.Id, out var pTags))
                    {
                        foreach (var tm in pTags)
                        {
                            if (allTags.TryGetValue(tm.ProductTagId, out var tName))
                                AppendPart(tName);
                        }
                    }

                    var corpus = NormalizeSearchText(sb.ToString());
                    if (tokens.All(tok => corpus.Contains(tok, StringComparison.Ordinal)))
                    {
                        matchedProductIds.Add(p.Id);

                        // Relevance score: prioritize Title & SKU matches over description/specs
                        var normTitle = NormalizeSearchText(p.Name);
                        var normSku = NormalizeSearchText(p.Sku);
                        var score = 1;
                        if (normTitle.Contains(normalizedQuery, StringComparison.Ordinal)) score += 100;
                        if (normSku.Contains(normalizedQuery, StringComparison.Ordinal)) score += 80;
                        score += tokens.Count(tok => normTitle.Contains(tok, StringComparison.Ordinal)) * 20;
                        searchScores[p.Id] = score;
                    }
                }

                filtered = filtered.Where(p => matchedProductIds.Contains(p.Id));
            }
        }

        if (expandedCategoryIds != null)
        {
            filtered = filtered.Where(p =>
                prodCatIds.TryGetValue(p.Id, out var cIds) && cIds.Overlaps(expandedCategoryIds));
        }

        if (brandFilter.Count > 0)
        {
            filtered = filtered.Where(p =>
                (prodBrands.TryGetValue(p.Id, out var bList) && bList.Any(b => brandFilter.Contains(b, StringComparer.OrdinalIgnoreCase))) ||
                brandFilter.Contains(p.Brand, StringComparer.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue && minPrice.Value > 0)
            filtered = filtered.Where(p => p.EffectivePrice >= minPrice.Value);

        if (maxPrice.HasValue && maxPrice.Value > 0)
            filtered = filtered.Where(p => p.EffectivePrice <= maxPrice.Value);

        if (inStock == true)
            filtered = filtered.Where(p => !p.IsOutOfStock);

        if (hasWarranty == true)
            filtered = filtered.Where(p => p.HasWarranty);

        if (onlyDiscounted == true)
            filtered = filtered.Where(p => p.OffPercent.HasValue && p.OffPercent.Value > 0);

        if (bundlesOnly == true)
            filtered = filtered.Where(p => p.IsBundle);

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var tagFilter = ParseCsv(tag).Select(NormalizeSearchText).Where(t => !string.IsNullOrEmpty(t)).ToHashSet();
            if (tagFilter.Count > 0)
            {
                var matchedTagIds = (await _productTagRepository.GetAllAsync(t => t))
                    .Where(t => tagFilter.Contains(NormalizeSearchText(t.Name)))
                    .Select(t => t.Id)
                    .ToHashSet();

                if (matchedTagIds.Count > 0)
                {
                    var taggedProductIds = (await _productTagMappingRepository.GetAllAsync(
                        m => m.Where(x => matchedTagIds.Contains(x.ProductTagId))))
                        .Select(m => m.ProductId)
                        .ToHashSet();

                    filtered = filtered.Where(p => taggedProductIds.Contains(p.Id));
                }
                else
                {
                    filtered = Enumerable.Empty<ProductDto>();
                }
            }
        }

        filtered = sort?.ToLowerInvariant() switch
        {
            "cheap" => filtered.OrderBy(p => p.EffectivePrice),
            "expensive" => filtered.OrderByDescending(p => p.EffectivePrice),
            "bestseller" => filtered.OrderByDescending(p => p.Badge == "پرفروش").ThenByDescending(p => p.Point),
            "recommended" => filtered.OrderByDescending(p => p.Badge == "پیشنهاد دایتک").ThenByDescending(p => p.Point),
            _ => searchScores != null
                ? filtered.OrderByDescending(p => searchScores.TryGetValue(p.Id, out var sc) ? sc : 0).ThenByDescending(p => p.CreatedOnUtc)
                : filtered.OrderByDescending(p => p.CreatedOnUtc)
        };

        var list = filtered.ToList();
        var totalItems = list.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        // Compute dynamic catalog facets for PLP sidebar (price slider bounds & counts)
        var rawMaxPrice = allDtos.Count > 0 ? allDtos.Max(p => p.EffectivePrice) : 160000000m;
        var roundedMaxPrice = Math.Max(10000000m, Math.Ceiling(rawMaxPrice / 5000000m) * 5000000m);

        return Ok(new
        {
            products = paged,
            pagination = new
            {
                page,
                pageSize,
                totalItems,
                totalPages
            },
            facets = new
            {
                minPrice = 0m,
                maxPrice = roundedMaxPrice,
                inStockCount = allDtos.Count(p => !p.IsOutOfStock),
                warrantyCount = allDtos.Count(p => p.HasWarranty),
                discountedCount = allDtos.Count(p => p.OffPercent.HasValue && p.OffPercent.Value > 0)
            }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id, includeDeleted: false);
        if (product == null || !product.Published)
            return NotFound(new { message = "محصول مورد نظر یافت نشد" });

        var categories = (await _categoryRepository.GetAllAsync(q => q, includeDeleted: false))
            .ToDictionary(c => c.Id, c => c.Name);
        var allManufacturers = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var brands = allManufacturers.ToDictionary(m => m.Id, m => m.Name);
        var manufacturerById = allManufacturers.ToDictionary(m => m.Id);

        var prodCats = (await _productCategoryRepository.GetAllAsync(q => q.Where(x => x.ProductId == id)))
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        var prodBrandMappings = (await _productManufacturerRepository.GetAllAsync(q => q.Where(x => x.ProductId == id))).ToList();
        var prodBrands = prodBrandMappings
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());
        var prodBrandImages = prodBrandMappings
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => manufacturerById.TryGetValue(x.ManufacturerId, out var m) ? ResolveBrandImage(m) : string.Empty)
                      .FirstOrDefault(img => !string.IsNullOrWhiteSpace(img)) ?? string.Empty);

        var prodPictures = (await _productPictureRepository.GetAllAsync(q => q.Where(pp => pp.ProductId == id)))
            .GroupBy(pp => pp.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

        var guarantyLabels = await LoadGuarantyLabelMapAsync();
        var productDiscounts = await LoadActiveProductDiscountMapAsync(new[] { product });
        var dto = MapToDto(product, prodCats, prodBrands, prodPictures, prodBrandImages, guarantyLabels, productDiscounts);

        // Load Specification Attributes configured in Admin
        var productSpecs = (await _productSpecRepository.GetAllAsync(
            q => q.Where(s => s.ProductId == id && s.ShowOnProductPage).OrderBy(s => s.DisplayOrder)))
            .ToList();

        if (productSpecs.Count > 0)
        {
            var optionIds = productSpecs.Select(s => s.SpecificationAttributeOptionId).Distinct().ToList();
            var options = (await _specOptionRepository.GetAllAsync(
                q => q.Where(o => optionIds.Contains(o.Id)))).ToDictionary(o => o.Id);

            var attrIds = options.Values.Select(o => o.SpecificationAttributeId).Distinct().ToList();
            var attrs = attrIds.Count > 0
                ? (await _specAttributeRepository.GetAllAsync(
                    q => q.Where(a => attrIds.Contains(a.Id)))).ToDictionary(a => a.Id)
                : new Dictionary<int, SpecificationAttribute>();

            foreach (var spec in productSpecs)
            {
                string name = string.Empty;
                string value = spec.CustomValue ?? string.Empty;

                if (options.TryGetValue(spec.SpecificationAttributeOptionId, out var opt))
                {
                    if (string.IsNullOrWhiteSpace(value))
                        value = opt.Name;
                    if (attrs.TryGetValue(opt.SpecificationAttributeId, out var attr))
                        name = attr.Name;
                }

                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(value))
                {
                    dto.Specifications.Add(new ProductSpecDto
                    {
                        Name = name,
                        Value = value,
                        Highlight = spec.Highlight
                    });
                }
            }
        }

        // Load Related Products configured in Admin
        var relatedMappings = (await _relatedProductRepository.GetAllAsync(
            q => q.Where(rp => rp.ProductId1 == id).OrderBy(rp => rp.DisplayOrder)))
            .Select(rp => rp.ProductId2)
            .Distinct()
            .ToList();

        dto.RelatedProductIds = relatedMappings;

        // Load Product Attributes (variants like Color, Capacity) & Combinations (per-variant price/stock)
        var mappings = (await _productAttributeMappingRepository.GetAllAsync(
            q => q.Where(m => m.ProductId == id).OrderBy(m => m.DisplayOrder)))
            .ToList();

        if (mappings.Count > 0)
        {
            var attrIds = mappings.Select(m => m.ProductAttributeId).Distinct().ToList();
            var attrs = (await _productAttributeRepository.GetAllAsync(
                q => q.Where(a => attrIds.Contains(a.Id)))).ToDictionary(a => a.Id);

            var mappingIds = mappings.Select(m => m.Id).ToList();
            var values = (await _productAttributeValueRepository.GetAllAsync(
                q => q.Where(v => mappingIds.Contains(v.ProductAttributeMappingId)).OrderBy(v => v.DisplayOrder)))
                .GroupBy(v => v.ProductAttributeMappingId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var m in mappings)
            {
                attrs.TryGetValue(m.ProductAttributeId, out var attr);
                values.TryGetValue(m.Id, out var valList);

                dto.Attributes.Add(new ProductAttributeDto
                {
                    MappingId = m.Id,
                    AttributeId = m.ProductAttributeId,
                    Name = !string.IsNullOrWhiteSpace(m.TextPrompt) ? m.TextPrompt : (attr?.Name ?? "ویژگی"),
                    ControlTypeId = m.AttributeControlTypeId,
                    IsRequired = m.IsRequired,
                    Values = (valList ?? new List<ProductAttributeValue>()).Select(v => new ProductAttributeValueDto
                    {
                        Id = v.Id,
                        Name = v.Name,
                        ColorRgb = v.ColorSquaresRgb ?? string.Empty,
                        PriceAdjustment = v.PriceAdjustment,
                        PriceAdjustmentUsePercentage = v.PriceAdjustmentUsePercentage,
                        IsPreSelected = v.IsPreSelected,
                        PictureUrl = v.PictureId > 0 ? $"/api/pictures/{v.PictureId}" : string.Empty
                    }).ToList()
                });
            }

            var combos = (await _productAttributeCombinationRepository.GetAllAsync(
                q => q.Where(c => c.ProductId == id).OrderBy(c => c.DisplayOrder)))
                .ToList();

            foreach (var combo in combos)
            {
                dto.Combinations.Add(new ProductAttributeCombinationDto
                {
                    Id = combo.Id,
                    ValueIds = ParseCombinationValueIds(combo.AttributesXml),
                    Sku = combo.Sku ?? string.Empty,
                    StockQuantity = combo.StockQuantity,
                    AllowOutOfStockOrders = combo.AllowOutOfStockOrders,
                    OverriddenPrice = combo.OverriddenPrice,
                    OldPrice = combo.OldPrice,
                    PictureUrl = combo.PictureId > 0 ? $"/api/pictures/{combo.PictureId}" : string.Empty
                });
            }
        }

        // Load Bundle / Grouped Child Products when ProductType is GroupedProduct (10)
        if (product.ProductTypeId == (int)ProductType.GroupedProduct)
        {
            dto.IsBundle = true;

            var childIdOrder = new List<int>();

            // 1. Primary ordered many-to-many bundle items stored in RequiredProductIds
            if (!string.IsNullOrWhiteSpace(product.RequiredProductIds))
            {
                foreach (var rawPart in product.RequiredProductIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (int.TryParse(rawPart, out var parsedId) && parsedId > 0 && parsedId != id && !childIdOrder.Contains(parsedId))
                        childIdOrder.Add(parsedId);
                }
            }

            // 2. Backwards-compatible legacy children grouped via ParentGroupedProductId
            var groupedChildren = (await _productRepository.GetAllAsync(
                q => q.Where(p => p.ParentGroupedProductId == id && p.Published && !p.Deleted)
                      .OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id),
                includeDeleted: false)).ToList();
            foreach (var gc in groupedChildren)
                if (!childIdOrder.Contains(gc.Id)) childIdOrder.Add(gc.Id);

            if (childIdOrder.Count > 0)
            {
                var childProducts = (await _productRepository.GetAllAsync(
                    q => q.Where(p => childIdOrder.Contains(p.Id) && p.Published && !p.Deleted),
                    includeDeleted: false)).ToDictionary(p => p.Id);

                var childCats = (await _productCategoryRepository.GetAllAsync(
                    q => q.Where(x => childIdOrder.Contains(x.ProductId))))
                    .GroupBy(pc => pc.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                              .Where(n => !string.IsNullOrEmpty(n))
                              .ToList());

                var childBrands = (await _productManufacturerRepository.GetAllAsync(
                    q => q.Where(x => childIdOrder.Contains(x.ProductId))))
                    .GroupBy(pm => pm.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                              .Where(n => !string.IsNullOrEmpty(n))
                              .ToList());

                var childPics = (await _productPictureRepository.GetAllAsync(
                    q => q.Where(pp => childIdOrder.Contains(pp.ProductId))))
                    .GroupBy(pp => pp.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

                var childSpecsRaw = (await _productSpecRepository.GetAllAsync(
                    q => q.Where(s => childIdOrder.Contains(s.ProductId) && s.ShowOnProductPage)
                          .OrderBy(s => s.DisplayOrder)))
                    .ToList();

                var childSpecOptionIds = childSpecsRaw.Select(s => s.SpecificationAttributeOptionId).Distinct().ToList();
                var childSpecOptions = childSpecOptionIds.Count > 0
                    ? (await _specOptionRepository.GetAllAsync(q => q.Where(o => childSpecOptionIds.Contains(o.Id))))
                        .ToDictionary(o => o.Id)
                    : new Dictionary<int, SpecificationAttributeOption>();

                var childSpecAttrIds = childSpecOptions.Values.Select(o => o.SpecificationAttributeId).Distinct().ToList();
                var childSpecAttrs = childSpecAttrIds.Count > 0
                    ? (await _specAttributeRepository.GetAllAsync(q => q.Where(a => childSpecAttrIds.Contains(a.Id))))
                        .ToDictionary(a => a.Id)
                    : new Dictionary<int, SpecificationAttribute>();

                var childSpecsByProduct = childSpecsRaw.GroupBy(s => s.ProductId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var childGuarantyIds = childProducts.Values
                    .Where(cp => cp.GuarantyId.HasValue && cp.GuarantyId.Value > 0)
                    .Select(cp => cp.GuarantyId!.Value)
                    .Distinct()
                    .ToList();
                var childGuarantyMap = childGuarantyIds.Count > 0
                    ? (await _guarantyRepository.GetAllAsync(
                        q => q.Where(g => childGuarantyIds.Contains(g.Id) && !g.IsDeleted)))
                        .ToDictionary(g => g.Id, g => g.Name)
                    : new Dictionary<int, string>();

                decimal individualSum = 0m;

                foreach (var cid in childIdOrder)
                {
                    if (!childProducts.TryGetValue(cid, out var cp)) continue;

                    var cpImg = childPics.TryGetValue(cp.Id, out var cpPicList) && cpPicList.Count > 0
                        ? cpPicList[0]
                        : (!string.IsNullOrWhiteSpace(cp.AdminComment) && cp.AdminComment.StartsWith("/")
                            ? cp.AdminComment
                            : "/images/blog1.png");

                    var cpSpecs = new List<ProductSpecDto>();
                    if (childSpecsByProduct.TryGetValue(cp.Id, out var specList))
                    {
                        foreach (var sp in specList)
                        {
                            string sName = string.Empty;
                            string sVal = sp.CustomValue ?? string.Empty;
                            if (childSpecOptions.TryGetValue(sp.SpecificationAttributeOptionId, out var opt))
                            {
                                if (string.IsNullOrWhiteSpace(sVal)) sVal = opt.Name;
                                if (childSpecAttrs.TryGetValue(opt.SpecificationAttributeId, out var sa)) sName = sa.Name;
                            }
                            if (!string.IsNullOrWhiteSpace(sName) && !string.IsNullOrWhiteSpace(sVal))
                                cpSpecs.Add(new ProductSpecDto { Name = sName, Value = sVal, Highlight = sp.Highlight });
                        }
                    }

                    individualSum += cp.Price;

                    dto.BundleItems.Add(new BundleItemDto
                    {
                        Id = cp.Id,
                        Sku = cp.Sku ?? string.Empty,
                        Title = cp.Name,
                        Image = cpImg,
                        Price = cp.OldPrice > cp.Price && cp.Price > 0 ? cp.OldPrice : cp.Price,
                        EffectivePrice = cp.Price,
                        Brand = childBrands.TryGetValue(cp.Id, out var cb) && cb.Count > 0 ? cb[0] : string.Empty,
                        Category = childCats.TryGetValue(cp.Id, out var cc) && cc.Count > 0 ? cc[0] : string.Empty,
                        WarrantyTitle = cp.GuarantyId.HasValue && cp.GuarantyId.Value > 0 &&
                            childGuarantyMap.TryGetValue(cp.GuarantyId.Value, out var gName) && !string.IsNullOrWhiteSpace(gName)
                                ? gName
                                : string.Empty,
                        IsOutOfStock = cp.StockQuantity <= 0,
                        Specifications = cpSpecs
                    });
                }

                // Fallback bundle image to first child image when bundle itself has no uploaded picture
                if (dto.BundleItems.Count > 0 && (string.IsNullOrWhiteSpace(dto.Image) || dto.Image == "/images/blog1.png"))
                {
                    var firstRealImg = dto.BundleItems.Select(b => b.Image).FirstOrDefault(img => !string.IsNullOrWhiteSpace(img) && img != "/images/blog1.png");
                    if (!string.IsNullOrWhiteSpace(firstRealImg))
                    {
                        dto.Image = firstRealImg;
                        if (dto.Images.Count == 0 || (dto.Images.Count == 1 && dto.Images[0] == "/images/blog1.png"))
                            dto.Images = new List<string> { firstRealImg };
                    }
                }

                // Compute effective bundle price & savings cleanly
                if (dto.EffectivePrice <= 0 && individualSum > 0)
                {
                    dto.Price = individualSum;
                    dto.EffectivePrice = individualSum;
                    dto.Off = null;
                    dto.OffPercent = null;
                    dto.BundleSavings = 0m;
                }
                else if (individualSum > dto.EffectivePrice && dto.EffectivePrice > 0)
                {
                    dto.BundleSavings = individualSum - dto.EffectivePrice;
                    if (dto.Price < individualSum)
                    {
                        dto.Price = individualSum;
                        dto.Off = dto.EffectivePrice;
                        dto.OffPercent = (int)Math.Round((individualSum - dto.EffectivePrice) / individualSum * 100m, MidpointRounding.AwayFromZero);
                    }
                }
                else if (product.OldPrice > dto.EffectivePrice && dto.EffectivePrice > 0)
                {
                    dto.BundleSavings = product.OldPrice - dto.EffectivePrice;
                }
            }
        }

        // Resolve Active Festival / Discount Countdown End Date
        var nowUtc = DateTime.UtcNow;
        var prodFestivalItems = (await _festivalItemRepository.GetAllAsync(
            q => q.Where(fi => fi.ItemId == id))).ToList();
        if (prodFestivalItems.Count > 0)
        {
            var fIds = prodFestivalItems.Select(fi => fi.FestivalId).Distinct().ToList();
            var activeFest = (await _festivalRepository.GetAllAsync(
                q => q.Where(f => fIds.Contains(f.Id) && f.Published && !f.Deleted),
                includeDeleted: false))
                .Where(f => (f.StartDate == default || f.StartDate <= nowUtc) && (f.EndDate == default || f.EndDate > nowUtc))
                .OrderBy(f => f.EndDate)
                .FirstOrDefault();

            if (activeFest != null)
            {
                dto.FestivalName = activeFest.Name ?? "تخفیف ویژه";
                if (activeFest.EndDate > nowUtc)
                {
                    var endUtc = DateTime.SpecifyKind(activeFest.EndDate, DateTimeKind.Utc);
                    dto.SpecialPriceEndDateUtc = endUtc;
                    dto.DiscountEndDateUtc = endUtc;
                }
            }
        }

        if (!dto.DiscountEndDateUtc.HasValue && product.AvailableEndDateTimeUtc.HasValue && product.AvailableEndDateTimeUtc.Value > nowUtc)
        {
            var endUtc = DateTime.SpecifyKind(product.AvailableEndDateTimeUtc.Value, DateTimeKind.Utc);
            dto.SpecialPriceEndDateUtc = endUtc;
            dto.DiscountEndDateUtc = endUtc;
        }
        else if (!dto.DiscountEndDateUtc.HasValue && dto.OffPercent.HasValue && dto.OffPercent.Value > 0)
        {
            // Synchronized 48-hour promo window for discounted items without an explicit Festival end date
            var endUtc = DateTime.SpecifyKind(nowUtc.Date.AddDays(2), DateTimeKind.Utc);
            dto.SpecialPriceEndDateUtc = endUtc;
            dto.DiscountEndDateUtc = endUtc;
        }

        // Load Custom Highlights & Gift Metadata from GenericAttribute
        var productMetaAttrs = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "Product" && a.EntityId == id))).ToList();

        var highlightsAttr = productMetaAttrs.FirstOrDefault(a => a.Key == "Highlights");
        if (highlightsAttr != null && !string.IsNullOrWhiteSpace(highlightsAttr.Value))
        {
            try
            {
                var parsed = JsonConvert.DeserializeObject<List<string>>(highlightsAttr.Value);
                if (parsed != null && parsed.Count > 0)
                    dto.Highlights = parsed.Where(s => !string.IsNullOrWhiteSpace(s)).Take(4).ToList();
            }
            catch { }
        }
        if (dto.Highlights.Count == 0)
        {
            dto.Highlights = BuildDefaultHighlights(dto);
        }

        dto.Weight = product.Weight;
        dto.Length = product.Length;
        dto.Width = product.Width;
        dto.Height = product.Height;
        dto.WeightUnit = "کیلوگرم";
        dto.DimensionUnit = "سانتی‌متر";

        // Load real GiftProducts mapped to this product (ProductId1 == current product X -> ProductId2 == gift product Y)
        var giftMappings = (await _giftProductRepository.GetAllAsync(
            q => q.Where(gp => gp.ProductId1 == id).OrderBy(gp => gp.DisplayOrder).ThenBy(gp => gp.Id))).ToList();

        if (giftMappings.Count > 0)
        {
            var giftIds = giftMappings.Select(gp => gp.ProductId2).Distinct().ToList();
            var giftEntities = (await _productRepository.GetAllAsync(
                q => q.Where(p => giftIds.Contains(p.Id) && !p.Deleted && p.Published),
                includeDeleted: false)).ToDictionary(p => p.Id);

            var giftPicMap = (await _productPictureRepository.GetAllAsync(
                q => q.Where(pp => giftIds.Contains(pp.ProductId))))
                .GroupBy(pp => pp.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").FirstOrDefault() ?? string.Empty);

            foreach (var gm in giftMappings)
            {
                if (!giftEntities.TryGetValue(gm.ProductId2, out var gp))
                    continue;
                var gpImg = giftPicMap.TryGetValue(gp.Id, out var picUrl) && !string.IsNullOrWhiteSpace(picUrl)
                    ? picUrl
                    : (!string.IsNullOrWhiteSpace(gp.AdminComment) && gp.AdminComment.StartsWith("/") ? gp.AdminComment : "/images/portable-projector.png");
                dto.GiftProducts.Add(new ProductGiftItemDto
                {
                    Id = gp.Id,
                    Title = gp.Name,
                    Image = gpImg
                });
            }

            if (dto.GiftProducts.Count > 0)
            {
                dto.HasGift = true;
                dto.GiftProductId = dto.GiftProducts[0].Id;
                dto.GiftTitle = dto.GiftProducts[0].Title;
                dto.GiftImage = dto.GiftProducts[0].Image;
            }
        }
        else
        {
            var giftAttr = productMetaAttrs.FirstOrDefault(a => a.Key == "GiftInfo");
            if (giftAttr != null && !string.IsNullOrWhiteSpace(giftAttr.Value))
            {
                try
                {
                    var giftObj = JsonConvert.DeserializeObject<ProductGiftInfo>(giftAttr.Value);
                    if (giftObj != null)
                    {
                        dto.HasGift = giftObj.HasGift;
                        dto.GiftTitle = giftObj.Title ?? string.Empty;
                        dto.GiftImage = giftObj.Image ?? string.Empty;
                    }
                }
                catch { }
            }
        }

        // Load Satisfaction Counts (GenericAttribute votes + baseline approved reviews)
        var satVotes = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.EntityId == id))).ToList();
        var voteLikes = satVotes.Count(v => string.Equals(v.Value, "like", StringComparison.OrdinalIgnoreCase));
        var voteDislikes = satVotes.Count(v => string.Equals(v.Value, "dislike", StringComparison.OrdinalIgnoreCase));

        var prodReviews = (await _reviewRepository.GetAllAsync(
            q => q.Where(r => r.ProductId == id && r.IsApproved))).ToList();
        var reviewPositive = prodReviews.Count(r => r.Rating >= 4);
        var reviewNegative = prodReviews.Count(r => r.Rating <= 2);
        var baselineSatisfied = Math.Max(reviewPositive, product.ApprovedTotalReviews > 0 ? Math.Max(1, (int)Math.Round(dto.Point * 4)) : 12);

        dto.SatisfiedCount = baselineSatisfied + voteLikes;
        dto.DissatisfiedCount = reviewNegative + voteDislikes;

        // Load Quick Accessories (CrossSellProduct -> RelatedProduct -> complementary in-stock catalog items)
        var crossSellIds = (await _crossSellRepository.GetAllAsync(
            q => q.Where(cs => cs.ProductId1 == id)))
            .Select(cs => cs.ProductId2)
            .Where(pid => pid != id)
            .Distinct()
            .ToList();

        var accIdOrder = new List<int>();
        foreach (var cid in crossSellIds) if (!accIdOrder.Contains(cid)) accIdOrder.Add(cid);
        foreach (var rid in relatedMappings) if (rid != id && !accIdOrder.Contains(rid)) accIdOrder.Add(rid);

        var allPublishedForAcc = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted && p.StockQuantity > 0 && p.Id != id),
            includeDeleted: false)).ToList();
        var pubAccMap = allPublishedForAcc.ToDictionary(p => p.Id);

        foreach (var p in allPublishedForAcc.OrderByDescending(x => x.DisplayOrder).ThenByDescending(x => x.Id))
        {
            if (accIdOrder.Count >= 6) break;
            if (!accIdOrder.Contains(p.Id)) accIdOrder.Add(p.Id);
        }

        var selectedAccIds = accIdOrder.Where(aid => pubAccMap.ContainsKey(aid)).Take(6).ToList();
        if (selectedAccIds.Count > 0)
        {
            var accPics = (await _productPictureRepository.GetAllAsync(
                q => q.Where(pp => selectedAccIds.Contains(pp.ProductId))))
                .GroupBy(pp => pp.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

            foreach (var aid in selectedAccIds)
            {
                var ap = pubAccMap[aid];
                var aHasDisc = ap.OldPrice > ap.Price && ap.Price > 0;
                var aOffPct = aHasDisc ? (int?)Math.Round((double)((ap.OldPrice - ap.Price) / ap.OldPrice * 100m)) : null;
                var aImg = accPics.TryGetValue(ap.Id, out var aPicList) && aPicList.Count > 0
                    ? aPicList[0]
                    : (!string.IsNullOrWhiteSpace(ap.AdminComment) && ap.AdminComment.StartsWith("/") ? ap.AdminComment : "/images/blog1.png");

                dto.QuickAccessories.Add(new QuickAccessoryDto
                {
                    Id = ap.Id,
                    Title = ap.Name,
                    Image = aImg,
                    Price = aHasDisc ? ap.OldPrice : ap.Price,
                    EffectivePrice = ap.Price,
                    OffPercent = aOffPct,
                    IsOutOfStock = ap.StockQuantity <= 0
                });
            }
        }

        return Ok(dto);
    }

    [HttpGet("categories")]
    [HttpGet("/api/categories")]
    public async Task<IActionResult> GetCategories([FromQuery] bool topMenuOnly = false, [FromQuery] bool homepageOnly = false)
    {
        var categories = (await _categoryRepository.GetAllAsync(
            q => q.Where(c => c.Published && !c.Deleted).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id),
            includeDeleted: false)).ToList();

        if (topMenuOnly)
            categories = categories.Where(c => c.IncludeInTopMenu).ToList();

        if (homepageOnly)
            categories = categories.Where(c => c.ShowOnHomepage).ToList();

        var publishedProductIds = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).Select(p => p.Id).ToHashSet();

        var productCounts = (await _productCategoryRepository.GetAllAsync(q => q))
            .Where(pc => publishedProductIds.Contains(pc.ProductId))
            .GroupBy(pc => pc.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        var byParent = categories.ToLookup(c => c.ParentCategoryId);

        List<CategoryTreeDto> BuildTree(int parentId)
        {
            return byParent[parentId]
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Id)
                .Select(c => new CategoryTreeDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description ?? string.Empty,
                    Image = ResolveCategoryImage(c),
                    ParentCategoryId = c.ParentCategoryId,
                    IncludeInTopMenu = c.IncludeInTopMenu,
                    ShowOnHomepage = c.ShowOnHomepage,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = productCounts.TryGetValue(c.Id, out var count) ? count : 0,
                    Children = BuildTree(c.Id)
                })
                .ToList();
        }

        var tree = BuildTree(0);

        var categoryIdSet = categories.Select(c => c.Id).ToHashSet();
        var orphans = categories
            .Where(c => c.ParentCategoryId != 0 && !categoryIdSet.Contains(c.ParentCategoryId))
            .Select(c => new CategoryTreeDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description ?? string.Empty,
                Image = ResolveCategoryImage(c),
                ParentCategoryId = c.ParentCategoryId,
                IncludeInTopMenu = c.IncludeInTopMenu,
                ShowOnHomepage = c.ShowOnHomepage,
                DisplayOrder = c.DisplayOrder,
                ProductCount = productCounts.TryGetValue(c.Id, out var count) ? count : 0,
                Children = BuildTree(c.Id)
            });

        tree.AddRange(orphans);
        return Ok(tree);
    }

    private static string ResolveCategoryImage(Category c)
    {
        if (c.PictureId > 0)
            return $"/api/pictures/{c.PictureId}";

        var n = NormalizeSearchText(c.Name);
        if (n.Contains("سالنی")) return "/images/categories/salon_projector.png";
        if (n.Contains("آموزشی")) return "/images/categories/amozeshi_projector.png";
        if (n.Contains("خانگی") || n.Contains("سینمایی")) return "/images/categories/khanegi_projector.png";
        if (n.Contains("اداری")) return "/images/categories/amozeshi_projector.png";
        if (n.Contains("گیمینگ") || n.Contains("جیبی")) return "/images/portable-projector.png";
        if (n.Contains("بورد") || n.Contains("برد")) return "/images/categories/board_hoshmand.png";
        if (n.Contains("پرده")) return "/images/categories/parde_namayesh.png";
        if (n.Contains("لوازم") || n.Contains("جانبی")) return "/images/categories/lavazem_janebi.png";
        return "/images/categories/khanegi_projector.png";
    }

    [HttpGet("offers")]
    [HttpGet("/api/offers")]
    public async Task<IActionResult> GetOffers()
    {
        var now = DateTime.UtcNow;

        // 1. Active published Festivals configured in Admin (/Admin/Festival/List)
        var activeFestivals = (await _festivalRepository.GetAllAsync(
            q => q.Where(f => f.Published && !f.Deleted && (f.ShowInHomePage == true || f.ShowInHomePage == null)),
            includeDeleted: false))
            .Where(f => (f.StartDate == default || f.StartDate <= now) && (f.EndDate == default || f.EndDate >= now))
            .OrderBy(f => f.EndDate)
            .ToList();

        var festivalMap = activeFestivals.ToDictionary(f => f.Id);
        var festivalIds = festivalMap.Keys.ToHashSet();

        var festivalItems = festivalIds.Count > 0
            ? (await _festivalItemRepository.GetAllAsync(
                q => q.Where(fi => festivalIds.Contains(fi.FestivalId)))).ToList()
            : new List<FestivalItem>();

        var allProducts = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).ToList();
        var productById = allProducts.ToDictionary(p => p.Id);

        var categories = (await _categoryRepository.GetAllAsync(
            q => q.Where(c => c.Published && !c.Deleted),
            includeDeleted: false)).ToDictionary(c => c.Id, c => c.Name);
        var brands = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false))
            .ToDictionary(m => m.Id, m => m.Name);

        var prodCats = (await _productCategoryRepository.GetAllAsync(q => q))
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .Distinct()
                      .ToList());

        var prodBrands = (await _productManufacturerRepository.GetAllAsync(q => q))
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        var prodPictures = (await _productPictureRepository.GetAllAsync(q => q))
            .GroupBy(pp => pp.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

        // Collect offer entries: FestivalItems first, then direct discounted products (OldPrice > Price)
        var offerEntries = new List<(Product Product, decimal OfferPrice, decimal OriginalPrice, string FestivalName, DateTime? EndDateUtc)>();
        var includedProductIds = new HashSet<int>();

        foreach (var fi in festivalItems)
        {
            if (!productById.TryGetValue(fi.ItemId, out var p)) continue;
            if (!includedProductIds.Add(p.Id)) continue;

            festivalMap.TryGetValue(fi.FestivalId, out var fest);
            var offerPrice = fi.Price > 0 ? fi.Price : p.Price;
            var origPrice = p.OldPrice > offerPrice ? p.OldPrice : (p.Price > offerPrice ? p.Price : offerPrice);
            DateTime? endUtc = fest != null && fest.EndDate > now ? DateTime.SpecifyKind(fest.EndDate, DateTimeKind.Utc) : null;

            offerEntries.Add((p, offerPrice, origPrice, fest?.Name ?? "تخفیف ویژه", endUtc));
        }

        foreach (var p in allProducts.Where(p => p.OldPrice > p.Price && p.Price > 0).OrderByDescending(p => (p.OldPrice - p.Price) / p.OldPrice))
        {
            if (!includedProductIds.Add(p.Id)) continue;
            var fallbackEndUtc = now.Date.AddDays(2);
            offerEntries.Add((p, p.Price, p.OldPrice, "تخفیف شگفت‌انگیز", fallbackEndUtc));
        }

        // Load Specification Attributes for all offer products in one batch
        var offerProdIds = offerEntries.Select(e => e.Product.Id).ToHashSet();
        var specsRaw = offerProdIds.Count > 0
            ? (await _productSpecRepository.GetAllAsync(
                q => q.Where(s => offerProdIds.Contains(s.ProductId) && s.ShowOnProductPage).OrderBy(s => s.DisplayOrder))).ToList()
            : new List<ProductSpecificationAttribute>();

        var optIds = specsRaw.Select(s => s.SpecificationAttributeOptionId).Distinct().ToList();
        var optsMap = optIds.Count > 0
            ? (await _specOptionRepository.GetAllAsync(q => q.Where(o => optIds.Contains(o.Id)))).ToDictionary(o => o.Id)
            : new Dictionary<int, SpecificationAttributeOption>();

        var saIds = optsMap.Values.Select(o => o.SpecificationAttributeId).Distinct().ToList();
        var saMap = saIds.Count > 0
            ? (await _specAttributeRepository.GetAllAsync(q => q.Where(a => saIds.Contains(a.Id)))).ToDictionary(a => a.Id)
            : new Dictionary<int, SpecificationAttribute>();

        var specsByProd = specsRaw.GroupBy(s => s.ProductId).ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<object>();
        foreach (var entry in offerEntries)
        {
            var p = entry.Product;
            var offPercent = entry.OriginalPrice > entry.OfferPrice && entry.OriginalPrice > 0
                ? (int)Math.Round((double)((entry.OriginalPrice - entry.OfferPrice) / entry.OriginalPrice * 100m))
                : 0;

            var fallbackImg = !string.IsNullOrWhiteSpace(p.AdminComment) && p.AdminComment.StartsWith("/")
                ? p.AdminComment
                : "/images/blog1.png";
            var image = prodPictures.TryGetValue(p.Id, out var pics) && pics.Count > 0 ? pics[0] : fallbackImg;

            var catNames = prodCats.TryGetValue(p.Id, out var cList) && cList.Count > 0
                ? cList.Take(2).ToList()
                : new List<string> { "پروژکتور" };
            var brandName = prodBrands.TryGetValue(p.Id, out var bList) && bList.Count > 0 ? bList[0] : "دای‌تک";

            var specs = new List<object>();
            if (specsByProd.TryGetValue(p.Id, out var pSpecs))
            {
                foreach (var s in pSpecs.OrderByDescending(x => x.Highlight).ThenBy(x => x.DisplayOrder).Take(4))
                {
                    var val = s.CustomValue ?? string.Empty;
                    var name = string.Empty;
                    if (optsMap.TryGetValue(s.SpecificationAttributeOptionId, out var opt))
                    {
                        if (string.IsNullOrWhiteSpace(val)) val = opt.Name;
                        if (saMap.TryGetValue(opt.SpecificationAttributeId, out var sa)) name = sa.Name;
                    }
                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(val))
                        specs.Add(new { name, value = val });
                }
            }

            // Pad to 4 clean spec items if product has fewer than 4 specification attributes
            var defaults = new[]
            {
                new { name = "برند", value = brandName },
                new { name = "دسته‌بندی", value = catNames[0] },
                new { name = "گارانتی", value = p.GuarantyId.HasValue && p.GuarantyId.Value > 0 ? "۲۴ ماهه دای‌تک" : "تضمین اصالت" },
                new { name = "وضعیت انبار", value = p.StockQuantity > 0 ? "موجود در انبار" : "ناموجود" }
            };
            foreach (var d in defaults)
            {
                if (specs.Count >= 4) break;
                specs.Add(d);
            }

            result.Add(new
            {
                id = p.Id,
                title = p.Name,
                image,
                price = entry.OfferPrice,
                oldPrice = entry.OriginalPrice,
                offPercent,
                brand = brandName,
                categories = catNames,
                festivalName = entry.FestivalName,
                endDateUtc = entry.EndDateUtc,
                specifications = specs
            });
        }

        return Ok(result);
    }

    [HttpGet("brands")]
    [HttpGet("/api/brands")]
    public async Task<IActionResult> GetBrands()
    {
        var brands = (await _manufacturerRepository.GetAllAsync(
            q => q.Where(m => m.Published && !m.Deleted).OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id),
            includeDeleted: false)).ToList();

        var publishedProductIds = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).Select(p => p.Id).ToHashSet();

        var productCounts = (await _productManufacturerRepository.GetAllAsync(q => q))
            .Where(pm => publishedProductIds.Contains(pm.ProductId))
            .GroupBy(pm => pm.ManufacturerId)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = brands.Select(m => new
        {
            id = m.Id,
            name = m.Name,
            description = m.Description ?? string.Empty,
            image = ResolveBrandImage(m),
            displayOrder = m.DisplayOrder,
            productCount = productCounts.TryGetValue(m.Id, out var count) ? count : 0
        });

        return Ok(result);
    }

    [HttpGet("offers/campaign")]
    [HttpGet("/api/offers/campaign")]
    public async Task<IActionResult> GetOffersCampaign()
    {
        var now = DateTime.UtcNow;

        var activeFestivals = (await _festivalRepository.GetAllAsync(
            q => q.Where(f => f.Published && !f.Deleted),
            includeDeleted: false))
            .Where(f => (f.StartDate == default || f.StartDate <= now) && (f.EndDate == default || f.EndDate > now))
            .OrderBy(f => f.EndDate == default ? DateTime.MaxValue : f.EndDate)
            .ToList();

        var primaryFestival = activeFestivals.FirstOrDefault();
        var adminConfig = await LoadSearchAndOffersConfigAsync();

        var discountedProducts = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted && p.OldPrice > p.Price && p.Price > 0),
            includeDeleted: false)).ToList();

        var maxOffPercent = discountedProducts.Count > 0
            ? discountedProducts.Max(p => (int)Math.Round((double)((p.OldPrice - p.Price) / p.OldPrice * 100m)))
            : 0;

        var expiresAtUtc = adminConfig.OffersBannerEndDateUtc.HasValue && adminConfig.OffersBannerEndDateUtc.Value > now
            ? DateTime.SpecifyKind(adminConfig.OffersBannerEndDateUtc.Value, DateTimeKind.Utc)
            : (primaryFestival != null && primaryFestival.EndDate > now
                ? DateTime.SpecifyKind(primaryFestival.EndDate, DateTimeKind.Utc)
                : now.Date.AddDays(2));

        var resolvedTitle = !string.IsNullOrWhiteSpace(adminConfig.OffersBannerTitle)
            ? adminConfig.OffersBannerTitle
            : (!string.IsNullOrWhiteSpace(primaryFestival?.Name)
                ? primaryFestival.Name.Trim()
                : "تخفیف‌های شگفت‌انگیز");

        return Ok(new
        {
            title = resolvedTitle,
            subtitle = adminConfig.OffersBannerSubtitle,
            activeFestivalName = primaryFestival?.Name ?? string.Empty,
            expiresAtUtc,
            totalProducts = discountedProducts.Count,
            maxOffPercent
        });
    }

    [HttpGet("compare")]
    [HttpGet("/api/compare")]
    public async Task<IActionResult> CompareProducts([FromQuery] string ids = "")
    {
        var requestedIds = ParseCsv(ids)
            .Select(s => int.TryParse(s, out var v) ? v : 0)
            .Where(v => v > 0)
            .Distinct()
            .Take(4)
            .ToList();

        var allPublished = (await _productRepository.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).ToList();
        var productMap = allPublished.ToDictionary(p => p.Id);

        var selectedEntities = requestedIds
            .Where(id => productMap.ContainsKey(id))
            .Select(id => productMap[id])
            .ToList();

        var categories = (await _categoryRepository.GetAllAsync(
            q => q.Where(c => c.Published && !c.Deleted),
            includeDeleted: false)).ToDictionary(c => c.Id, c => c.Name);

        var brandsList = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var brands = brandsList.ToDictionary(m => m.Id, m => m.Name);
        var brandImages = brandsList.ToDictionary(m => m.Id, ResolveBrandImage);

        var allProdCats = (await _productCategoryRepository.GetAllAsync(q => q)).ToList();
        var prodCats = allProdCats
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .Distinct()
                      .ToList());

        var allProdBrands = (await _productManufacturerRepository.GetAllAsync(q => q)).ToList();
        var prodBrands = allProdBrands
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());
        var prodBrandImages = allProdBrands
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brandImages.TryGetValue(x.ManufacturerId, out var img) ? img : string.Empty)
                      .FirstOrDefault(img => !string.IsNullOrEmpty(img)) ?? string.Empty);

        var prodPictures = (await _productPictureRepository.GetAllAsync(q => q))
            .GroupBy(pp => pp.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

        var selectedIdSet = selectedEntities.Select(p => p.Id).ToHashSet();

        // Load full specification attributes for selected products
        var specsRaw = selectedIdSet.Count > 0
            ? (await _productSpecRepository.GetAllAsync(
                q => q.Where(s => selectedIdSet.Contains(s.ProductId)).OrderBy(s => s.DisplayOrder))).ToList()
            : new List<ProductSpecificationAttribute>();

        var optIds = specsRaw.Select(s => s.SpecificationAttributeOptionId).Distinct().ToList();
        var optsMap = optIds.Count > 0
            ? (await _specOptionRepository.GetAllAsync(q => q.Where(o => optIds.Contains(o.Id)))).ToDictionary(o => o.Id)
            : new Dictionary<int, SpecificationAttributeOption>();

        var saIds = optsMap.Values.Select(o => o.SpecificationAttributeId).Distinct().ToList();
        var saMap = saIds.Count > 0
            ? (await _specAttributeRepository.GetAllAsync(q => q.Where(a => saIds.Contains(a.Id)))).ToDictionary(a => a.Id)
            : new Dictionary<int, SpecificationAttribute>();

        var specsByProd = specsRaw.GroupBy(s => s.ProductId).ToDictionary(g => g.Key, g => g.ToList());

        var comparedDtos = new List<ProductDto>();
        var specLookupPerProduct = new List<Dictionary<string, string>>();
        var orderedSpecNames = new List<string>();
        var seenSpecNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var compareGuaranties = await LoadGuarantyLabelMapAsync();
        var compareDiscounts = await LoadActiveProductDiscountMapAsync(allPublished);
        foreach (var p in selectedEntities)
        {
            var dto = MapToDto(p, prodCats, prodBrands, prodPictures, prodBrandImages, compareGuaranties, compareDiscounts);
            var prodSpecMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (specsByProd.TryGetValue(p.Id, out var pSpecs))
            {
                foreach (var s in pSpecs)
                {
                    var val = s.CustomValue ?? string.Empty;
                    var name = string.Empty;
                    if (optsMap.TryGetValue(s.SpecificationAttributeOptionId, out var opt))
                    {
                        if (string.IsNullOrWhiteSpace(val)) val = opt.Name;
                        if (saMap.TryGetValue(opt.SpecificationAttributeId, out var sa)) name = sa.Name;
                    }
                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(val))
                    {
                        dto.Specifications.Add(new ProductSpecDto
                        {
                            Name = name.Trim(),
                            Value = val.Trim(),
                            Highlight = s.Highlight
                        });

                        if (prodSpecMap.TryGetValue(name.Trim(), out var prevVal))
                            prodSpecMap[name.Trim()] = $"{prevVal}، {val.Trim()}";
                        else
                            prodSpecMap[name.Trim()] = val.Trim();

                        if (seenSpecNames.Add(name.Trim()))
                            orderedSpecNames.Add(name.Trim());
                    }
                }
            }

            comparedDtos.Add(dto);
            specLookupPerProduct.Add(prodSpecMap);
        }

        static bool RowHasDifference(List<string> vals)
        {
            var distinct = vals
                .Select(v => (v ?? string.Empty).Trim())
                .Where(v => v != "—" && v.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
            return distinct > 1;
        }

        // Group 1: مشخصات عمومی (General attributes always aligned across compared products)
        var generalRows = new List<object>();
        if (comparedDtos.Count > 0)
        {
            void AddGeneralRow(string label, Func<ProductDto, string> selector)
            {
                var vals = comparedDtos.Select(d =>
                {
                    var v = selector(d);
                    return string.IsNullOrWhiteSpace(v) ? "—" : v;
                }).ToList();
                generalRows.Add(new { name = label, values = vals, hasDifference = RowHasDifference(vals) });
            }

            AddGeneralRow("برند سازنده", d => d.Brand);
            AddGeneralRow("دسته‌بندی", d => d.Category);
            AddGeneralRow("کد کالا (SKU)", d => d.Sku);
            AddGeneralRow("گارانتی و خدمات", d => d.WarrantyTitle);
            AddGeneralRow("وضعیت موجودی", d => d.AvailabilityLabel);
            AddGeneralRow("نوع محصول", d => d.IsBundle ? "پکیج باندل" : "کالای تکی");
        }

        // Group 2: مشخصات فنی (All technical specification attributes unified across selected products)
        var technicalRows = new List<object>();
        foreach (var specName in orderedSpecNames)
        {
            var vals = specLookupPerProduct
                .Select(map => map.TryGetValue(specName, out var v) && !string.IsNullOrWhiteSpace(v) ? v : "—")
                .ToList();
            technicalRows.Add(new { name = specName, values = vals, hasDifference = RowHasDifference(vals) });
        }

        var specGroups = new List<object>();
        if (generalRows.Count > 0)
            specGroups.Add(new { groupName = "مشخصات عمومی", rows = generalRows });
        if (technicalRows.Count > 0)
            specGroups.Add(new { groupName = "مشخصات فنی", rows = technicalRows });

        // Related products from same categories (excluding already-compared products)
        var targetCategories = comparedDtos
            .SelectMany(d => d.Categories)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var relatedEntities = allPublished
            .Where(p => !selectedIdSet.Contains(p.Id))
            .OrderByDescending(p =>
                prodCats.TryGetValue(p.Id, out var c) && c.Any(cn => targetCategories.Contains(cn)) ? 1 : 0)
            .ThenByDescending(p => p.StockQuantity > 0 ? 1 : 0)
            .ThenByDescending(p => p.Id)
            .Take(8)
            .Select(p => MapToDto(p, prodCats, prodBrands, prodPictures, prodBrandImages, compareGuaranties, compareDiscounts))
            .ToList();

        return Ok(new
        {
            maxSlots = 4,
            products = comparedDtos,
            specGroups,
            relatedProducts = relatedEntities
        });
    }

    [HttpGet("search/suggestions")]
    [HttpGet("/api/search/suggestions")]
    public async Task<IActionResult> GetSearchSuggestions([FromQuery] string q = "", [FromQuery] int limit = 6)
    {
        limit = Math.Clamp(limit, 1, 12);
        var trimmedQuery = (q ?? string.Empty).Trim();
        var normQuery = NormalizeSearchText(trimmedQuery);

        var allProducts = (await _productRepository.GetAllAsync(
            query => query.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).ToList();

        var allCategories = (await _categoryRepository.GetAllAsync(
            query => query.Where(c => c.Published && !c.Deleted).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id),
            includeDeleted: false)).ToList();
        var catNameMap = allCategories.ToDictionary(c => c.Id, c => c.Name);

        var allBrands = (await _manufacturerRepository.GetAllAsync(
            query => query.Where(m => m.Published && !m.Deleted).OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id),
            includeDeleted: false)).ToList();
        var brandNameMap = allBrands.ToDictionary(m => m.Id, m => m.Name);
        var brandImgMap = allBrands.ToDictionary(m => m.Id, ResolveBrandImage);

        var prodCatsRaw = (await _productCategoryRepository.GetAllAsync(query => query)).ToList();
        var prodCats = prodCatsRaw
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => catNameMap.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .Distinct()
                      .ToList());

        var prodBrandsRaw = (await _productManufacturerRepository.GetAllAsync(query => query)).ToList();
        var prodBrands = prodBrandsRaw
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brandNameMap.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());
        var prodBrandImages = prodBrandsRaw
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brandImgMap.TryGetValue(x.ManufacturerId, out var img) ? img : string.Empty)
                      .FirstOrDefault(img => !string.IsNullOrEmpty(img)) ?? string.Empty);

        var prodPictures = (await _productPictureRepository.GetAllAsync(query => query))
            .GroupBy(pp => pp.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(pp => pp.DisplayOrder).Select(pp => $"/api/pictures/{pp.PictureId}").ToList());

        var publishedIds = allProducts.Select(p => p.Id).ToHashSet();
        var catCounts = prodCatsRaw
            .Where(pc => publishedIds.Contains(pc.ProductId))
            .GroupBy(pc => pc.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());
        var brandCounts = prodBrandsRaw
            .Where(pm => publishedIds.Contains(pm.ProductId))
            .GroupBy(pm => pm.ManufacturerId)
            .ToDictionary(g => g.Key, g => g.Count());

        var searchConfig = await LoadSearchAndOffersConfigAsync();
        var popularSearches = searchConfig.PopularSearches;

        var matchedCategories = allCategories
            .Where(c => string.IsNullOrEmpty(normQuery) || NormalizeSearchText(c.Name).Contains(normQuery))
            .OrderByDescending(c => catCounts.TryGetValue(c.Id, out var cnt) ? cnt : 0)
            .Take(6)
            .Select(c => new
            {
                id = c.Id,
                name = c.Name,
                count = catCounts.TryGetValue(c.Id, out var cnt) ? cnt : 0
            })
            .ToList();

        var matchedBrands = allBrands
            .Where(b => string.IsNullOrEmpty(normQuery) || NormalizeSearchText(b.Name).Contains(normQuery))
            .OrderByDescending(b => brandCounts.TryGetValue(b.Id, out var cnt) ? cnt : 0)
            .Take(4)
            .Select(b => new
            {
                id = b.Id,
                name = b.Name,
                image = ResolveBrandImage(b),
                count = brandCounts.TryGetValue(b.Id, out var cnt) ? cnt : 0
            })
            .ToList();

        var queryTokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var matchedProductsAll = string.IsNullOrEmpty(normQuery)
            ? allProducts.OrderByDescending(p => p.StockQuantity > 0 ? 1 : 0).ThenByDescending(p => p.Id).ToList()
            : allProducts.Where(p =>
            {
                var catsStr = prodCats.TryGetValue(p.Id, out var cl) ? string.Join(" ", cl) : string.Empty;
                var brandsStr = prodBrands.TryGetValue(p.Id, out var bl) ? string.Join(" ", bl) : string.Empty;
                var haystack = NormalizeSearchText($"{p.Name} {p.Sku} {p.ShortDescription} {catsStr} {brandsStr}");
                return queryTokens.All(tok => haystack.Contains(tok));
            })
            .OrderByDescending(p => NormalizeSearchText(p.Name).Contains(normQuery) ? 1 : 0)
            .ThenByDescending(p => p.StockQuantity > 0 ? 1 : 0)
            .ThenByDescending(p => p.Id)
            .ToList();

        // Also enrich matchedCategories from the categories of matched products when query matched a product/brand
        if (!string.IsNullOrEmpty(normQuery) && matchedCategories.Count < 4 && matchedProductsAll.Count > 0)
        {
            var existingCatNames = matchedCategories.Select(c => c.name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var derivedCats = matchedProductsAll
                .SelectMany(p => prodCats.TryGetValue(p.Id, out var cl) ? cl : Enumerable.Empty<string>())
                .Where(cn => !existingCatNames.Contains(cn))
                .GroupBy(cn => cn)
                .OrderByDescending(g => g.Count())
                .Take(4 - matchedCategories.Count)
                .Select(g =>
                {
                    var catEntity = allCategories.FirstOrDefault(c => string.Equals(c.Name, g.Key, StringComparison.OrdinalIgnoreCase));
                    return new
                    {
                        id = catEntity?.Id ?? 0,
                        name = g.Key,
                        count = g.Count()
                    };
                });
            matchedCategories.AddRange(derivedCats);
        }

        var searchGuaranties = await LoadGuarantyLabelMapAsync();
        var searchDiscounts = await LoadActiveProductDiscountMapAsync(matchedProductsAll.Take(limit));
        var topProducts = matchedProductsAll
            .Take(limit)
            .Select(p => MapToDto(p, prodCats, prodBrands, prodPictures, prodBrandImages, searchGuaranties, searchDiscounts))
            .ToList();

        return Ok(new
        {
            query = trimmedQuery,
            popularSearches,
            categories = matchedCategories,
            brands = matchedBrands,
            products = topProducts,
            totalProducts = matchedProductsAll.Count
        });
    }

    private static string ResolveBrandImage(Manufacturer m)
    {
        if (m.PictureId > 0)
            return $"/api/pictures/{m.PictureId}";

        var n = NormalizeSearchText(m.Name);
        if (n.Contains("پاناسونیک") || n.Contains("panasonic")) return "/images/panasonic.png";
        if (n.Contains("اپسون") || n.Contains("epson")) return "/images/epson.png";
        if (n.Contains("سونی") || n.Contains("sony")) return "/images/sony.png";
        if (n.Contains("شیائومی") || n.Contains("xiaomi")) return "/images/xiaomi.png";
        if (n.Contains("ایسر") || n.Contains("acer")) return "/images/acer.png";
        return string.Empty;
    }

    private static List<string> ParseCsv(string raw) =>
        string.IsNullOrWhiteSpace(raw)
            ? new List<string>()
            : raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static List<string> BuildDefaultHighlights(ProductDto dto)
    {
        var items = new List<string>();
        foreach (var s in dto.Specifications.Where(x => x.Highlight).Take(3))
        {
            items.Add($"{s.Name}: {s.Value}");
        }
        if (items.Count < 4)
        {
            var defaults = new[]
            {
                dto.IsBundle ? "مجموعه کامل و هماهنگ آماده راه‌اندازی" : $"ارائه‌شده از برند معتبر {dto.Brand}",
                dto.HasWarranty ? dto.WarrantyTitle : "تضمین اصالت و سلامت فیزیکی کالا",
                "مشاوره تخصصی رایگان پیش از خرید",
                "ارسال سریع و ایمن به سراسر کشور"
            };
            foreach (var d in defaults)
            {
                if (items.Count >= 4) break;
                if (!items.Contains(d)) items.Add(d);
            }
        }
        return items;
    }

    private static ProductDto MapToDto(
        Product p,
        Dictionary<int, List<string>> prodCats,
        Dictionary<int, List<string>> prodBrands,
        Dictionary<int, List<string>> prodPictures,
        Dictionary<int, string>? prodBrandImages = null,
        Dictionary<int, string>? guarantyLabels = null,
        Dictionary<int, decimal>? activeProductDiscounts = null)
    {
        var mappedDisc = activeProductDiscounts != null && activeProductDiscounts.TryGetValue(p.Id, out var md) ? md : 0m;
        decimal effectivePrice;
        decimal originalPrice;
        if (mappedDisc > 0m && p.Price > 0m)
        {
            effectivePrice = Math.Max(0m, p.Price - mappedDisc);
            originalPrice = p.OldPrice > p.Price ? p.OldPrice : p.Price;
        }
        else if (p.OldPrice > p.Price && p.Price > 0m)
        {
            effectivePrice = p.Price;
            originalPrice = p.OldPrice;
        }
        else
        {
            effectivePrice = p.Price;
            originalPrice = p.Price;
        }

        var hasDiscount = originalPrice > effectivePrice && effectivePrice > 0m;
        var offPercent = hasDiscount
            ? (int?)Math.Round((double)((originalPrice - effectivePrice) / originalPrice * 100m))
            : null;

        var rating = p.ApprovedTotalReviews > 0
            ? Math.Round((double)p.ApprovedRatingSum / p.ApprovedTotalReviews, 1)
            : 4.5;

        var fallbackImage = !string.IsNullOrWhiteSpace(p.AdminComment) && p.AdminComment.StartsWith("/")
            ? p.AdminComment
            : "/images/blog1.png";

        var images = prodPictures.TryGetValue(p.Id, out var picList) && picList.Count > 0
            ? picList
            : new List<string> { fallbackImage };

        var computedClubPoints = p.CustomerClubPoint > 0
            ? p.CustomerClubPoint
            : (effectivePrice > 0 ? Math.Max(5, (int)(effectivePrice / 1_000_000m)) : 0);

        var (availabilityStatus, availabilityLabel) = ResolveAvailability(p);
        var resolvedWarranty = p.GuarantyId.HasValue && p.GuarantyId.Value > 0
            ? (guarantyLabels != null && guarantyLabels.TryGetValue(p.GuarantyId.Value, out var gLabel) && !string.IsNullOrWhiteSpace(gLabel)
                ? gLabel
                : "گارانتی خدمات ۲۴ ماهه دای‌تک")
            : "تضمین سلامت فیزیکی کالا";

        return new ProductDto
        {
            Id = p.Id,
            Sku = p.Sku,
            Title = p.Name,
            ShortDescription = p.ShortDescription ?? string.Empty,
            Description = p.FullDescription ?? string.Empty,
            Image = images[0],
            Images = images,
            Price = originalPrice,
            Off = hasDiscount ? effectivePrice : null,
            OffPercent = offPercent,
            EffectivePrice = effectivePrice,
            Badge = p.ShortDescription ?? string.Empty,
            IsOutOfStock = p.StockQuantity <= 0,
            AvailabilityStatus = availabilityStatus,
            AvailabilityLabel = availabilityLabel,
            StockQuantity = p.StockQuantity,
            ManageInventoryMethodId = p.ManageInventoryMethodId,
            HasWarranty = p.GuarantyId.HasValue && p.GuarantyId.Value > 0,
            WarrantyTitle = resolvedWarranty,
            DisableBuyButton = p.DisableBuyButton,
            DisableWishlistButton = p.DisableWishlistButton,
            CallForPrice = p.CallForPrice,
            AvailableForPreOrder = p.AvailableForPreOrder,
            AllowCustomerReviews = p.AllowCustomerReviews,
            Category = prodCats.TryGetValue(p.Id, out var cList) && cList.Count > 0 ? cList[0] : "پروژکتور",
            Categories = prodCats.TryGetValue(p.Id, out var allCats) && allCats.Count > 0 ? allCats : new List<string> { "پروژکتور" },
            Brand = prodBrands.TryGetValue(p.Id, out var bList) && bList.Count > 0 ? bList[0] : "دای‌تک",
            BrandImage = prodBrandImages != null && prodBrandImages.TryGetValue(p.Id, out var bImg) ? bImg : string.Empty,
            Point = rating,
            ReviewsCount = p.ApprovedTotalReviews,
            IsBundle = p.ProductTypeId == (int)ProductType.GroupedProduct,
            CustomerClubPoint = computedClubPoints,
            CreatedOnUtc = p.CreatedOnUtc
        };
    }

    private static string NormalizeSearchText(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Strip HTML tags
        var text = Regex.Replace(input, "<.*?>", " ");

        var sb = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            switch (ch)
            {
                case '\u064A': // Arabic Yeh ي
                case '\u0649': // Alef Maksura ى
                    sb.Append('\u06CC'); // Persian Yeh ی
                    break;
                case '\u0643': // Arabic Kaf ك
                    sb.Append('\u06A9'); // Persian Kaf ک
                    break;
                case '\u200C': // ZWNJ
                case '\u200D':
                    sb.Append(' ');
                    break;
                default:
                    if (ch >= '\u06F0' && ch <= '\u06F9') // Persian digits ۰-۹
                        sb.Append((char)('0' + (ch - '\u06F0')));
                    else if (ch >= '\u0660' && ch <= '\u0669') // Arabic-Indic digits ٠-٩
                        sb.Append((char)('0' + (ch - '\u0660')));
                    else
                        sb.Append(char.ToLowerInvariant(ch));
                    break;
            }
        }

        return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
    }

    private static List<int> ParseCombinationValueIds(string attributesXml)
    {
        var ids = new List<int>();
        if (string.IsNullOrWhiteSpace(attributesXml))
            return ids;

        try
        {
            var doc = XDocument.Parse(attributesXml);
            foreach (var valEl in doc.Descendants("Value"))
            {
                if (int.TryParse(valEl.Value?.Trim(), out var id))
                    ids.Add(id);
            }
        }
        catch
        {
            // ignore malformed xml
        }

        return ids;
    }

    private static (string Status, string Label) ResolveAvailability(Product p)
    {
        if (p.AvailableForPreOrder)
            return ("coming_soon", "به‌زودی");
        if (p.StockQuantity <= 0 && (p.CallForPrice || p.BackorderModeId > 0))
            return ("sourcing", "درحال تامین");
        if (p.StockQuantity <= 0)
            return ("out_of_stock", "ناموجود");
        return ("in_stock", "موجود");
    }

    public sealed class ProductSpecDto
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("value")]
        public string Value { get; set; } = string.Empty;
        [JsonProperty("highlight")]
        public bool Highlight { get; set; }
    }

    public sealed class ProductDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("sku")]
        public string Sku { get; set; } = string.Empty;
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("shortDescription")]
        public string ShortDescription { get; set; } = string.Empty;
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [JsonProperty("images")]
        public List<string> Images { get; set; } = new();
        [JsonProperty("price")]
        public decimal Price { get; set; }
        [JsonProperty("off")]
        public decimal? Off { get; set; }
        [JsonProperty("offPercent")]
        public int? OffPercent { get; set; }
        [JsonProperty("effectivePrice")]
        public decimal EffectivePrice { get; set; }
        [JsonProperty("badge")]
        public string Badge { get; set; } = string.Empty;
        [JsonProperty("isOutOfStock")]
        public bool IsOutOfStock { get; set; }
        [JsonProperty("availabilityStatus")]
        public string AvailabilityStatus { get; set; } = "in_stock";
        [JsonProperty("availabilityLabel")]
        public string AvailabilityLabel { get; set; } = "موجود";
        [JsonProperty("stockQuantity")]
        public int StockQuantity { get; set; }
        [JsonProperty("manageInventoryMethodId")]
        public int ManageInventoryMethodId { get; set; }
        [JsonProperty("hasWarranty")]
        public bool HasWarranty { get; set; }
        [JsonProperty("warrantyTitle")]
        public string WarrantyTitle { get; set; } = string.Empty;
        [JsonProperty("disableBuyButton")]
        public bool DisableBuyButton { get; set; }
        [JsonProperty("disableWishlistButton")]
        public bool DisableWishlistButton { get; set; }
        [JsonProperty("callForPrice")]
        public bool CallForPrice { get; set; }
        [JsonProperty("availableForPreOrder")]
        public bool AvailableForPreOrder { get; set; }
        [JsonProperty("allowCustomerReviews")]
        public bool AllowCustomerReviews { get; set; }
        [JsonProperty("category")]
        public string Category { get; set; } = string.Empty;
        [JsonProperty("categories")]
        public List<string> Categories { get; set; } = new();
        [JsonProperty("brand")]
        public string Brand { get; set; } = string.Empty;
        [JsonProperty("brandImage")]
        public string BrandImage { get; set; } = string.Empty;
        [JsonProperty("point")]
        public double Point { get; set; }
        [JsonProperty("reviewsCount")]
        public int ReviewsCount { get; set; }
        [JsonProperty("satisfiedCount")]
        public int SatisfiedCount { get; set; }
        [JsonProperty("dissatisfiedCount")]
        public int DissatisfiedCount { get; set; }
        [JsonProperty("festivalName")]
        public string FestivalName { get; set; } = string.Empty;
        [JsonProperty("specialPriceEndDateUtc")]
        public DateTime? SpecialPriceEndDateUtc { get; set; }
        [JsonProperty("discountEndDateUtc")]
        public DateTime? DiscountEndDateUtc { get; set; }
        [JsonProperty("weight")]
        public decimal Weight { get; set; }
        [JsonProperty("length")]
        public decimal Length { get; set; }
        [JsonProperty("width")]
        public decimal Width { get; set; }
        [JsonProperty("height")]
        public decimal Height { get; set; }
        [JsonProperty("weightUnit")]
        public string WeightUnit { get; set; } = "کیلوگرم";
        [JsonProperty("dimensionUnit")]
        public string DimensionUnit { get; set; } = "سانتی‌متر";
        [JsonProperty("hasGift")]
        public bool HasGift { get; set; }
        [JsonProperty("giftProductId")]
        public int? GiftProductId { get; set; }
        [JsonProperty("giftTitle")]
        public string GiftTitle { get; set; } = string.Empty;
        [JsonProperty("giftImage")]
        public string GiftImage { get; set; } = string.Empty;
        [JsonProperty("giftProducts")]
        public List<ProductGiftItemDto> GiftProducts { get; set; } = new();
        [JsonProperty("highlights")]
        public List<string> Highlights { get; set; } = new();
        [JsonProperty("quickAccessories")]
        public List<QuickAccessoryDto> QuickAccessories { get; set; } = new();
        [JsonProperty("isBundle")]
        public bool IsBundle { get; set; }
        [JsonProperty("customerClubPoint")]
        public int CustomerClubPoint { get; set; }
        [JsonProperty("bundleSavings")]
        public decimal BundleSavings { get; set; }
        [JsonProperty("bundleItems")]
        public List<BundleItemDto> BundleItems { get; set; } = new();
        [JsonProperty("specifications")]
        public List<ProductSpecDto> Specifications { get; set; } = new();
        [JsonProperty("relatedProductIds")]
        public List<int> RelatedProductIds { get; set; } = new();
        [JsonProperty("attributes")]
        public List<ProductAttributeDto> Attributes { get; set; } = new();
        [JsonProperty("combinations")]
        public List<ProductAttributeCombinationDto> Combinations { get; set; } = new();
        [JsonProperty("createdOnUtc")]
        public DateTime CreatedOnUtc { get; set; }
    }

    public sealed class BundleItemDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("sku")]
        public string Sku { get; set; } = string.Empty;
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [JsonProperty("price")]
        public decimal Price { get; set; }
        [JsonProperty("effectivePrice")]
        public decimal EffectivePrice { get; set; }
        [JsonProperty("brand")]
        public string Brand { get; set; } = string.Empty;
        [JsonProperty("category")]
        public string Category { get; set; } = string.Empty;
        [JsonProperty("warrantyTitle")]
        public string WarrantyTitle { get; set; } = string.Empty;
        [JsonProperty("isOutOfStock")]
        public bool IsOutOfStock { get; set; }
        [JsonProperty("specifications")]
        public List<ProductSpecDto> Specifications { get; set; } = new();
    }

    public sealed class QuickAccessoryDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [JsonProperty("price")]
        public decimal Price { get; set; }
        [JsonProperty("effectivePrice")]
        public decimal EffectivePrice { get; set; }
        [JsonProperty("offPercent")]
        public int? OffPercent { get; set; }
        [JsonProperty("isOutOfStock")]
        public bool IsOutOfStock { get; set; }
    }

    public sealed class ProductGiftItemDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
    }

    private sealed class ProductGiftInfo
    {
        [JsonProperty("hasGift")]
        public bool HasGift { get; set; }
        [JsonProperty("title")]
        public string? Title { get; set; }
        [JsonProperty("image")]
        public string? Image { get; set; }
    }

    public sealed class ProductAttributeDto
    {
        [JsonProperty("mappingId")]
        public int MappingId { get; set; }
        [JsonProperty("attributeId")]
        public int AttributeId { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("controlTypeId")]
        public int ControlTypeId { get; set; }
        [JsonProperty("isRequired")]
        public bool IsRequired { get; set; }
        [JsonProperty("values")]
        public List<ProductAttributeValueDto> Values { get; set; } = new();
    }

    public sealed class ProductAttributeValueDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("colorRgb")]
        public string ColorRgb { get; set; } = string.Empty;
        [JsonProperty("priceAdjustment")]
        public decimal PriceAdjustment { get; set; }
        [JsonProperty("priceAdjustmentUsePercentage")]
        public bool PriceAdjustmentUsePercentage { get; set; }
        [JsonProperty("isPreSelected")]
        public bool IsPreSelected { get; set; }
        [JsonProperty("pictureUrl")]
        public string PictureUrl { get; set; } = string.Empty;
    }

    public sealed class ProductAttributeCombinationDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("valueIds")]
        public List<int> ValueIds { get; set; } = new();
        [JsonProperty("sku")]
        public string Sku { get; set; } = string.Empty;
        [JsonProperty("stockQuantity")]
        public int StockQuantity { get; set; }
        [JsonProperty("allowOutOfStockOrders")]
        public bool AllowOutOfStockOrders { get; set; }
        [JsonProperty("overriddenPrice")]
        public decimal? OverriddenPrice { get; set; }
        [JsonProperty("oldPrice")]
        public decimal? OldPrice { get; set; }
        [JsonProperty("pictureUrl")]
        public string PictureUrl { get; set; } = string.Empty;
    }

    public sealed class CategoryTreeDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [JsonProperty("parentCategoryId")]
        public int ParentCategoryId { get; set; }
        [JsonProperty("includeInTopMenu")]
        public bool IncludeInTopMenu { get; set; }
        [JsonProperty("showOnHomepage")]
        public bool ShowOnHomepage { get; set; }
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        [JsonProperty("productCount")]
        public int ProductCount { get; set; }
        [JsonProperty("children")]
        public List<CategoryTreeDto> Children { get; set; } = new();
    }
}
