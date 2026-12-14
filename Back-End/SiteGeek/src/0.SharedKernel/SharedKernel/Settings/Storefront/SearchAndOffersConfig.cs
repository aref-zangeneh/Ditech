using Newtonsoft.Json;

namespace SharedKernel.Settings.Storefront;

/// <summary>
/// Admin-configurable Popular Search terms and Offers Hero Banner overrides.
/// Persisted in SiteGeek Setting table under key "daitech.searchoffers.config".
/// </summary>
public sealed class SearchAndOffersConfig
{
    public const string SettingKey = "daitech.searchoffers.config";

    [JsonProperty("popularSearches", ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<string> PopularSearches { get; set; } = new();

    [JsonProperty("offersBannerTitle")]
    public string OffersBannerTitle { get; set; } = string.Empty;

    [JsonProperty("offersBannerSubtitle")]
    public string OffersBannerSubtitle { get; set; } = string.Empty;

    [JsonProperty("offersBannerEndDateUtc")]
    public DateTime? OffersBannerEndDateUtc { get; set; }

    public static List<string> DefaultPopularSearches() => new()
    {
        "پروژکتور اداری",
        "پروژکتور سالنی",
        "پروژکتور خانگی",
        "پروژکتور آموزشی",
        "اپسون",
        "پاناسونیک",
        "پرده نمایش",
        "برد هوشمند"
    };

    public static SearchAndOffersConfig CreateDefault() => new()
    {
        PopularSearches = DefaultPopularSearches(),
        OffersBannerTitle = string.Empty,
        OffersBannerSubtitle = "پیشنهادهای ویژه دای‌تک با تخفیف محدود و گارانتی معتبر ۲۴ ماهه",
        OffersBannerEndDateUtc = null
    };

    public static SearchAndOffersConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var parsed = JsonConvert.DeserializeObject<SearchAndOffersConfig>(json);
            if (parsed == null)
                return CreateDefault();

            parsed.PopularSearches = (parsed.PopularSearches ?? new List<string>())
                .Select(s => (s ?? string.Empty).Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(16)
                .ToList();

            if (parsed.PopularSearches.Count == 0)
                parsed.PopularSearches = DefaultPopularSearches();

            parsed.OffersBannerTitle = (parsed.OffersBannerTitle ?? string.Empty).Trim();
            parsed.OffersBannerSubtitle = string.IsNullOrWhiteSpace(parsed.OffersBannerSubtitle)
                ? "پیشنهادهای ویژه دای‌تک با تخفیف محدود و گارانتی معتبر ۲۴ ماهه"
                : parsed.OffersBannerSubtitle.Trim();

            return parsed;
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static string Serialize(SearchAndOffersConfig config)
    {
        return JsonConvert.SerializeObject(config ?? CreateDefault(), Formatting.None);
    }
}
