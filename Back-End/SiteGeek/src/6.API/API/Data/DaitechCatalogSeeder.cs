using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Festival;
using Domain.Interfaces.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Persistence;
using SharedKernel.Settings.Social;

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
            var hasProfile = skuProfiles.TryGetValue(p.Sku ?? string.Empty, out var prof);
            if (!hasProfile)
            {
                prof = (
                    p.ProductTypeId == (int)ProductType.GroupedProduct ? "باندل تخصصی کامل دای‌تک" : "3LCD / DLP حرفه‌ای",
                    "1920 × 1080 (Full HD)",
                    "۴۰۰۰ انسی لومن",
                    "بیش از 1:100,000",
                    p.CustomerClubPoint > 0 ? p.CustomerClubPoint : Math.Max(100, (int)(p.Price / 1_000_000m) * 10),
                    new[] { "تضمین اصالت و گارانتی معتبر دای‌تک", "آماده نصب و راه‌اندازی تخصصی", "مشاوره رایگان پیش از خرید", "ارسال سریع به سراسر کشور" }
                );
            }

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

        logger.LogInformation("DaiTech catalog enrichment completed for {Count} products.", allProducts.Count);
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
