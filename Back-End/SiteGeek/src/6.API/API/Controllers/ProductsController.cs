using API.Data;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;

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

    public ProductsController(
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IRepository<Manufacturer> manufacturerRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<ProductManufacturer> productManufacturerRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _manufacturerRepository = manufacturerRepository;
        _productCategoryRepository = productCategoryRepository;
        _productManufacturerRepository = productManufacturerRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] string sort = "latest",
        [FromQuery] string q = null,
        [FromQuery] string category = null,
        [FromQuery] string brand = null,
        [FromQuery(Name = "min_price")] decimal? minPrice = null,
        [FromQuery(Name = "max_price")] decimal? maxPrice = null,
        [FromQuery] bool? inStock = null,
        [FromQuery] bool? hasWarranty = null)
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
        var brands = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false))
            .ToDictionary(m => m.Id, m => m.Name);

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

        var prodBrands = (await _productManufacturerRepository.GetAllAsync(q => q))
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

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

        IEnumerable<ProductDto> filtered = workingProducts.Select(p => MapToDto(p, prodCats, prodBrands));

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            filtered = filtered.Where(p =>
                p.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Brand.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (expandedCategoryIds != null)
        {
            filtered = filtered.Where(p =>
                prodCatIds.TryGetValue(p.Id, out var cIds) && cIds.Overlaps(expandedCategoryIds));
        }

        if (brandFilter.Count > 0)
            filtered = filtered.Where(p => brandFilter.Contains(p.Brand, StringComparer.OrdinalIgnoreCase));

        if (minPrice.HasValue && minPrice.Value > 0)
            filtered = filtered.Where(p => p.EffectivePrice >= minPrice.Value);

        if (maxPrice.HasValue && maxPrice.Value > 0)
            filtered = filtered.Where(p => p.EffectivePrice <= maxPrice.Value);

        if (inStock == true)
            filtered = filtered.Where(p => !p.IsOutOfStock);

        if (hasWarranty == true)
            filtered = filtered.Where(p => p.HasWarranty);

        filtered = sort?.ToLowerInvariant() switch
        {
            "cheap" => filtered.OrderBy(p => p.EffectivePrice),
            "expensive" => filtered.OrderByDescending(p => p.EffectivePrice),
            "bestseller" => filtered.OrderByDescending(p => p.Badge == "پرفروش").ThenByDescending(p => p.Point),
            "recommended" => filtered.OrderByDescending(p => p.Badge == "پیشنهاد دایتک").ThenByDescending(p => p.Point),
            _ => filtered.OrderByDescending(p => p.CreatedOnUtc)
        };

        var list = filtered.ToList();
        var totalItems = list.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new
        {
            products = paged,
            pagination = new
            {
                page,
                pageSize,
                totalItems,
                totalPages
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
        var brands = (await _manufacturerRepository.GetAllAsync(q => q, includeDeleted: false))
            .ToDictionary(m => m.Id, m => m.Name);

        var prodCats = (await _productCategoryRepository.GetAllAsync(q => q.Where(x => x.ProductId == id)))
            .GroupBy(pc => pc.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => categories.TryGetValue(x.CategoryId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        var prodBrands = (await _productManufacturerRepository.GetAllAsync(q => q.Where(x => x.ProductId == id)))
            .GroupBy(pm => pm.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => brands.TryGetValue(x.ManufacturerId, out var n) ? n : null)
                      .Where(n => !string.IsNullOrEmpty(n))
                      .ToList());

        return Ok(MapToDto(product, prodCats, prodBrands));
    }

    [HttpGet("categories")]
    [HttpGet("/api/categories")]
    public async Task<IActionResult> GetCategories([FromQuery] bool topMenuOnly = false)
    {
        var categories = (await _categoryRepository.GetAllAsync(
            q => q.Where(c => c.Published && !c.Deleted).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id),
            includeDeleted: false)).ToList();

        if (topMenuOnly)
            categories = categories.Where(c => c.IncludeInTopMenu).ToList();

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

        // Include any orphan categories whose parent is unpublished/missing as top-level
        var categoryIdSet = categories.Select(c => c.Id).ToHashSet();
        var orphans = categories
            .Where(c => c.ParentCategoryId != 0 && !categoryIdSet.Contains(c.ParentCategoryId))
            .Select(c => new CategoryTreeDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description ?? string.Empty,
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

    [HttpGet("brands")]
    public async Task<IActionResult> GetBrands()
    {
        var brands = await _manufacturerRepository.GetAllAsync(
            q => q.Where(m => m.Published && !m.Deleted).OrderBy(m => m.DisplayOrder),
            includeDeleted: false);

        return Ok(brands.Select(m => new { id = m.Id, name = m.Name }));
    }

    private static List<string> ParseCsv(string raw) =>
        string.IsNullOrWhiteSpace(raw)
            ? new List<string>()
            : raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static ProductDto MapToDto(
        Product p,
        Dictionary<int, List<string>> prodCats,
        Dictionary<int, List<string>> prodBrands)
    {
        var hasDiscount = p.OldPrice > p.Price && p.Price > 0;
        var offPercent = hasDiscount
            ? (int?)Math.Round((double)((p.OldPrice - p.Price) / p.OldPrice * 100m))
            : null;

        var rating = p.ApprovedTotalReviews > 0
            ? Math.Round((double)p.ApprovedRatingSum / p.ApprovedTotalReviews, 1)
            : 4.5;

        var image = !string.IsNullOrWhiteSpace(p.AdminComment) && p.AdminComment.StartsWith("/")
            ? p.AdminComment
            : "/images/blog1.png";

        return new ProductDto
        {
            Id = p.Id,
            Sku = p.Sku,
            Title = p.Name,
            Description = p.FullDescription,
            Image = image,
            Price = hasDiscount ? p.OldPrice : p.Price,
            Off = hasDiscount ? p.Price : null,
            OffPercent = offPercent,
            EffectivePrice = p.Price,
            Badge = p.ShortDescription ?? string.Empty,
            IsOutOfStock = p.StockQuantity <= 0,
            StockQuantity = p.StockQuantity,
            HasWarranty = p.GuarantyId.HasValue && p.GuarantyId.Value > 0,
            Category = prodCats.TryGetValue(p.Id, out var cList) && cList.Count > 0 ? cList[0] : "پروژکتور",
            Brand = prodBrands.TryGetValue(p.Id, out var bList) && bList.Count > 0 ? bList[0] : "دای‌تک",
            Point = rating,
            CreatedOnUtc = p.CreatedOnUtc
        };
    }

    public sealed class ProductDto
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int Id { get; set; }
        [Newtonsoft.Json.JsonProperty("sku")]
        public string Sku { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("price")]
        public decimal Price { get; set; }
        [Newtonsoft.Json.JsonProperty("off")]
        public decimal? Off { get; set; }
        [Newtonsoft.Json.JsonProperty("offPercent")]
        public int? OffPercent { get; set; }
        [Newtonsoft.Json.JsonProperty("effectivePrice")]
        public decimal EffectivePrice { get; set; }
        [Newtonsoft.Json.JsonProperty("badge")]
        public string Badge { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("isOutOfStock")]
        public bool IsOutOfStock { get; set; }
        [Newtonsoft.Json.JsonProperty("stockQuantity")]
        public int StockQuantity { get; set; }
        [Newtonsoft.Json.JsonProperty("hasWarranty")]
        public bool HasWarranty { get; set; }
        [Newtonsoft.Json.JsonProperty("category")]
        public string Category { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("brand")]
        public string Brand { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("point")]
        public double Point { get; set; }
        [Newtonsoft.Json.JsonProperty("createdOnUtc")]
        public DateTime CreatedOnUtc { get; set; }
    }

    public sealed class CategoryTreeDto
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int Id { get; set; }
        [Newtonsoft.Json.JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonProperty("parentCategoryId")]
        public int ParentCategoryId { get; set; }
        [Newtonsoft.Json.JsonProperty("includeInTopMenu")]
        public bool IncludeInTopMenu { get; set; }
        [Newtonsoft.Json.JsonProperty("showOnHomepage")]
        public bool ShowOnHomepage { get; set; }
        [Newtonsoft.Json.JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        [Newtonsoft.Json.JsonProperty("productCount")]
        public int ProductCount { get; set; }
        [Newtonsoft.Json.JsonProperty("children")]
        public List<CategoryTreeDto> Children { get; set; } = new();
    }
}
