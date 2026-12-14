using System.Text.Json;
using System.Text.RegularExpressions;
using Application.Localization.Interfaces;
using Domain.Defaults;
using Domain.Entities.Localization;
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
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DaitechPersianLocalizationSeeder] Non-fatal warning: {ex.Message}");
        }
    }
}
