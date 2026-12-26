using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Festival;
using Domain.Entities.Topics;
using Domain.Interfaces.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Persistence;
using SharedKernel.Settings.Social;
using SharedKernel.Settings.Topics;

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
            // Always repair GiftProduct citext->integer columns & placeholder Store fields on startup
            try
            {
                var dp = scope.ServiceProvider.GetService<ISiteGeekDataProvider>();
                if (dp != null)
                {
                    await dp.ExecuteNonQueryAsync(@"
                        DO $$
                        BEGIN
                            IF EXISTS (
                                SELECT 1 FROM information_schema.columns
                                WHERE table_schema = 'public' AND table_name = 'GiftProduct'
                                  AND column_name = 'ProductId1' AND udt_name <> 'int4'
                            ) THEN
                                ALTER TABLE ""GiftProduct""
                                    ALTER COLUMN ""ProductId1"" TYPE integer USING COALESCE(NULLIF(trim(""ProductId1""::text), '')::integer, 0),
                                    ALTER COLUMN ""ProductId2"" TYPE integer USING COALESCE(NULLIF(trim(""ProductId2""::text), '')::integer, 0),
                                    ALTER COLUMN ""DisplayOrder"" TYPE integer USING COALESCE(NULLIF(trim(""DisplayOrder""::text), '')::integer, 0);
                            END IF;
                        END $$;");

                    await dp.ExecuteNonQueryAsync(@"
                        UPDATE ""Store""
                        SET ""Url"" = 'http://localhost:3000/',
                            ""Hosts"" = 'localhost:3000,localhost:5002,127.0.0.1:3000,127.0.0.1:5002,daitech-admin:8080,daitech.ir,www.daitech.ir'
                        WHERE ""Url"" ILIKE '%sitegeekk%' OR ""Hosts"" ILIKE '%yourstore.com%' OR ""Hosts"" NOT LIKE '%localhost:5002%';

                        UPDATE ""Store""
                        SET ""CompanyAddress"" = 'تهران، میدان ولیعصر، خیابان فلسطین'
                        WHERE ""CompanyAddress"" IS NULL
                           OR trim(""CompanyAddress"") = ''
                           OR ""CompanyAddress"" ILIKE '%your company country%';");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Startup schema/store repair warning.");
            }

            await EnsureBlogArticlesSeededAsync(scope.ServiceProvider, logger);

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
                logger.LogInformation("DaiTech catalog already seeded ({Count} products). Running additive enrichment...", existingProducts.Count);
                await EnrichExistingCatalogAsync(scope.ServiceProvider, logger);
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

            logger.LogInformation("Seeded {Count} DaiTech products into PostgreSQL.", seedProducts.Length);
            await EnrichExistingCatalogAsync(scope.ServiceProvider, logger);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "DaitechCatalogSeeder skipped or encountered an error during startup.");
        }
    }

    private static async Task EnrichExistingCatalogAsync(IServiceProvider services, ILogger logger)
    {
        var productRepo = services.GetRequiredService<IRepository<Product>>();
        var specAttrRepo = services.GetRequiredService<IRepository<SpecificationAttribute>>();
        var specOptRepo = services.GetRequiredService<IRepository<SpecificationAttributeOption>>();
        var prodSpecRepo = services.GetRequiredService<IRepository<ProductSpecificationAttribute>>();
        var genericAttrRepo = services.GetRequiredService<IRepository<GenericAttribute>>();
        var festivalRepo = services.GetRequiredService<IRepository<Festival>>();
        var festivalItemRepo = services.GetRequiredService<IRepository<FestivalItem>>();
        var crossSellRepo = services.GetRequiredService<IRepository<CrossSellProduct>>();
        var settingRepo = services.GetRequiredService<IRepository<Setting>>();

        var now = DateTime.UtcNow;
        var allProducts = (await productRepo.GetAllAsync(
            q => q.Where(p => p.Published && !p.Deleted),
            includeDeleted: false)).ToList();

        if (allProducts.Count == 0)
            return;

        // 1. Ensure 4 core optical SpecificationAttributes exist
        var specDefs = new[]
        {
            ("تکنولوژی نمایش", 1),
            ("رزولوشن", 2),
            ("شدت روشنایی", 3),
            ("کنتراست داینامیک", 4)
        };

        var existingAttrs = (await specAttrRepo.GetAllAsync(q => q)).ToList();
        var attrMap = new Dictionary<string, SpecificationAttribute>();
        foreach (var (name, order) in specDefs)
        {
            var attr = existingAttrs.FirstOrDefault(a => a.Name == name);
            if (attr == null)
            {
                attr = new SpecificationAttribute
                {
                    Name = name,
                    DisplayOrder = order,
                    AllowFiltering = false,
                    Highlight = true,
                    CreatedOnUtc = now
                };
                await specAttrRepo.InsertAsync(attr, publishEvent: false);
            }
            attrMap[name] = attr;
        }

        var existingOpts = (await specOptRepo.GetAllAsync(q => q)).ToList();
        var existingProdSpecs = (await prodSpecRepo.GetAllAsync(q => q)).ToList();
        var existingGenericAttrs = (await genericAttrRepo.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "Product"))).ToList();

        async Task<SpecificationAttributeOption> EnsureOptionAsync(int attrId, string optName)
        {
            var opt = existingOpts.FirstOrDefault(o => o.SpecificationAttributeId == attrId && o.Name == optName);
            if (opt == null)
            {
                opt = new SpecificationAttributeOption
                {
                    SpecificationAttributeId = attrId,
                    Name = optName,
                    ColorSquaresRgb = string.Empty,
                    DisplayOrder = 1,
                    CreatedOnUtc = now
                };
                await specOptRepo.InsertAsync(opt, publishEvent: false);
                existingOpts.Add(opt);
            }
            return opt;
        }

        // Per-SKU authentic technical profile
        var skuProfiles = new Dictionary<string, (string Tech, string Res, string Lumens, string Contrast, int ClubPoints, string[] Highlights)>(StringComparer.OrdinalIgnoreCase)
        {
            ["DAITECH-OPT-HD28E"] = (
                "DLP سینمایی با چرخ رنگ ۶ بخشی",
                "1920 × 1080 (Full HD)",
                "۳۸۰۰ انسی لومن",
                "بیش از 1:30,000",
                1200,
                new[] { "کیفیت تصویر Full HD واقعی برای سینمای خانگی", "تاخیر ورودی پایین مناسب فیلم و گیمینگ", "عمر لامپ تا ۱۵٬۰۰۰ ساعت در حالت Eco+", "پشتیبانی کامل از نمایش سه‌بعدی (3D Ready)" }
            ),
            ["DAITECH-XIA-SMART2"] = (
                "LED هوشمند پرتابل",
                "1920 × 1080 (Full HD)",
                "۵۰۰ انسی لومن",
                "بیش از 1:100,000",
                350,
                new[] { "پروژکتور مینی هوشمند با سیستم‌عامل Android TV", "فوکوس خودکار و تصحیح کیستون چندزاویه", "اسپیکر استریو Dolby Audio داخلی", "طراحی کم‌حجم و قابل حمل برای منزل و سفر" }
            ),
            ["DAITECH-BENQ-TH685"] = (
                "DLP گیمینگ با نرخ تازه‌سازی ۱۲۰Hz",
                "1920 × 1080 (Full HD HDR)",
                "۳۵۰۰ انسی لومن",
                "بیش از 1:10,000",
                700,
                new[] { "تاخیر ورودی فوق‌العاده پایین ۸.۳ میلی‌ثانیه", "پشتیبانی از HDR10 و حالت اختصاصی بازی", "اسپیکر داخلی ۵ وات با تفکیک صدای بازی", "روشنایی بالا مناسب اتاق‌های روشن" }
            ),
            ["DAITECH-OPT-W400LVE"] = (
                "DLP اداری و آموزشی پرنور",
                "1280 × 800 (WXGA)",
                "۴۰۰۰ انسی لومن",
                "بیش از 1:25,000",
                450,
                new[] { "شدت روشنایی ۴۰۰۰ لومن مناسب کلاس و اتاق جلسه", "پورت‌های کامل HDMI، VGA و USB Power", "اسپیکر قدرتمند ۱۰ وات بدون نیاز به سیستم صوتی", "مصرف انرژی بهینه با عمر لامپ طولانی" }
            ),
            ["DAITECH-EPS-EBE10"] = (
                "3LCD با خروجی رنگ یکنواخت",
                "1024 × 768 (XGA)",
                "۳۶۰۰ انسی لومن",
                "بیش از 1:15,000",
                380,
                new[] { "تکنولوژی 3LCD اپسون بدون اثر رنگین‌کمانی", "روشنایی سفید و رنگی برابر ۳۶۰۰ لومن", "راه‌اندازی سریع با تصحیح کیستون افقی و عمودی", "گزینه اقتصادی و بادوام برای آموزشگاه‌ها" }
            ),
            ["DAITECH-SONY-VPLHW65"] = (
                "SXRD سینمایی حرفه‌ای سونی",
                "1920 × 1080 (Full HD)",
                "۱۸۰۰ انسی لومن",
                "بیش از 1:120,000",
                1300,
                new[] { "پنل اختصاصی SXRD سونی با کنتراست بی‌نظیر", "پردازشگر Reality Creation برای وضوح فوق‌العاده", "لنز شیفت عمودی و افقی برای نصب دقیق", "عملکرد فوق‌العاده بی‌صدا مناسب سالن سینما" }
            ),
            ["DAITECH-PANA-PTVZ580"] = (
                "3LCD سالنی و کنفرانسی",
                "1920 × 1200 (WUXGA)",
                "۵۰۰۰ انسی لومن",
                "بیش از 1:16,000",
                950,
                new[] { "شدت روشنایی قدرتمند ۵۰۰۰ لومن برای سالن‌های بزرگ", "رزولوشن WUXGA با نمایش دقیق جزئیات نمودارها", "لنز با زوم اپتیکال ۱.۶ برابر و نصب منعطف", "فیلتر گردوغبار بادوام با نگهداری آسان" }
            ),
            ["DAITECH-EPS-EHTW7100"] = (
                "3LCD 4K PRO-UHD اپسون",
                "3840 × 2160 (4K UHD)",
                "۳۰۰۰ انسی لومن",
                "بیش از 1:100,000",
                1200,
                new[] { "تصویر فوق‌شفاف 4K PRO-UHD با پشتیبانی HDR10", "تکنولوژی 3LCD با غلظت رنگ سینمایی واقعی", "لنز شیفت گسترده افقی و عمودی + اسپیکر استریو", "مناسب سینمای خانگی لوکس و نمایشگر تا ۵۰۰ اینچ" }
            )
        };

        foreach (var p in allProducts)
        {
            // Only seed optical specs, highlights, and club points for known demo SKUs.
            // Never inject fake specs/highlights into admin-created products.
            if (!skuProfiles.TryGetValue(p.Sku ?? string.Empty, out var prof))
                continue;

            if (p.CustomerClubPoint <= 0 && prof.ClubPoints > 0)
            {
                p.CustomerClubPoint = prof.ClubPoints;
                await productRepo.UpdateAsync(p, publishEvent: false);
            }

            // Seed 4 optical specifications if product currently has none
            var hasSpecs = existingProdSpecs.Any(s => s.ProductId == p.Id);
            if (!hasSpecs && p.ProductTypeId != (int)ProductType.GroupedProduct)
            {
                var pairs = new[]
                {
                    ("تکنولوژی نمایش", prof.Tech, 1),
                    ("رزولوشن", prof.Res, 2),
                    ("شدت روشنایی", prof.Lumens, 3),
                    ("کنتراست داینامیک", prof.Contrast, 4)
                };
                foreach (var (attrName, val, dispOrder) in pairs)
                {
                    var attr = attrMap[attrName];
                    var opt = await EnsureOptionAsync(attr.Id, val);
                    var ps = new ProductSpecificationAttribute
                    {
                        ProductId = p.Id,
                        AttributeTypeId = (int)SpecificationAttributeType.Option,
                        SpecificationAttributeOptionId = opt.Id,
                        CustomValue = val,
                        AllowFiltering = false,
                        ShowOnProductPage = true,
                        DisplayOrder = dispOrder,
                        Highlight = true,
                        CreatedOnUtc = now
                    };
                    await prodSpecRepo.InsertAsync(ps, publishEvent: false);
                    existingProdSpecs.Add(ps);
                }
            }

            // Seed per-product Highlights GenericAttribute if missing
            var hasHighlights = existingGenericAttrs.Any(a => a.EntityId == p.Id && a.Key == "Highlights");
            if (!hasHighlights && prof.Highlights.Length > 0)
            {
                var ga = new GenericAttribute
                {
                    EntityId = p.Id,
                    KeyGroup = "Product",
                    Key = "Highlights",
                    Value = JsonConvert.SerializeObject(prof.Highlights),
                    StoreId = 1,
                    CreatedOrUpdatedDateUtc = now,
                    CreatedOnUtc = now
                };
                await genericAttrRepo.InsertAsync(ga, publishEvent: false);
                existingGenericAttrs.Add(ga);
            }
        }

        // 2. Ensure at least one active Festival exists for live countdown timers
        var activeFestivals = (await festivalRepo.GetAllAsync(
            q => q.Where(f => f.Published && !f.Deleted),
            includeDeleted: false))
            .Where(f => f.EndDate > now)
            .ToList();

        if (activeFestivals.Count == 0)
        {
            var discounted = allProducts.Where(p => p.OldPrice > p.Price && p.Price > 0).ToList();
            if (discounted.Count > 0)
            {
                var fest = new Festival
                {
                    Name = "تخفیف‌های شگفت‌انگیز دای‌تک",
                    Descriptions = "جشنواره فروش ویژه ویدئو پروژکتورهای دای‌تک",
                    StartDate = now.AddHours(-2),
                    EndDate = now.AddDays(2),
                    Published = true,
                    Deleted = false,
                    ShowInHomePage = true,
                    ProductFestival = true,
                    CreatedOnUtc = now
                };
                await festivalRepo.InsertAsync(fest, publishEvent: false);

                foreach (var dp in discounted)
                {
                    await festivalItemRepo.InsertAsync(new FestivalItem
                    {
                        FestivalId = fest.Id,
                        ItemId = dp.Id,
                        ItemName = dp.Name,
                        Price = dp.Price,
                        CreatedOnUtc = now
                    }, publishEvent: false);
                }
            }
        }

        // 3. Ensure CrossSellProduct mappings exist for Quick Accessories & Cart 5% Upsells
        var existingCrossSells = (await crossSellRepo.GetAllAsync(q => q)).ToList();
        if (existingCrossSells.Count == 0 && allProducts.Count >= 4)
        {
            var inStock = allProducts.Where(p => p.StockQuantity > 0).OrderBy(p => p.Price).ToList();
            var accessoriesPool = inStock.Take(3).ToList();
            foreach (var p in allProducts)
            {
                foreach (var acc in accessoriesPool)
                {
                    if (acc.Id == p.Id) continue;
                    await crossSellRepo.InsertAsync(new CrossSellProduct
                    {
                        ProductId1 = p.Id,
                        ProductId2 = acc.Id,
                        CreatedOnUtc = now
                    }, publishEvent: false);
                }
            }
        }

        // 4. Ensure DaiTech dynamic Social Networks settings exist (and clean legacy SiteGeek boilerplate)
        var allStoreSettings = (await settingRepo.GetAllAsync(
            q => q.Where(s => s.StoreId == 0),
            includeDeleted: false)).ToList();

        var existingSocialSetting = allStoreSettings.FirstOrDefault(s =>
            string.Equals(s.Name, SocialLinkConfig.SettingKey, StringComparison.OrdinalIgnoreCase));

        if (existingSocialSetting == null || string.IsNullOrWhiteSpace(existingSocialSetting.Value))
        {
            var defaultSocials = SocialLinkConfig.CreateDefaults();
            var socialJson = SocialLinkConfig.Serialize(defaultSocials);
            if (existingSocialSetting == null)
            {
                await settingRepo.InsertAsync(new Setting
                {
                    Name = SocialLinkConfig.SettingKey,
                    Value = socialJson,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existingSocialSetting.Value = socialJson;
                await settingRepo.UpdateAsync(existingSocialSetting, publishEvent: false);
            }

            var legacyReplacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["storeinformationsettings.instagramlink"] = "https://instagram.com/daitech.ir",
                ["storeinformationsettings.telegramlink"] = "https://t.me/daitech_ir",
                ["storeinformationsettings.whatsapplink"] = "https://wa.me/982191314014",
                ["storeinformationsettings.twitterlink"] = "https://x.com/daitech_ir",
                ["storeinformationsettings.youtubelink"] = "https://youtube.com/@daitech",
                ["storeinformationsettings.facebooklink"] = string.Empty
            };

            foreach (var (sKey, sVal) in legacyReplacements)
            {
                var row = allStoreSettings.FirstOrDefault(s => string.Equals(s.Name, sKey, StringComparison.OrdinalIgnoreCase));
                if (row != null && SocialLinkConfig.IsBoilerplateUrl(row.Value))
                {
                    row.Value = sVal;
                    await settingRepo.UpdateAsync(row, publishEvent: false);
                }
                else if (row == null && !string.IsNullOrWhiteSpace(sVal))
                {
                    await settingRepo.InsertAsync(new Setting
                    {
                        Name = sKey,
                        Value = sVal,
                        StoreId = 0
                    }, publishEvent: false);
                }
            }
        }

        // 5. Ensure DaiTech Persian CMS text pages exist & follow Figma Text Template (777:5351)
        await EnsureDaiTechTextPagesAsync(services, logger);

        logger.LogInformation("DaiTech catalog enrichment completed for {Count} products.", allProducts.Count);
    }

    private static async Task EnsureDaiTechTextPagesAsync(IServiceProvider services, ILogger logger)
    {
        var topicRepo = services.GetRequiredService<IRepository<Topic>>();
        var attrRepo = services.GetRequiredService<IRepository<GenericAttribute>>();

        var seedPages = new[]
        {
            new SeedTextPage(
                SystemName: "ConditionsOfUse",
                Title: "قوانین و مقررات",
                HeroTitle: "قوانین و مقررات استفاده از\nفروشگاه تخصصی دای‌تک",
                HeroSubtitle: "این توافق‌نامه تحت قوانین کشور جمهوری اسلامی ایران، قانون تجارت الکترونیک و قانون حمایت از حقوق مصرف‌کننده تنظیم و منعقد گردیده است و به معنی توافق کامل کاربر با شرایط استفاده از دای‌تک خواهد بود.",
                IncludeCol1: true,
                IncludeCol2: true,
                DisplayOrder: 3,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "قوانین سایت",
                        Content = "توافق کامل شما با شرایط مندرج در متن، شرط عضویت و پذیرش شما به عنوان عضو و همراه سایت «دای‌تک» (DaiTech) می‌باشد. ورود کاربران به سایت دای‌تک هنگام استفاده از پروفایل شخصی، طرح‌های تشویقی، مجله خبری، تخفیف‌های شگفت‌انگیز و سایر خدمات ارائه‌شده توسط دای‌تک به معنای آگاه بودن و پذیرفتن شرایط و قوانین و همچنین نحوه استفاده از سرویس‌ها و خدمات دای‌تک است. توجه داشته باشید که ثبت سفارش نیز در هر زمان به معنی پذیرفتن کامل کلیه شرایط و قوانین دای‌تک از سوی کاربر است."
                    },
                    new()
                    {
                        Title = "تأیید نهایی سفارش",
                        Content = "پس از تکمیل فرآیند انتخاب کالا، ثبت اطلاعات خریدار (حقیقی یا حقوقی) و انتخاب آدرس تحویل‌گیرنده، سفارش شما در سامانه دای‌تک ثبت می‌گردد. کلیه سفارش‌ها پیش از ارسال از نظر موجودی انبار، سلامت فیزیکی و اصالت گارانتی بررسی شده و در زمان انتخاب‌شده توسط کاربر به روش ارسال مدنظر تحویل داده می‌شوند."
                    },
                    new()
                    {
                        Title = "قوانین و مقررات صدور فاکتور و گارانتی",
                        Content = "در فروشگاه دای‌تک امکان صدور فاکتور رسمی برای اشخاص حقیقی و شرکت‌ها/سازمان‌ها (خریدار حقوقی) فراهم است. اطلاعات مالیاتی ثبت‌شده در زمان خرید در سند سفارش منجمد می‌شود و تمامی ویدئو پروژکتورها و تجهیزات عرضه‌شده همراه با تضمین اصالت کالا و کارت گارانتی معتبر تحویل می‌گردند."
                    },
                    new()
                    {
                        Title = "تعریف مشتری",
                        Content = "هر شخص حقیقی یا حقوقی و سازمانی که در سایت دای‌تک ثبت‌نام کرده و محصولی سفارش دهد یا از خدمات مشاوره، پشتیبانی و بلاگ سایت استفاده نماید مشتری شناخته می‌شود."
                    },
                    new()
                    {
                        Title = "تعریف فروشنده",
                        Content = "محصولاتی که در سایت برای سفارش موجود هستند توسط دای‌تک تهیه و به مشتریان عرضه می‌شوند؛ این محصولات مستقیماً از تامین‌کنندگان رسمی و با گارانتی‌های معتبر عرضه می‌گردند تا تجربه خریدی مطمئن، شفاف و بدون دغدغه برای کاربران فراهم شود."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "AboutUs",
                Title: "درباره ما",
                HeroTitle: "روشنایی دقیق، تصویر بی‌نقص — ما\nدای‌تک هستیم!",
                HeroSubtitle: "فروشگاه تخصصی دای‌تک ارائه‌دهنده جدیدترین ویدئو پروژکتورهای خانگی، اداری، آموزشی و سالنی، پرده نمایش و تجهیزات سینمای خانگی با تضمین اصالت و گارانتی معتبر در سراسر ایران است.",
                IncludeCol1: true,
                IncludeCol2: false,
                DisplayOrder: 1,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "درباره فروشگاه تخصصی دای‌تک",
                        Content = "مجموعه دای‌تک با هدف ایجاد یک مرجع تخصصی، شفاف و قابل اعتماد برای انتخاب، مقایسه و خرید تجهیزات تصویری و ویدئو پروژکتور فعالیت خود را آغاز کرد. ما معتقدیم انتخاب پروژکتور مناسب بر اساس روشنایی محیط، فاصله پرتاب تصویر، رزولوشن و کاربری (خانگی، گیمینگ، آموزشی یا سالنی) نیازمند مشاوره دقیق و فنی است."
                    },
                    new()
                    {
                        Title = "تضمین اصالت کالا و گارانتی ۲۴ ماهه",
                        Content = "تمامی دستگاه‌های عرضه‌شده از برندهای معتبر جهانی از جمله اپسون (Epson)، پاناسونیک (Panasonic)، سونی (Sony)، بنکیو (BenQ)، اپتما (Optoma) و شیائومی (Xiaomi) با تضمین اصالت فیزیکی و گارانتی خدمات پس از فروش دای‌تک به دست مشتریان می‌رسند."
                    },
                    new()
                    {
                        Title = "تجهیز مراکز آموزشی، شرکت‌ها و سالن‌های همایش",
                        Content = "علاوه بر فروش تکی و سینمای خانگی، تیم مهندسی فروش دای‌تک آماده ارائه پیش‌فاکتور رسمی، مشاوره طراحی سیستم تصویر و صدا و تامین تجهیزات برای دانشگاه‌ها، مدارس هوشمند، شرکت‌ها و سازمان‌های دولتی و خصوصی است."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "ContactUs",
                Title: "تماس با ما",
                HeroTitle: "همیشه در کنار شما هستیم —\nتماس با تیم پشتیبانی دای‌تک",
                HeroSubtitle: "برای دریافت مشاوره تخصصی خرید ویدئو پروژکتور، پیگیری سفارش‌ها، درخواست پیش‌فاکتور سازمانی یا طرح سوالات فنی می‌توانید از راه‌های زیر با کارشناسان دای‌تک در ارتباط باشید.",
                IncludeCol1: true,
                IncludeCol2: false,
                DisplayOrder: 2,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "شماره تماس و پشتیبانی فروش",
                        Content = "تلفن مشاوره و پشتیبانی: ۰۲۱-۹۱۳۱۴۰۱۴\nساعات پاسخگویی: شنبه تا چهارشنبه از ساعت ۹ صبح تا ۱۸ عصر، و پنج‌شنبه‌ها از ساعت ۹ تا ۱۴."
                    },
                    new()
                    {
                        Title = "نشانی دفتر مرکزی و فروشگاه حضوری",
                        Content = "تهران، میدان ولیعصر، بلوار کشاورز، بعد از خیابان فلسطین، نبش کبکانیان، پلاک ۳، طبقه ۳، واحد ۱۳ — مجموعه تخصصی دای‌تک."
                    },
                    new()
                    {
                        Title = "پست الکترونیک و شبکه‌های اجتماعی",
                        Content = "برای ارسال درخواست‌های سازمانی و مکاتبات رسمی می‌توانید به نشانی ایمیل info@daitech.ir پیام ارسال کنید یا از طریق شبکه‌های اجتماعی رسمی دای‌تک (تلگرام، اینستاگرام و واتساپ) با ما در ارتباط باشید."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "Faq",
                Title: "سوالات متداول",
                HeroTitle: "درمورد خرید و ثبت سفارش سوالی دارید؟\nپاسخ سوالات متداول دای‌تک",
                HeroSubtitle: "پاسخ پرتکرارترین پرسش‌های کاربران درباره انتخاب ویدئو پروژکتور، نحوه ثبت سفارش، صدور فاکتور رسمی، ارسال سریع و شرایط گارانتی محصولات در این صفحه گردآوری شده است.",
                IncludeCol1: true,
                IncludeCol2: false,
                DisplayOrder: 4,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "چگونه ویدئو پروژکتور مناسب محیط خود را انتخاب کنم؟",
                        Content = "برای فضاهای روشن، کلاس درس یا اتاق جلسات پیشنهاد می‌شود دستگاهی با شدت روشنایی بالای ۳۵۰۰ انسی لومن انتخاب کنید. برای سینمای خانگی در محیط کم‌نور، کنتراست بالا و رزولوشن Full HD یا 4K اولویت بیشتری دارد. کارشناسان دای‌تک به‌صورت رایگان شما را راهنمایی می‌کنند."
                    },
                    new()
                    {
                        Title = "آیا امکان دریافت فاکتور رسمی برای شرکت‌ها وجود دارد؟",
                        Content = "بله؛ کافی است در بخش اطلاعات کاربری یا هنگام تکمیل خرید، گزینه «خریدار حقوقی» را انتخاب کرده و مشخصات شرکت (نام شرکت، کد اقتصادی و شناسه ملی ۱۱ رقمی) را ثبت کنید تا فاکتور رسمی به‌نام سازمان صادر شود."
                    },
                    new()
                    {
                        Title = "زمان و روش ارسال سفارش‌ها چگونه است؟",
                        Content = "سفارش‌های شهر تهران از طریق پیک اکسپرس ویژه تهران در همان روز یا بازه زمانی انتخابی شما ارسال می‌شوند. سفارش‌های سایر شهرها با بسته‌بندی ایمن از طریق پست پیشتاز یا تیپاکس ارسال شده و کد رهگیری در پروفایل کاربری ثبت می‌شود."
                    },
                    new()
                    {
                        Title = "آیا می‌توانم گیرنده سفارش را فرد دیگری انتخاب کنم؟",
                        Content = "بله؛ در سیستم دای‌تک اطلاعات خریدار (صدور فاکتور) کاملاً مجزا از اطلاعات تحویل‌گیرنده (آدرس ارسال) است و می‌توانید در هر سفارش، آدرس و نام تحویل‌گیرنده دلخواه خود را ثبت یا انتخاب نمایید."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "CorporateSales",
                Title: "خرید سازمانی",
                HeroTitle: "تأمین تجهیزات تصویری سازمان‌ها،\nشرکت‌ها و مراکز آموزشی",
                HeroSubtitle: "دای‌تک با ارائه مشاوره تخصصی، قیمت‌گذاری همکاری، امکان صدور پیش‌فاکتور و فاکتور رسمی ارزش افزوده، همراه مطمئن پروژه‌های تجهیز سالن‌های کنفرانس و کلاس‌های هوشمند است.",
                IncludeCol1: false,
                IncludeCol2: true,
                DisplayOrder: 5,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "مزایای خرید سازمانی از دای‌تک",
                        Content = "در خریدهای تعدادی و سازمانی، کارشناسان فروش B2B دای‌تک بر اساس ابعاد سالن، نور محیط و بودجه پروژه، بهترین ترکیب ویدئو پروژکتور، پرده نمایش برقی یا دستی، پایه سقفی و کابل‌های استاندارد را پیشنهاد می‌دهند."
                    },
                    new()
                    {
                        Title = "صدور پیش‌فاکتور و فاکتور رسمی حقوقی",
                        Content = "کلیه سفارش‌های سازمانی با ثبت اطلاعات حقوقی در سامانه دای‌تک قابلیت صدور فاکتور رسمی مورد تایید سازمان امور مالیاتی را دارند و از گارانتی معتبر و خدمات نصب بهره‌مند می‌شوند."
                    },
                    new()
                    {
                        Title = "نحوه ثبت درخواست سازمانی",
                        Content = "برای دریافت پیش‌فاکتور و مشاوره رایگان پروژه می‌توانید با واحد فروش سازمانی به شماره ۰۲۱-۹۱۳۱۴۰۱۴ تماس بگیرید یا سفارش خود را مستقیماً با هویت خریدار حقوقی در سایت ثبت کنید."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "DeviceSetup",
                Title: "تنظیمات دستگاه",
                HeroTitle: "راهنمای نصب، کالیبراسیون و\nتنظیمات ویدئو پروژکتور",
                HeroSubtitle: "نکات کاربردی برای دستیابی به بیشترین کیفیت تصویر، تنظیم دقیق زاویه، فوکوس لنز، نگهداری از لامپ و افزایش طول عمر ویدئو پروژکتور شما.",
                IncludeCol1: false,
                IncludeCol2: true,
                DisplayOrder: 6,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "تنظیم فاصله پرتاب و اندازه تصویر",
                        Content = "پیش از نصب ثابت پایه سقفی، نسبت پرتاب (Throw Ratio) دستگاه خود را با عرض پرده نمایش تطبیق دهید. قرار گرفتن لنز در مرکز افقی پرده باعث کاهش نیاز به اصلاح ذوزنقه دیجیتال (Keystone) و حفظ حداکثر شفافیت پیکسل‌ها می‌شود."
                    },
                    new()
                    {
                        Title = "تنظیمات رنگ و حالت Eco برای عمر بیشتر لامپ",
                        Content = "در محیط‌های تاریک سینمای خانگی، فعال‌سازی حالت Cinema و Eco Mode علاوه بر بهبود عمق رنگ مشکی و کاهش صدای فن، طول عمر لامپ دستگاه را تا چند هزار ساعت افزایش می‌دهد."
                    },
                    new()
                    {
                        Title = "نگهداری فیلتر هوا و خاموش کردن اصولی",
                        Content = "همیشه پیش از قطع برق دستگاه، از طریق دکمه Power اجازه دهید فن خنک‌کننده دستگاه چرخه سردسازی لامپ را کامل کند. همچنین تمیز کردن دوره‌ای فیلتر هوا هر ۳ تا ۶ ماه یک‌بار از داغ شدن بیش از حد سیستم نوری جلوگیری می‌کند."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "ShippingInfo",
                Title: "فروش و ارسال کالا",
                HeroTitle: "شرایط فروش، بسته‌بندی ایمن و\nارسال سریع سفارش‌های دای‌تک",
                HeroSubtitle: "تمامی تجهیزات حساس اپتیکی و ویدئو پروژکتورها در دای‌تک با بسته‌بندی ضربه‌گیر استاندارد و بیمه حمل ارسال می‌شوند تا در کوتاه‌ترین زمان و با سلامت کامل به دست شما برسند.",
                IncludeCol1: false,
                IncludeCol2: true,
                DisplayOrder: 7,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "ارسال اکسپرس ویژه شهر تهران",
                        Content = "کاربران ساکن شهر تهران می‌توانند در مرحله تکمیل سفارش، گزینه «اکسپرس ویژه تهران» را انتخاب کرده و مرسوله خود را در بازه زمانی دلخواه با پیک اختصاصی دای‌تک تحویل بگیرند."
                    },
                    new()
                    {
                        Title = "ارسال به سراسر ایران با پست پیشتاز و تیپاکس",
                        Content = "سفارش‌های سایر شهرها ظرف ۱ تا ۳ روز کاری از طریق پست پیشتاز یا تیپاکس ارسال می‌گردند. کد رهگیری مرسوله بلافاصله پس از تحویل به شرکت پستی در بخش سفارش‌های حساب کاربری قابل مشاهده خواهد بود."
                    },
                    new()
                    {
                        Title = "نکات هنگام تحویل مرسوله",
                        Content = "لطفاً هنگام تحویل کالا از مامور ارسال، سلامت فیزیکی بسته‌بندی و پلمپ کالا را بررسی نمایید و در صورت مشاهده هرگونه آسیب ظاهری در حمل، موضوع را بلافاصله با پشتیبانی ۰۲۱-۹۱۳۱۴۰۱۴ در میان بگذارید."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "Warranty",
                Title: "گارانتی محصولات",
                HeroTitle: "تضمین اصالت کالا و\nگارانتی خدمات ۲۴ ماهه دای‌تک",
                HeroSubtitle: "خرید تجهیزات تصویری یک سرمایه‌گذاری بلندمدت است؛ تمامی محصولات عرضه‌شده در دای‌تک با تضمین اصالت اورجینال و پشتیبانی فنی معتبر ارائه می‌شوند.",
                IncludeCol1: false,
                IncludeCol2: false,
                DisplayOrder: 8,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "شرایط پوشش گارانتی دای‌تک",
                        Content = "دستگاه‌های دارای برچسب و کارت گارانتی دای‌تک تحت پوشش خدمات فنی تخصصی، عیب‌یابی سخت‌افزاری، سرویس سیستم نوری و تامین قطعات اصلی در مرکز خدمات مجاز قرار دارند."
                    },
                    new()
                    {
                        Title = "تضمین اصالت و سلامت فیزیکی در تحویل",
                        Content = "کلیه کالاها پیش از ارسال از نظر شماره سریال، اقلام همراه (ریموت کنترل، کابل برق، دفترچه راهنما) و سلامت ظاهری کنترل شده و با ضمانت اصالت برند تحویل داده می‌شوند."
                    },
                    new()
                    {
                        Title = "موارد خارج از شمول گارانتی",
                        Content = "آسیب‌های ناشی از ضربه فیزیکی، نفوذ مایعات، نوسانات شدید برق بدون محافظ، دستکاری توسط مراکز غیرمجاز و پایان عمر طبیعی لامپ مصرفی مشمول شرایط استاندارد خدمات خارج از گارانتی (با تعرفه مصوب) خواهند بود."
                    }
                }
            ),
            new SeedTextPage(
                SystemName: "PrivacyInfo",
                Title: "حریم خصوصی",
                HeroTitle: "حفاظت از اطلاعات شخصی و\nحریم خصوصی کاربران دای‌تک",
                HeroSubtitle: "دای‌تک به حریم خصوصی کاربران خود احترام گذاشته و متعهد به حفاظت از تمامی اطلاعات هویتی، مالیاتی و نشانی‌های ثبت‌شده در حساب کاربری شما است.",
                IncludeCol1: false,
                IncludeCol2: false,
                DisplayOrder: 9,
                Sections: new List<TopicTextSection>
                {
                    new()
                    {
                        Title = "اطلاعاتی که برای پردازش سفارش ثبت می‌شود",
                        Content = "اطلاعات هویتی خریدار (حقیقی یا حقوقی)، شماره تماس و نشانی تحویل‌گیرنده صرفاً برای پردازش سفارش، ارسال مرسوله، صدور فاکتور رسمی و ارائه خدمات گارانتی استفاده می‌شوند."
                    },
                    new()
                    {
                        Title = "عدم افشای اطلاعات به اشخاص ثالث",
                        Content = "فروشگاه دای‌تک متعهد است اطلاعات شخصی و تماس کاربران را به هیچ عنوان در اختیار اشخاص یا شرکت‌های تبلیغاتی ثالث قرار ندهد و انتقال داده تنها در حدود الزامات قانونی و خدمات پستی انجام می‌شود."
                    }
                }
            )
        };

        var existingTopics = (await topicRepo.GetAllAsync(q => q)).ToList();
        var existingAttrs = (await attrRepo.GetAllAsync(
            q => q.Where(a => a.KeyGroup == TopicTextTemplateConfig.TopicKeyGroup &&
                              a.Key == TopicTextTemplateConfig.AttributeKey))).ToList();

        var seededOrUpgraded = 0;

        foreach (var seed in seedPages)
        {
            var topic = existingTopics.FirstOrDefault(t =>
                string.Equals(t.SystemName, seed.SystemName, StringComparison.OrdinalIgnoreCase));

            var htmlBody = TopicTextTemplateConfig.BuildHtmlFromSections(seed.Sections);
            var templateCfg = new TopicTextTemplateConfig
            {
                HeroTitle = seed.HeroTitle,
                HeroSubtitle = seed.HeroSubtitle,
                TemplateStyle = TopicTextTemplateConfig.DefaultTemplateStyle,
                Sections = seed.Sections
            };

            if (topic == null)
            {
                topic = new Topic
                {
                    SystemName = seed.SystemName,
                    Title = seed.Title,
                    Body = htmlBody,
                    MetaTitle = seed.Title,
                    MetaDescription = seed.HeroSubtitle,
                    Published = true,
                    IncludeInSitemap = true,
                    IncludeInFooterColumn1 = seed.IncludeCol1,
                    IncludeInFooterColumn2 = seed.IncludeCol2,
                    DisplayOrder = seed.DisplayOrder,
                    TopicTemplateId = 1
                };
                await topicRepo.InsertAsync(topic, publishEvent: false);
                existingTopics.Add(topic);
                seededOrUpgraded++;
            }
            else if (TopicTextTemplateConfig.IsBoilerplateContent(topic.Title, topic.Body))
            {
                topic.Title = seed.Title;
                topic.Body = htmlBody;
                topic.MetaTitle = seed.Title;
                topic.MetaDescription = seed.HeroSubtitle;
                topic.Published = true;
                topic.IncludeInFooterColumn1 = seed.IncludeCol1;
                topic.IncludeInFooterColumn2 = seed.IncludeCol2;
                topic.DisplayOrder = seed.DisplayOrder;
                await topicRepo.UpdateAsync(topic, publishEvent: false);
                seededOrUpgraded++;
            }

            // Ensure structured Text Template GenericAttribute exists (non-destructive if admin already saved one)
            var attr = existingAttrs.FirstOrDefault(a => a.EntityId == topic.Id);
            if (attr == null)
            {
                var newAttr = new GenericAttribute
                {
                    EntityId = topic.Id,
                    KeyGroup = TopicTextTemplateConfig.TopicKeyGroup,
                    Key = TopicTextTemplateConfig.AttributeKey,
                    Value = TopicTextTemplateConfig.Serialize(templateCfg),
                    StoreId = 0,
                    CreatedOrUpdatedDateUtc = DateTime.UtcNow
                };
                await attrRepo.InsertAsync(newAttr, publishEvent: false);
                existingAttrs.Add(newAttr);
            }
        }

        if (seededOrUpgraded > 0)
            logger.LogInformation("DaiTech CMS text pages seeded/upgraded: {Count} pages.", seededOrUpgraded);
    }

    private static async Task EnsureBlogArticlesSeededAsync(IServiceProvider sp, ILogger logger)
    {
        var topicRepo = sp.GetRequiredService<IRepository<Topic>>();
        var existingBlogs = (await topicRepo.GetAllAsync(q => q))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) && t.SystemName.StartsWith("Blog-", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (existingBlogs.Count > 0)
            return;

        var defaultBlogs = new[]
        {
            (
                SystemName: "Blog-guide-to-buying-home-projector",
                Title: "راهنمای جامع خرید ویدئو پروژکتور خانگی در سال ۱۴۰۵",
                Keywords: "پروژکتور خانگی,راهنمای خرید,سینمای خانگی",
                Description: "در این راهنما مهم‌ترین معیارهای انتخاب ویدئو پروژکتور خانگی از جمله شدت روشنایی انسی لومن، رزولوشن 4K و کنتراست را بررسی می‌کنیم.",
                Body: "<p><img src=\"/images/blog1.png\" alt=\"راهنمای خرید ویدئو پروژکتور خانگی\" /></p><h2>چطور بهترین پروژکتور خانگی را انتخاب کنیم؟</h2><p>برای ساخت یک سینمای خانگی باکیفیت، اولین فاکتور میزان نور محیط است. اگر اتاق شما تاریک است، روشنایی ۲۰۰۰ تا ۳۰۰۰ انسی لومن کافی خواهد بود؛ اما در پذیرایی روشن بهتر است سراغ مدل‌های بالای ۳۵۰۰ انسی لومن بروید.</p><h3>رزولوشن و نسبت پرتاب</h3><p>رزولوشن Full HD (1080p) و 4K UHD بهترین جزئیات تصویر را در ابعاد ۱۰۰ تا ۱۵۰ اینچ ارائه می‌دهند. همچنین پیش از خرید، فاصله نصب تا پرده نمایش را با نسبت پرتاب لنز (Throw Ratio) دستگاه تطبیق دهید.</p>"
            ),
            (
                SystemName: "Blog-dlp-vs-3lcd-projectors",
                Title: "تفاوت تکنولوژی DLP و 3LCD در ویدئو پروژکتورها چیست؟",
                Keywords: "DLP,3LCD,تکنولوژی تصویر,مقایسه",
                Description: "مقایسه تخصصی دو فناوری محبوب 3LCD اپسون و DLP بنکیو و اپتما از نظر دقت رنگ، کنتراست، طول عمر لامپ و کاربرد.",
                Body: "<p><img src=\"/images/blog2.png\" alt=\"تفاوت DLP و 3LCD\" /></p><h2>مقایسه دقیق DLP در برابر 3LCD</h2><p>پروژکتورهای 3LCD (به‌ویژه مدل‌های اپسون و پاناسونیک) به دلیل استفاده از سه پنل مجزای قرمز، سبز و آبی، رنگ‌های بسیار زنده و بدون افکت رنگین‌کمانی ارائه می‌دهند.</p><p>در مقابل، فناوری DLP در مدل‌های سینمایی و گیمینگ اپتما و بنکیو، کنتراست بومی بالا، تاخیر ورودی بسیار کم و بدنه فشرده‌تر را به ارمغان می‌آورد.</p>"
            ),
            (
                SystemName: "Blog-ansi-lumens-explained",
                Title: "انسی لومن (ANSI Lumens) چیست و چه عددی برای کلاس یا سالن مناسب است؟",
                Keywords: "انسی لومن,روشنایی پروژکتور,پروژکتور آموزشی,پروژکتور سالنی",
                Description: "توضیح ساده و کاربردی استاندارد ANSI Lumens و جدول انتخاب روشنایی مناسب برای اتاق تاریک، کلاس درس، اتاق جلسات و سالن همایش.",
                Body: "<p><img src=\"/images/blog3.png\" alt=\"استاندارد انسی لومن\" /></p><h2>چرا عدد انسی لومن مهم‌ترین مشخصه روشنایی است؟</h2><p>استاندارد ANSI Lumens میزان واقعی نور تابیده‌شده بر پرده نمایش را اندازه‌گیری می‌کند. برای اتاق جلسات و کلاس‌های روشن حداقل ۳۶۰۰ تا ۴۵۰۰ انسی لومن و برای سالن‌های کنفرانس بزرگ ۵۰۰۰ انسی لومن به بالا توصیه می‌شود.</p>"
            ),
            (
                SystemName: "Blog-gaming-projector-input-lag",
                Title: "معرفی بهترین ویدئو پروژکتورهای گیمینگ با تاخیر ورودی پایین و نرخ ۱۲۰ هرتز",
                Keywords: "پروژکتور گیمینگ,نرخ نوسازی,Input Lag",
                Description: "بررسی تخصصی Input Lag، نرخ تازه‌سازی ۱۲۰ و ۲۴۰ هرتز و ویژگی‌های کلیدی ویدئو پروژکتورهای گیمینگ برای PS5 و Xbox Series X.",
                Body: "<p><img src=\"/images/blog4.png\" alt=\"پروژکتور گیمینگ\" /></p><h2>چه ویژگی‌هایی یک پروژکتور را برای بازی مناسب می‌کند؟</h2><p>در بازی‌های رقابتی، تاخیر ورودی (Input Lag) زیر ۱۶ میلی‌ثانیه و پشتیبانی از نرخ نوسازی ۱۲۰Hz اهمیت حیاتی دارد. مدل‌هایی مانند BenQ TH685 و Optoma HD28E تجربه بازی روی صفحه ۱۲۰ اینچی را بدون افت واکنش ممکن می‌کنند.</p>"
            )
        };

        var ord = 1;
        foreach (var b in defaultBlogs)
        {
            await topicRepo.InsertAsync(new Topic
            {
                SystemName = b.SystemName,
                Title = b.Title,
                Body = b.Body,
                MetaTitle = b.Title,
                MetaKeywords = b.Keywords,
                MetaDescription = b.Description,
                Published = true,
                IncludeInSitemap = true,
                DisplayOrder = ord++,
                TopicTemplateId = 1
            }, publishEvent: false);
        }

        logger.LogInformation("Seeded {Count} default DaiTech blog articles.", defaultBlogs.Length);
    }

    private sealed record SeedTextPage(
        string SystemName,
        string Title,
        string HeroTitle,
        string HeroSubtitle,
        bool IncludeCol1,
        bool IncludeCol2,
        int DisplayOrder,
        List<TopicTextSection> Sections
    );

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
