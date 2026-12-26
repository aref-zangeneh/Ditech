using System.Text.Json;
using System.Text.RegularExpressions;
using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Application.Security;
using Domain.Defaults;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Localization;
using Domain.Entities.Security;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;

namespace Presentation.Infrastructure;

/// <summary>
/// Ensures all DaiTech Persian Admin & Storefront localization resources from
/// App_Data/Localization/daitech-admin-fa.json exist and are properly localized in PostgreSQL.
/// Idempotent and fast on startup: inserts missing keys and upgrades legacy English/untranslated
/// placeholders ([**] or non-Persian values) while preserving custom Persian edits made by admins.
/// </summary>
public static partial class DaitechPersianLocalizationSeeder
{
    private static readonly Regex PersianCharRegex = new(@"[\u0600-\u06FF\uFB50-\uFDFF\uFE70-\uFEFF]", RegexOptions.Compiled);
    private static readonly Regex DottedKeyRegex = new(@"^[a-z0-9_]+\.[a-z0-9_.]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static async Task SeedAsync(IServiceProvider services, string contentRootPath)
    {
        try
        {
            var filePath = Path.Combine(contentRootPath, "App_Data", "Localization", "daitech-admin-fa.json");
            if (!File.Exists(filePath))
                return;

            var json = await File.ReadAllTextAsync(filePath);
            var desired = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (desired == null || desired.Count == 0)
                return;

            using var scope = services.CreateScope();
            var languageService = scope.ServiceProvider.GetService<ILanguageService>();
            var lsrRepository = scope.ServiceProvider.GetService<IRepository<LocaleStringResource>>();
            var cacheManager = scope.ServiceProvider.GetService<IStaticCacheManager>();

            if (languageService == null || lsrRepository == null)
                return;

            var languages = await languageService.GetAllLanguagesAsync(showHidden: true);
            var persianLang = languages.FirstOrDefault(l =>
                    string.Equals(l.LanguageCulture, "fa-IR", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(l.UniqueSeoCode, "fa", StringComparison.OrdinalIgnoreCase))
                ?? languages.FirstOrDefault();

            if (persianLang == null)
                return;

            var existingList = await lsrRepository.GetAllAsync(
                query => query.Where(r => r.LanguageId == persianLang.Id));

            var existingByKey = new Dictionary<string, LocaleStringResource>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in existingList)
            {
                if (!string.IsNullOrWhiteSpace(item.ResourceName) && !existingByKey.ContainsKey(item.ResourceName))
                    existingByKey[item.ResourceName] = item;
            }

            var toInsert = new List<LocaleStringResource>();
            var toUpdate = new List<LocaleStringResource>();

            foreach (var (rawKey, rawVal) in desired)
            {
                var key = rawKey?.Trim().ToLowerInvariant();
                var val = rawVal?.Trim();
                if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(val))
                    continue;

                if (!existingByKey.TryGetValue(key, out var existing))
                {
                    toInsert.Add(new LocaleStringResource
                    {
                        LanguageId = persianLang.Id,
                        ResourceName = key,
                        ResourceValue = val
                    });
                }
                else
                {
                    var cur = existing.ResourceValue?.Trim() ?? string.Empty;
                    var needsUpgrade = string.IsNullOrEmpty(cur)
                        || cur.Contains("[**]", StringComparison.Ordinal)
                        || cur.Contains("گوگل‌مپ", StringComparison.Ordinal)
                        || cur.Contains("گوگل مپ", StringComparison.Ordinal)
                        || cur.Contains("نقشه‌های گوگل", StringComparison.Ordinal)
                        || cur.Contains("OperatorName", StringComparison.Ordinal)
                        || cur.Contains("SenderNumber", StringComparison.Ordinal)
                        || (cur.Contains("{0}", StringComparison.Ordinal) && key.EndsWith(".downloadmoreplugins", StringComparison.OrdinalIgnoreCase))
                        || (key == "admin.configuration.countries" && cur == "کشورها")
                        || (key == "admin.configuration.countries.fields.name" && cur == "نام")
                        || (key == "admin.configuration.countries.fields.numberofstates" && cur == "تعداد استان‌ها")
                        || DottedKeyRegex.IsMatch(cur)
                        || (!PersianCharRegex.IsMatch(cur) && PersianCharRegex.IsMatch(val));

                    if (needsUpgrade && !string.Equals(cur, val, StringComparison.Ordinal))
                    {
                        existing.ResourceValue = val;
                        toUpdate.Add(existing);
                    }
                }
            }

            if (toInsert.Count > 0)
                await lsrRepository.InsertAsync(toInsert, publishEvent: false);

            if (toUpdate.Count > 0)
                await lsrRepository.UpdateAsync(toUpdate, publishEvent: false);

            if ((toInsert.Count > 0 || toUpdate.Count > 0) && cacheManager != null)
            {
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);
                await cacheManager.RemoveByPrefixAsync(SiteGeekLocalizationDefaults.LocaleStringResourcesByNamePrefix, persianLang.Id);
            }

            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Synced Persian resources (LanguageId={persianLang.Id}): inserted={toInsert.Count}, updated={toUpdate.Count}, totalCatalog={desired.Count}");

            await EnsureCreatedOnUtcColumnsAsync(scope.ServiceProvider);
            await EnsureIranProvincesSeededAsync(scope.ServiceProvider, cacheManager);
            await EnsureSuperAdminPermissionsAsync(scope.ServiceProvider, cacheManager);
            await EnsureMetricMeasuresAsync(scope.ServiceProvider, cacheManager);
            await EnsureOfficeMachineColorsSeededAsync(scope.ServiceProvider, cacheManager);
            await EnsureBundleLocalizationAndTemplatesAsync(scope.ServiceProvider, persianLang.Id, cacheManager);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Non-fatal warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Ensures tables whose services filter/order by BaseEntity.CreatedOnUtc actually have
    /// the "CreatedOnUtc" column in PostgreSQL (idempotent schema guard).
    /// </summary>
    private static async Task EnsureCreatedOnUtcColumnsAsync(IServiceProvider sp)
    {
        try
        {
            var dataProvider = sp.GetService<ISiteGeekDataProvider>();
            if (dataProvider == null)
                return;

            var tables = new[]
            {
                "Address",
                "Affiliate",
                "Campaign",
                "CustomerClub",
                "GdprLog",
                "GiftCard",
                "NewsLetterSubscription",
                "OrderNote",
                "Product",
                "ProductReview",
                "QueuedSMS",
                "Shipment",
                "ShoppingCartItem",
                "VendorNote",
                "WalletHistory"
            };

            foreach (var table in tables)
            {
                await dataProvider.ExecuteNonQueryAsync(
                    $"ALTER TABLE \"{table}\" ADD COLUMN IF NOT EXISTS \"CreatedOnUtc\" timestamp without time zone NOT NULL DEFAULT (now() AT TIME ZONE 'utc');");
            }

            // Ensure ShippingMethodStateProvinceMapping exists for /Admin/Shipping/Restrictions
            await dataProvider.ExecuteNonQueryAsync(@"
                CREATE TABLE IF NOT EXISTS ""ShippingMethodStateProvinceMapping"" (
                    ""ShippingMethodId"" integer NOT NULL REFERENCES ""ShippingMethod""(""Id"") ON DELETE CASCADE,
                    ""StateProvinceId"" integer NOT NULL REFERENCES ""StateProvince""(""Id"") ON DELETE CASCADE,
                    PRIMARY KEY (""ShippingMethodId"", ""StateProvinceId"")
                );");

            // Repair GiftProduct columns created as citext instead of integer (fixes PostgreSQL 42883 on /api/products/{id}, /api/cart, /Admin/Product/GiftProductList)
            await dataProvider.ExecuteNonQueryAsync(@"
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

            // Repair legacy placeholder Store URL / Hosts / CompanyAddress
            await dataProvider.ExecuteNonQueryAsync(@"
                UPDATE ""Store""
                SET ""Url"" = 'http://localhost:3000/',
                    ""Hosts"" = 'localhost:3000,localhost:5002,127.0.0.1:3000,127.0.0.1:5002,daitech-admin:8080,daitech.ir,www.daitech.ir'
                WHERE ""Url"" ILIKE '%sitegeekk%' OR ""Hosts"" ILIKE '%yourstore.com%' OR ""Hosts"" NOT LIKE '%localhost:5002%';

                UPDATE ""Store""
                SET ""CompanyAddress"" = 'تهران، میدان ولیعصر، خیابان فلسطین'
                WHERE ""CompanyAddress"" IS NULL
                   OR trim(""CompanyAddress"") = ''
                   OR ""CompanyAddress"" ILIKE '%your company country%';

                -- Audit #45: Clean legacy SiteGeek branding, Persian typos, English shipping methods & test fixtures
                UPDATE public.""LocaleStringResource""
                SET ""ResourceValue"" = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(""ResourceValue"",
                    'سایت‌گیک‌کامرس', 'دای‌تک'),
                    'سایت‌گیک', 'دای‌تک'),
                    'سغارش', 'سفارش'),
                    '(فاقد مالیات(', '(فاقد مالیات)'),
                    'فهزست', 'فهرست')
                WHERE ""ResourceValue"" LIKE '%سایت‌گیک%'
                   OR ""ResourceValue"" LIKE '%سغارش%'
                   OR ""ResourceValue"" LIKE '%(فاقد مالیات(%'
                   OR ""ResourceValue"" LIKE '%فهزست%';

                UPDATE public.""ShippingMethod"" SET ""Name"" = 'ارسال با پست پیشتاز', ""Description"" = 'ارسال سراسری با پست پیشتاز (۲ تا ۴ روز کاری)' WHERE ""Name"" = 'Ground';
                UPDATE public.""ShippingMethod"" SET ""Name"" = 'ارسال اکسپرس ویژه تهران', ""Description"" = 'تحویل فوری همان‌روز با پیک اختصاصی دای‌تک در تهران' WHERE ""Name"" = 'Next Day Air';
                UPDATE public.""ShippingMethod"" SET ""Name"" = 'ارسال با تیپاکس', ""Description"" = 'ارسال سریع با تیپاکس (پس‌کرایه هنگام تحویل)' WHERE ""Name"" = '2nd Day Air';

                -- Audit #27: Soft-delete unprofessional test fixtures from storefront catalog
                UPDATE public.""Product"" SET ""Published"" = FALSE, ""Deleted"" = TRUE WHERE ""Name"" LIKE '%اشلق%' OR ""Name"" = 'مصطفی';
                UPDATE public.""Manufacturer"" SET ""Published"" = FALSE, ""Deleted"" = TRUE WHERE ""Name"" LIKE '%اشلق%' OR ""Name"" = 'مصطفی';
                UPDATE public.""Guaranty"" SET ""IsDeleted"" = TRUE WHERE ""Name"" LIKE '%اشلق%';");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] CreatedOnUtc schema guard warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Seeds all 31 Iranian provinces and their key cities into StateProvince & City tables
    /// when StateProvince is empty so Admin Locations, Shipping Restrictions, Shipping Weight Rules,
    /// Payment Restrictions, and Regional Sales Reports all work cleanly out of the box.
    /// </summary>
    private static async Task EnsureIranProvincesSeededAsync(IServiceProvider sp, IStaticCacheManager cacheManager)
    {
        try
        {
            var spRepo = sp.GetService<IRepository<StateProvince>>();
            var cityRepo = sp.GetService<IRepository<City>>();
            if (spRepo == null || cityRepo == null)
                return;

            var existingCount = (await spRepo.GetAllAsync(q => q)).Count;
            if (existingCount > 0)
                return;

            var provinces = new (string Name, string Code, string[] Cities)[]
            {
                ("تهران", "TH", new[] { "تهران", "ری", "شمیرانات", "شهریار", "اسلامشهر", "پردیس", "ورامین", "دماوند" }),
                ("البرز", "AL", new[] { "کرج", "فردیس", "ساوجبلاغ", "نظرآباد" }),
                ("اصفهان", "ES", new[] { "اصفهان", "کاشان", "نجف‌آباد", "خمینی‌شهر", "شاهین‌شهر" }),
                ("خراسان رضوی", "KR", new[] { "مشهد", "نیشابور", "سبزوار", "تربت حیدریه" }),
                ("فارس", "FA", new[] { "شیراز", "مرودشت", "جهرم", "کازرون", "لار" }),
                ("آذربایجان شرقی", "EA", new[] { "تبریز", "میانه", "مراغه", "مرند", "اهر", "بناب" }),
                ("آذربایجان غربی", "WA", new[] { "ارومیه", "خوی", "میاندوآب", "مهاباد" }),
                ("خوزستان", "KZ", new[] { "اهواز", "آبادان", "دزفول", "خرمشهر", "ماهشهر" }),
                ("مازندران", "MZ", new[] { "ساری", "بابل", "آمل", "قائمشهر", "چالوس", "رامسر" }),
                ("گیلان", "GL", new[] { "رشت", "بندر انزلی", "لاهیجان", "لنگرود" }),
                ("قم", "QM", new[] { "قم" }),
                ("کرمان", "KM", new[] { "کرمان", "سیرجان", "رفسنجان", "جیرفت" }),
                ("یزد", "YZ", new[] { "یزد", "میبد", "اردکان" }),
                ("همدان", "HD", new[] { "همدان", "ملایر", "نهاوند" }),
                ("مرکزی", "MK", new[] { "اراک", "ساوه", "خمین" }),
                ("قزوین", "QZ", new[] { "قزوین", "تاکستان", "البرز" }),
                ("گلستان", "GO", new[] { "گرگان", "گنبد کاووس", "بندر ترکمن" }),
                ("اردبیل", "AR", new[] { "اردبیل", "پارس‌آباد", "مشگین‌شهر" }),
                ("زنجان", "ZN", new[] { "زنجان", "ابهر", "خرمدره" }),
                ("سمنان", "SM", new[] { "سمنان", "شاهرود", "دامغان", "گرمسار" }),
                ("کردستان", "KD", new[] { "سنندج", "سقز", "مریوان", "بانه" }),
                ("کرمانشاه", "KS", new[] { "کرمانشاه", "اسلام‌آباد غرب", "کنگاور" }),
                ("لرستان", "LR", new[] { "خرم‌آباد", "بروجرد", "دورود" }),
                ("بوشهر", "BU", new[] { "بوشهر", "برازجان", "عسلویه" }),
                ("هرمزگان", "HG", new[] { "بندرعباس", "قشم", "کیش", "میناب" }),
                ("سیستان و بلوچستان", "SB", new[] { "زاهدان", "چابهار", "زابل", "ایرانشهر" }),
                ("چهارمحال و بختیاری", "CB", new[] { "شهرکرد", "بروجن", "فارسان" }),
                ("کهگیلویه و بویراحمد", "KB", new[] { "یاسوج", "گچساران", "دهدشت" }),
                ("ایلام", "IL", new[] { "ایلام", "دهلران", "ایوان" }),
                ("خراسان شمالی", "KN", new[] { "بجنورد", "شیروان", "اسفراین" }),
                ("خراسان جنوبی", "KJ", new[] { "بیرجند", "قاین", "طبس" })
            };

            var order = 1;
            foreach (var (name, code, cities) in provinces)
            {
                var spEntity = new StateProvince
                {
                    Name = name,
                    TwoLetterIsoCode = code,
                    ThreeLetterIsoCode = "IR" + code[0],
                    NumericIsoCode = 364,
                    AllowsBilling = true,
                    AllowsShipping = true,
                    SubjectToVat = true,
                    Published = true,
                    DisplayOrder = order++,
                    LimitedToStores = false
                };
                await spRepo.InsertAsync(spEntity, publishEvent: false);

                var cityOrder = 1;
                foreach (var cityName in cities)
                {
                    await cityRepo.InsertAsync(new City
                    {
                        StateProvinceId = spEntity.Id,
                        Name = cityName,
                        Abbreviation = code,
                        Published = true,
                        DisplayOrder = cityOrder++
                    }, publishEvent: false);
                }
            }

            if (cacheManager != null)
            {
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<StateProvince>.Prefix);
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<City>.Prefix);
            }
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Seeded {provinces.Length} Iranian provinces & cities.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Iran provinces seed warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Ensures missing custom SiteGeek permissions (such as ManageUrlRedirects) exist in PermissionRecord
    /// and that the Administrators (مدیران سیستم) role has full access to all Admin modules.
    /// </summary>
    private static async Task EnsureSuperAdminPermissionsAsync(IServiceProvider sp, IStaticCacheManager cacheManager)
    {
        try
        {
            var permRepo = sp.GetService<IRepository<PermissionRecord>>();
            var mappingRepo = sp.GetService<IRepository<PermissionRecordCustomerRoleMapping>>();
            var roleRepo = sp.GetService<IRepository<CustomerRole>>();

            if (permRepo == null || mappingRepo == null || roleRepo == null)
                return;

            var adminRole = (await roleRepo.GetAllAsync(
                q => q.Where(r => r.SystemName == "Administrators")))
                .FirstOrDefault();

            if (adminRole == null)
                return;

            var allPerms = (await permRepo.GetAllAsync(q => q)).ToList();

            // Ensure ManageUrlRedirects exists in PermissionRecord
            if (!allPerms.Any(p => string.Equals(p.SystemName, StandardPermissionProvider.ManageUrlRedirect.SystemName, StringComparison.OrdinalIgnoreCase)))
            {
                var newPerm = new PermissionRecord
                {
                    Name = "Admin area. Manage URL Redirects",
                    SystemName = StandardPermissionProvider.ManageUrlRedirect.SystemName,
                    Category = "Configuration"
                };
                await permRepo.InsertAsync(newPerm, publishEvent: false);
                allPerms.Add(newPerm);
            }

            var existingMappings = await mappingRepo.GetAllAsync(
                q => q.Where(m => m.CustomerRoleId == adminRole.Id));
            var mappedPermIds = existingMappings.Select(m => m.PermissionRecordId).ToHashSet();

            var toInsert = allPerms
                .Where(p => !mappedPermIds.Contains(p.Id))
                .Select(p => new PermissionRecordCustomerRoleMapping
                {
                    CustomerRoleId = adminRole.Id,
                    PermissionRecordId = p.Id
                })
                .ToList();

            if (toInsert.Count > 0)
            {
                await mappingRepo.InsertAsync(toInsert, publishEvent: false);
                if (cacheManager != null)
                {
                    await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<PermissionRecord>.Prefix);
                    await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<PermissionRecordCustomerRoleMapping>.Prefix);
                }
                Console.WriteLine($"[DaitechPersianLocalizationSeeder] Mapped {toInsert.Count} missing permissions to Administrators role (RoleId={adminRole.Id}).");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Permission sync warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Enforces a pure Metric measurement system across the entire platform:
    /// Weights: کیلوگرم (kg, base ratio 1) and گرم (grams, ratio 1000).
    /// Dimensions: سانتی‌متر (centimetres, base ratio 1), میلی‌متر (millimetres, ratio 10), متر (meters, ratio 0.01).
    /// Removes imperial units (ounce, lb, inches, feet) and sets MeasureSettings BaseWeightId & BaseDimensionId.
    /// </summary>
    private static async Task EnsureMetricMeasuresAsync(IServiceProvider sp, IStaticCacheManager? cacheManager)
    {
        try
        {
            var weightRepo = sp.GetService<IRepository<MeasureWeight>>();
            var dimRepo = sp.GetService<IRepository<MeasureDimension>>();
            var settingService = sp.GetService<Application.Configuration.ISettingService>();
            var dataProvider = sp.GetService<ISiteGeekDataProvider>();
            if (weightRepo == null || dimRepo == null || settingService == null)
                return;

            var weights = (await weightRepo.GetAllAsync(q => q)).ToList();
            var kg = weights.FirstOrDefault(w => string.Equals(w.SystemKeyword, "kg", StringComparison.OrdinalIgnoreCase));
            if (kg == null)
            {
                kg = new MeasureWeight { Name = "کیلوگرم", SystemKeyword = "kg", Ratio = 1m, DisplayOrder = 1 };
                await weightRepo.InsertAsync(kg, publishEvent: false);
            }
            else if (kg.Name != "کیلوگرم" || kg.Ratio != 1m || kg.DisplayOrder != 1)
            {
                kg.Name = "کیلوگرم";
                kg.Ratio = 1m;
                kg.DisplayOrder = 1;
                await weightRepo.UpdateAsync(kg, publishEvent: false);
            }

            var grams = weights.FirstOrDefault(w => string.Equals(w.SystemKeyword, "grams", StringComparison.OrdinalIgnoreCase));
            if (grams == null)
            {
                grams = new MeasureWeight { Name = "گرم", SystemKeyword = "grams", Ratio = 1000m, DisplayOrder = 2 };
                await weightRepo.InsertAsync(grams, publishEvent: false);
            }
            else if (grams.Name != "گرم" || grams.Ratio != 1000m || grams.DisplayOrder != 2)
            {
                grams.Name = "گرم";
                grams.Ratio = 1000m;
                grams.DisplayOrder = 2;
                await weightRepo.UpdateAsync(grams, publishEvent: false);
            }

            var imperialWeights = weights.Where(w =>
                string.Equals(w.SystemKeyword, "ounce", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(w.SystemKeyword, "lb", StringComparison.OrdinalIgnoreCase)).ToList();
            if (imperialWeights.Count > 0)
            {
                if (dataProvider != null)
                {
                    var impIds = string.Join(",", imperialWeights.Select(w => w.Id));
                    await dataProvider.ExecuteNonQueryAsync(
                        $"UPDATE \"Product\" SET \"BasepriceUnitId\" = {kg.Id} WHERE \"BasepriceUnitId\" IN ({impIds}); " +
                        $"UPDATE \"Product\" SET \"BasepriceBaseUnitId\" = {kg.Id} WHERE \"BasepriceBaseUnitId\" IN ({impIds});");
                }
                foreach (var iw in imperialWeights)
                    await weightRepo.DeleteAsync(iw, publishEvent: false);
            }

            var dims = (await dimRepo.GetAllAsync(q => q)).ToList();
            var cm = dims.FirstOrDefault(d => string.Equals(d.SystemKeyword, "centimetres", StringComparison.OrdinalIgnoreCase));
            var inch = dims.FirstOrDefault(d => string.Equals(d.SystemKeyword, "inches", StringComparison.OrdinalIgnoreCase));
            if (cm == null && inch != null)
            {
                inch.Name = "سانتی‌متر";
                inch.SystemKeyword = "centimetres";
                inch.Ratio = 1m;
                inch.DisplayOrder = 1;
                await dimRepo.UpdateAsync(inch, publishEvent: false);
                cm = inch;
            }
            else if (cm == null)
            {
                cm = new MeasureDimension { Name = "سانتی‌متر", SystemKeyword = "centimetres", Ratio = 1m, DisplayOrder = 1 };
                await dimRepo.InsertAsync(cm, publishEvent: false);
            }
            else if (cm.Name != "سانتی‌متر" || cm.Ratio != 1m || cm.DisplayOrder != 1)
            {
                cm.Name = "سانتی‌متر";
                cm.Ratio = 1m;
                cm.DisplayOrder = 1;
                await dimRepo.UpdateAsync(cm, publishEvent: false);
            }

            var mm = dims.FirstOrDefault(d => string.Equals(d.SystemKeyword, "millimetres", StringComparison.OrdinalIgnoreCase));
            if (mm == null)
            {
                mm = new MeasureDimension { Name = "میلی‌متر", SystemKeyword = "millimetres", Ratio = 10m, DisplayOrder = 2 };
                await dimRepo.InsertAsync(mm, publishEvent: false);
            }
            else if (mm.Name != "میلی‌متر" || mm.Ratio != 10m || mm.DisplayOrder != 2)
            {
                mm.Name = "میلی‌متر";
                mm.Ratio = 10m;
                mm.DisplayOrder = 2;
                await dimRepo.UpdateAsync(mm, publishEvent: false);
            }

            var meters = dims.FirstOrDefault(d => string.Equals(d.SystemKeyword, "meters", StringComparison.OrdinalIgnoreCase));
            if (meters == null)
            {
                meters = new MeasureDimension { Name = "متر", SystemKeyword = "meters", Ratio = 0.01m, DisplayOrder = 3 };
                await dimRepo.InsertAsync(meters, publishEvent: false);
            }
            else if (meters.Name != "متر" || meters.Ratio != 0.01m || meters.DisplayOrder != 3)
            {
                meters.Name = "متر";
                meters.Ratio = 0.01m;
                meters.DisplayOrder = 3;
                await dimRepo.UpdateAsync(meters, publishEvent: false);
            }

            var imperialDims = dims.Where(d =>
                d.Id != cm.Id &&
                (string.Equals(d.SystemKeyword, "inches", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(d.SystemKeyword, "feet", StringComparison.OrdinalIgnoreCase))).ToList();
            foreach (var idim in imperialDims)
                await dimRepo.DeleteAsync(idim, publishEvent: false);

            var measureSettings = await settingService.LoadSettingAsync<SharedKernel.Settings.Directory.MeasureSettings>();
            if (measureSettings.BaseWeightId != kg.Id || measureSettings.BaseDimensionId != cm.Id)
            {
                measureSettings.BaseWeightId = kg.Id;
                measureSettings.BaseDimensionId = cm.Id;
                await settingService.SaveSettingAsync(measureSettings);
            }

            if (cacheManager != null)
            {
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<MeasureWeight>.Prefix);
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<MeasureDimension>.Prefix);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Metric measures sync warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Ensures the standard 'رنگ' ProductAttribute and all 18 professional office machine
    /// predefined colors with accurate hex ColorCode values exist in PostgreSQL (idempotent).
    /// </summary>
    private static async Task EnsureOfficeMachineColorsSeededAsync(IServiceProvider sp, IStaticCacheManager? cacheManager)
    {
        try
        {
            var attrRepo = sp.GetService<IRepository<Domain.Entities.Catalog.ProductAttribute>>();
            var predefRepo = sp.GetService<IRepository<Domain.Entities.Catalog.PredefinedProductAttributeValue>>();
            if (attrRepo == null || predefRepo == null)
                return;

            var allAttrs = (await attrRepo.GetAllAsync(q => q)).ToList();
            var colorAttr = allAttrs.FirstOrDefault(a =>
                string.Equals(a.Name?.Trim(), "رنگ", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.Name?.Trim(), "Color", StringComparison.OrdinalIgnoreCase));

            if (colorAttr == null)
            {
                colorAttr = new Domain.Entities.Catalog.ProductAttribute
                {
                    Name = "رنگ",
                    Description = "انتخاب رنگ بدنه محصول"
                };
                await attrRepo.InsertAsync(colorAttr, publishEvent: false);
            }

            var existing = (await predefRepo.GetAllAsync(
                q => q.Where(v => v.ProductAttributeId == colorAttr.Id))).ToList();
            var existingByName = existing.ToDictionary(v => (v.Name ?? string.Empty).Trim(), v => v, StringComparer.OrdinalIgnoreCase);

            var officeColors = new (string Name, string Hex, bool IsPreSelected, int DisplayOrder)[]
            {
                ("سفید", "#FFFFFF", true, 1),
                ("مشکی", "#111827", false, 2),
                ("مشکی مات", "#1F2937", false, 3),
                ("مشکی پیانویی (براق)", "#0A0A0A", false, 4),
                ("خاکستری روشن", "#D1D5DB", false, 5),
                ("خاکستری (طوسی)", "#6B7280", false, 6),
                ("نوک‌مدادی (خاکستری تیره)", "#374151", false, 7),
                ("نقره‌ای", "#C0C0C0", false, 8),
                ("تیتانیومی (خاکستری فضایی)", "#525866", false, 9),
                ("سفید صدفی (شیری)", "#F5F5F0", false, 10),
                ("کرم اداری (بژ)", "#E5DEC9", false, 11),
                ("سفید و مشکی", "#2D3138", false, 12),
                ("سفید و خاکستری", "#9CA3AF", false, 13),
                ("سرمه‌ای", "#1E3A5F", false, 14),
                ("آبی کاربنی", "#2563EB", false, 15),
                ("قرمز", "#DC2626", false, 16),
                ("طلایی شامپاینی", "#D4AF37", false, 17),
                ("سبز زیتونی اداری", "#2F6F4E", false, 18),
            };

            var inserted = 0;
            foreach (var (name, hex, isPre, order) in officeColors)
            {
                if (existingByName.TryGetValue(name, out var found))
                {
                    if (string.IsNullOrWhiteSpace(found.ColorCode))
                    {
                        found.ColorCode = hex;
                        await predefRepo.UpdateAsync(found, publishEvent: false);
                    }
                    continue;
                }

                await predefRepo.InsertAsync(new Domain.Entities.Catalog.PredefinedProductAttributeValue
                {
                    ProductAttributeId = colorAttr.Id,
                    Name = name,
                    ColorCode = hex,
                    PriceAdjustment = 0m,
                    PriceAdjustmentUsePercentage = false,
                    WeightAdjustment = 0m,
                    Cost = 0m,
                    IsPreSelected = isPre,
                    DisplayOrder = order
                }, publishEvent: false);
                inserted++;
            }

            if (inserted > 0 && cacheManager != null)
            {
                await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Domain.Entities.Catalog.PredefinedProductAttributeValue>.Prefix);
                Console.WriteLine($"[DaitechPersianLocalizationSeeder] Seeded {inserted} office machine colors for ProductAttribute '{colorAttr.Name}' (Id={colorAttr.Id}).");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Office colors seed warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Ensures Bundle / Grouped product localization strings and ProductTemplate display names
    /// use clean, fluent Persian terminology (idempotent).
    /// </summary>
    private static async Task EnsureBundleLocalizationAndTemplatesAsync(IServiceProvider sp, int persianLangId, IStaticCacheManager? cacheManager)
    {
        try
        {
            var lsrRepo = sp.GetService<IRepository<LocaleStringResource>>();
            var tplRepo = sp.GetService<IRepository<Domain.Entities.Catalog.ProductTemplate>>();
            if (lsrRepo != null)
            {
                var bundleResources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["admin.catalog.products.associatedproducts"] = "محصولات داخل باندل",
                    ["admin.catalog.products.associatedproducts.addnew"] = "افزودن محصول به باندل",
                    ["admin.catalog.products.associatedproducts.note1"] = "محصولاتی که به این لیست اضافه می‌کنید به‌عنوان اقلام تشکیل‌دهنده این پکیج باندل نمایش داده می‌شوند.",
                    ["admin.catalog.products.associatedproducts.note2"] = "هر محصول ساده می‌تواند همزمان در چند باندل مختلف عضو باشد بدون اینکه از لیست محصولات فروشگاه حذف شود.",
                    ["admin.catalog.products.associatedproducts.savebeforeedit"] = "برای افزودن محصولات داخل باندل، ابتدا این محصول باندل را ذخیره کنید (ذخیره و ادامه ویرایش).",
                    ["admin.catalog.products.associatedproducts.fields.product"] = "نام محصول",
                    ["admin.catalog.products.associatedproducts.fields.displayorder"] = "ترتیب نمایش",
                    ["admin.catalog.products.associatedproducts.trytoaddselfgroupedproduct"] = "نمی‌توانید خود محصول باندل را به‌عنوان زیرمجموعه به خودش اضافه کنید.",
                    ["admin.catalog.products.fields.associatedtoproductname"] = "عضو باندل:",
                    ["admin.catalog.products.fields.sku"] = "شناسه کالا (SKU)",
                    ["admin.catalog.products.fields.visibleindividually"] = "نمایش مستقل در فروشگاه",
                    ["admin.catalog.attributes.specificationattributes"] = "مشخصات فنی",
                    ["admin.common.view"] = "نمایش",
                    ["admin.common.update"] = "به‌روزرسانی",
                    ["admin.common.cancel"] = "انصراف",
                    ["enums.domain.entities.catalog.enums.producttype.groupedproduct"] = "محصول گروهی (باندل)",
                    ["enums.domain.entities.catalog.enums.producttype.simpleproduct"] = "محصول ساده",
                    // Audit #45: Missing Festival, SMS, QueuedSMS, Report, GDPR & Branding Persian keys
                    ["admin.promotions.festivals"] = "جشنواره‌ها و کمپین‌ها",
                    ["admin.promotions.festivals.addnew"] = "افزودن جشنواره جدید",
                    ["admin.promotions.festivals.editfestivaldetails"] = "ویرایش جشنواره",
                    ["admin.promotions.festivals.backtolist"] = "بازگشت به فهرست جشنواره‌ها",
                    ["admin.promotions.festivals.fields.name"] = "نام جشنواره",
                    ["admin.promotions.festivals.fields.startdateutc"] = "تاریخ شروع",
                    ["admin.promotions.festivals.fields.enddateutc"] = "تاریخ پایان",
                    ["admin.promotions.festivals.fields.isactive"] = "فعال",
                    ["admin.promotions.festivals.fields.displayorder"] = "ترتیب نمایش",
                    ["admin.contentmanagement.smstemplates"] = "قالب‌های پیامکی",
                    ["admin.contentmanagement.smstemplates.addnew"] = "افزودن قالب پیامکی جدید",
                    ["admin.contentmanagement.smstemplates.backtolist"] = "بازگشت به فهرست قالب‌های پیامکی",
                    ["admin.contentmanagement.smstemplates.fields.name"] = "نام قالب",
                    ["admin.contentmanagement.smstemplates.fields.body"] = "متن پیامک",
                    ["admin.contentmanagement.smstemplates.fields.isactive"] = "فعال",
                    ["admin.contentmanagement.smstemplates.fields.smsaccount"] = "حساب پیامکی",
                    ["admin.system.queuedsmss"] = "صف پیامک‌های خروجی",
                    ["admin.system.queuedsmss.fields.id"] = "شناسه",
                    ["admin.system.queuedsmss.fields.from"] = "شماره فرستنده",
                    ["admin.system.queuedsmss.fields.to"] = "شماره گیرنده",
                    ["admin.system.queuedsmss.fields.body"] = "متن پیامک",
                    ["admin.system.queuedsmss.fields.createdon"] = "تاریخ ثبت",
                    ["admin.system.queuedsmss.fields.senton"] = "تاریخ ارسال",
                    ["admin.system.queuedsmss.fields.senttries"] = "تعداد تلاش",
                    ["admin.system.queuedsmss.fields.priority"] = "اولویت",
                    ["admin.system.queuedsmss.list.searchstartdate"] = "از تاریخ",
                    ["admin.system.queuedsmss.list.searchenddate"] = "تا تاریخ",
                    ["admin.system.queuedsmss.list.searchto"] = "شماره گیرنده",
                    ["admin.system.queuedsmss.list.loadnotsent"] = "فقط ارسال‌نشده‌ها",
                    ["admin.system.queuedsmss.list.maxsenttries"] = "حداکثر تلاش ارسال",
                    ["admin.system.queuedsmss.list.godirectlytonumber"] = "رفتن مستقیم به شناسه پیامک",
                    ["admin.system.queuedsmss.requeued"] = "پیامک با موفقیت مجدداً در صف ارسال قرار گرفت.",
                    ["admin.system.queuedsmss.updated"] = "پیامک صف با موفقیت به‌روزرسانی شد.",
                    ["admin.system.queuedsmss.deleted"] = "پیامک با موفقیت حذف شد.",
                    ["admin.system.queuedsmss.deletedall"] = "تمامی پیامک‌های صف حذف شدند.",
                    ["admin.configuration.smsaccounts"] = "حساب‌های پیامکی",
                    ["admin.configuration.smsaccounts.fields.operatorname"] = "نام پنل / اپراتور پیامکی",
                    ["admin.configuration.smsaccounts.fields.sendernumber"] = "شماره خط ارسال",
                    ["admin.configuration.smsaccounts.fields.isdefaultsmsaccount"] = "حساب پیش‌فرض",
                    ["admin.configuration.payment.methodrestrictions"] = "محدودیت روش‌های پرداخت",
                    ["admin.configuration.payment.methodrestrictions.description"] = "در این بخش می‌توانید مشخص کنید کدام روش پرداخت در کدام استان یا شهر غیرفعال باشد.",
                    ["admin.configuration.payment.methodrestrictions.country"] = "استان / شهر",
                    ["admin.configuration.payment.methodrestrictions.updated"] = "محدودیت روش‌های پرداخت ذخیره شد.",
                    ["admin.customers.customers.walletpoint"] = "کیف پول مشتری",
                    ["admin.customers.customers.walletactivitylog"] = "گزارش فعالیت‌های کیف پول",
                    ["admin.customers.customers.fields.vatnumber"] = "شناسه اقتصادی / مالیاتی",
                    ["admin.common.exporttoexcel"] = "خروجی اکسل",
                    ["admin.common.exporttoexcel.all"] = "خروجی اکسل (همه)",
                    ["admin.common.exporttoexcel.selected"] = "خروجی اکسل (انتخاب‌شده‌ها)",
                    ["admin.common.importfromexcel"] = "بارگذاری با اکسل",
                    ["admin.customers.gdprlog"] = "گزارش حریم خصوصی (GDPR)",
                    ["admin.configuration.settings.gdpr"] = "تنظیمات حریم خصوصی (GDPR)",
                    ["enums.domain.entities.logging.enums.loglevel.debug"] = "دیباگ",
                    ["enums.domain.entities.logging.enums.loglevel.information"] = "اطلاع‌رسانی",
                    ["enums.domain.entities.logging.enums.loglevel.warning"] = "هشدار",
                    ["enums.domain.entities.logging.enums.loglevel.error"] = "خطا",
                    ["enums.domain.entities.logging.enums.loglevel.fatal"] = "خطای بحرانی"
                };

                var existing = (await lsrRepo.GetAllAsync(q => q.Where(r => r.LanguageId == persianLangId))).ToList();
                var byKey = new Dictionary<string, LocaleStringResource>(StringComparer.OrdinalIgnoreCase);
                foreach (var r in existing)
                {
                    if (!string.IsNullOrWhiteSpace(r.ResourceName) && !byKey.ContainsKey(r.ResourceName))
                        byKey[r.ResourceName] = r;
                }

                var changed = false;
                foreach (var (key, targetVal) in bundleResources)
                {
                    if (!byKey.TryGetValue(key, out var rec))
                    {
                        await lsrRepo.InsertAsync(new LocaleStringResource
                        {
                            LanguageId = persianLangId,
                            ResourceName = key,
                            ResourceValue = targetVal
                        }, publishEvent: false);
                        changed = true;
                    }
                    else if (!string.Equals((rec.ResourceValue ?? string.Empty).Trim(), targetVal, StringComparison.Ordinal))
                    {
                        rec.ResourceValue = targetVal;
                        await lsrRepo.UpdateAsync(rec, publishEvent: false);
                        changed = true;
                    }
                }

                if (changed && cacheManager != null)
                {
                    await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);
                    await cacheManager.RemoveByPrefixAsync(SiteGeekLocalizationDefaults.LocaleStringResourcesByNamePrefix, persianLangId);
                }
            }

            if (tplRepo != null)
            {
                var templates = (await tplRepo.GetAllAsync(q => q)).ToList();
                var tplChanged = false;
                foreach (var tpl in templates)
                {
                    if (string.Equals(tpl.Name?.Trim(), "Simple product", StringComparison.OrdinalIgnoreCase))
                    {
                        tpl.Name = "قالب محصول ساده";
                        await tplRepo.UpdateAsync(tpl, publishEvent: false);
                        tplChanged = true;
                    }
                    else if (string.Equals(tpl.Name?.Trim(), "Grouped product (with variants)", StringComparison.OrdinalIgnoreCase))
                    {
                        tpl.Name = "قالب محصول گروهی (باندل)";
                        await tplRepo.UpdateAsync(tpl, publishEvent: false);
                        tplChanged = true;
                    }
                }
                if (tplChanged && cacheManager != null)
                    await cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Domain.Entities.Catalog.ProductTemplate>.Prefix);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Bundle localization sync warning: {ex.Message}");
        }
    }
}
