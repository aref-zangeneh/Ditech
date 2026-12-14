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
}
