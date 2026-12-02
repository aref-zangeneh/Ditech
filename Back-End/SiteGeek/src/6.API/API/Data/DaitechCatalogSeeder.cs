using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Persistence;

namespace API.Data;

public static class DaitechCatalogSeeder
{
    public const string SkuPrefix = "DAITECH-";

    public static async Task SeedAsync(IServiceProvider services)
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DaitechCatalogSeeder");

        try
        {
            var productRepo = scope.ServiceProvider.GetRequiredService<IRepository<Product>>();
            var categoryRepo = scope.ServiceProvider.GetRequiredService<IRepository<Category>>();
            var manufacturerRepo = scope.ServiceProvider.GetRequiredService<IRepository<Manufacturer>>();
            var productCategoryRepo = scope.ServiceProvider.GetRequiredService<IRepository<ProductCategory>>();
            var productManufacturerRepo = scope.ServiceProvider.GetRequiredService<IRepository<ProductManufacturer>>();

            var existingProducts = await productRepo.GetAllAsync(
                q => q.Where(p => p.Sku.StartsWith(SkuPrefix)),
                includeDeleted: false);

            if (existingProducts.Count > 0)
            {
                logger.LogInformation("DaiTech catalog already seeded ({Count} products).", existingProducts.Count);
                return;
            }

            var now = DateTime.UtcNow;

            var categoryNames = new[]
            {
                "پروژکتور خانگی",
                "پروژکتور سالنی",
                "پروژکتور اداری",
                "پروژکتور گیمینگ"
            };

            var existingCategories = await categoryRepo.GetAllAsync(q => q, includeDeleted: false);
            var categoryMap = new Dictionary<string, Category>();
            var displayOrder = 1;
            foreach (var name in categoryNames)
            {
                var cat = existingCategories.FirstOrDefault(c => c.Name == name);
                if (cat == null)
                {
                    cat = new Category
                    {
                        Name = name,
                        Description = $"مجموعه کامل {name} با گارانتی دای‌تک",
                        Published = true,
                        ShowOnHomepage = true,
                        IncludeInTopMenu = true,
                        PageSize = 12,
                        DisplayOrder = displayOrder++,
                        CreatedOnUtc = now,
                        UpdatedOnUtc = now
                    };
                    await categoryRepo.InsertAsync(cat, publishEvent: false);
                }
                categoryMap[name] = cat;
            }

            var brandNames = new[] { "اپتما", "شیائومی", "بنکیو", "اپسون", "سونی", "پاناسونیک" };
            var existingBrands = await manufacturerRepo.GetAllAsync(q => q, includeDeleted: false);
            var brandMap = new Dictionary<string, Manufacturer>();
            var brandOrder = 1;
            foreach (var name in brandNames)
            {
                var brand = existingBrands.FirstOrDefault(m => m.Name == name);
                if (brand == null)
                {
                    brand = new Manufacturer
                    {
                        Name = name,
                        Description = $"محصولات اورجینال برند {name}",
                        Published = true,
                        PageSize = 12,
                        DisplayOrder = brandOrder++,
                        CreatedOnUtc = now,
                        UpdatedOnUtc = now
                    };
                    await manufacturerRepo.InsertAsync(brand, publishEvent: false);
                }
                brandMap[name] = brand;
            }

            var seedProducts = new[]
            {
                new SeedProduct(
                    Sku: "DAITECH-OPT-HD28E",
                    Title: "پروژکتور خانگی اپتما HD28E",
                    Category: "پروژکتور خانگی",
                    Brand: "اپتما",
                    Price: 154900000m,
                    OldPrice: 154900000m,
                    DiscountedPrice: 119270000m,
                    Stock: 12,
                    HasWarranty: true,
                    Badge: "پرفروش",
                    Image: "/images/blog1.png",
                    Rating: 48,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-XIA-SMART2",
                    Title: "پروژکتور جیبی شیائومی Mi Smart Projector 2",
                    Category: "پروژکتور خانگی",
                    Brand: "شیائومی",
                    Price: 32900000m,
                    OldPrice: 0m,
                    DiscountedPrice: 0m,
                    Stock: 8,
                    HasWarranty: true,
                    Badge: "پیشنهاد دایتک",
                    Image: "/images/blog4.png",
                    Rating: 45,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-BENQ-TH685",
                    Title: "پروژکتور گیمینگ و سالنی BenQ TH685",
                    Category: "پروژکتور گیمینگ",
                    Brand: "بنکیو",
                    Price: 68500000m,
                    OldPrice: 79000000m,
                    DiscountedPrice: 68500000m,
                    Stock: 0,
                    HasWarranty: false,
                    Badge: "",
                    Image: "/images/blog3.png",
                    Rating: 44,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-OPT-W400LVE",
                    Title: "پروژکتور اداری اپتما W400LVe",
                    Category: "پروژکتور اداری",
                    Brand: "اپتما",
                    Price: 43900000m,
                    OldPrice: 0m,
                    DiscountedPrice: 0m,
                    Stock: 15,
                    HasWarranty: true,
                    Badge: "",
                    Image: "/images/blog2.png",
                    Rating: 42,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-EPS-EBE10",
                    Title: "ویدئو پروژکتور Epson EB-E10",
                    Category: "پروژکتور اداری",
                    Brand: "اپسون",
                    Price: 37800000m,
                    OldPrice: 0m,
                    DiscountedPrice: 0m,
                    Stock: 6,
                    HasWarranty: false,
                    Badge: "پرفروش",
                    Image: "/images/blog1.png",
                    Rating: 46,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-SONY-VPLHW65",
                    Title: "ویدئو پروژکتور سینمایی سونی VPL-HW65ES",
                    Category: "پروژکتور سالنی",
                    Brand: "سونی",
                    Price: 128000000m,
                    OldPrice: 145000000m,
                    DiscountedPrice: 128000000m,
                    Stock: 4,
                    HasWarranty: true,
                    Badge: "پیشنهاد دایتک",
                    Image: "/images/blog3.png",
                    Rating: 49,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-PANA-PTVZ580",
                    Title: "ویدئو پروژکتور سالنی پاناسونیک PT-VZ580",
                    Category: "پروژکتور سالنی",
                    Brand: "پاناسونیک",
                    Price: 92500000m,
                    OldPrice: 0m,
                    DiscountedPrice: 0m,
                    Stock: 5,
                    HasWarranty: true,
                    Badge: "",
                    Image: "/images/blog2.png",
                    Rating: 43,
                    Reviews: 10
                ),
                new SeedProduct(
                    Sku: "DAITECH-EPS-EHTW7100",
                    Title: "ویدئو پروژکتور 4K خانگی اپسون EH-TW7100",
                    Category: "پروژکتور خانگی",
                    Brand: "اپسون",
                    Price: 112000000m,
                    OldPrice: 126000000m,
                    DiscountedPrice: 112000000m,
                    Stock: 9,
                    HasWarranty: true,
                    Badge: "پرفروش",
                    Image: "/images/blog4.png",
                    Rating: 47,
                    Reviews: 10
                )
            };

            var order = 1;
            foreach (var item in seedProducts)
            {
                var product = new Product
                {
                    ProductTypeId = 5, // SimpleProduct
                    VisibleIndividually = true,
                    Name = item.Title,
                    ShortDescription = item.Badge,
                    FullDescription = $"{item.Title} - عرضه شده با تضمین اصالت توسط دای‌تک",
                    AdminComment = item.Image, // stores storefront image path for API
                    Sku = item.Sku,
                    Price = item.DiscountedPrice > 0 ? item.DiscountedPrice : item.Price,
                    OldPrice = item.OldPrice > 0 ? item.OldPrice : (item.DiscountedPrice > 0 ? item.Price : 0m),
                    StockQuantity = item.Stock,
                    GuarantyId = item.HasWarranty ? 1 : null,
                    ApprovedRatingSum = item.Rating,
                    ApprovedTotalReviews = item.Reviews,
                    ShowOnHomepage = true,
                    Published = true,
                    AllowCustomerReviews = true,
                    MarkAsNew = order <= 4,
                    OrderMinimumQuantity = 1,
                    OrderMaximumQuantity = 100,
                    DisplayOrder = order++,
                    CreatedOnUtc = now.AddMinutes(-order * 10),
                    UpdatedOnUtc = now
                };

                await productRepo.InsertAsync(product, publishEvent: false);

                if (categoryMap.TryGetValue(item.Category, out var cat))
                {
                    await productCategoryRepo.InsertAsync(new ProductCategory
                    {
                        ProductId = product.Id,
                        CategoryId = cat.Id,
                        IsFeaturedProduct = !string.IsNullOrEmpty(item.Badge),
                        DisplayOrder = 1
                    }, publishEvent: false);
                }

                if (brandMap.TryGetValue(item.Brand, out var brand))
                {
                    await productManufacturerRepo.InsertAsync(new ProductManufacturer
                    {
                        ProductId = product.Id,
                        ManufacturerId = brand.Id,
                        IsFeaturedProduct = !string.IsNullOrEmpty(item.Badge),
                        DisplayOrder = 1
                    }, publishEvent: false);
                }
            }

            logger.LogInformation("Seeded {Count} DaiTech products into SQL Server.", seedProducts.Length);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "DaitechCatalogSeeder skipped or encountered an error during startup.");
        }
    }

    private sealed record SeedProduct(
        string Sku,
        string Title,
        string Category,
        string Brand,
        decimal Price,
        decimal OldPrice,
        decimal DiscountedPrice,
        int Stock,
        bool HasWarranty,
        string Badge,
        string Image,
        int Rating,
        int Reviews
    );
}
