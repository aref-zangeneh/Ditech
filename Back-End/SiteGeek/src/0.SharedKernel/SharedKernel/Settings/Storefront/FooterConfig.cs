#nullable enable
using Newtonsoft.Json;
using System.Text.Json;
using STJ = System.Text.Json.Serialization;

namespace SharedKernel.Settings.Storefront;

/// <summary>
/// Dynamic Footer Configuration managed in Admin Panel (/Admin/FooterSettings)
/// and persisted in Setting under "daitech.footer.config".
/// Allows Admin to add/edit/reorder/remove footer sections (columns), texts, links,
/// top service highlights, support contact info, badges, and copyright lines.
/// </summary>
public sealed class FooterConfig
{
    public const string SettingKey = "daitech.footer.config";

    [JsonProperty("storeName"), STJ.JsonPropertyName("storeName")]
    public string StoreName { get; set; } = "دای‌تک";

    [JsonProperty("aboutDescription"), STJ.JsonPropertyName("aboutDescription")]
    public string AboutDescription { get; set; } =
        "فروشگاه تخصصی دای‌تک ارائه‌دهنده جدیدترین ویدئو پروژکتورهای خانگی، اداری، آموزشی و سالنی، پرده نمایش و لوازم جانبی اورجینال با تضمین کیفیت و اصالت کالا است. هدف ما ایجاد تجربه‌ای مطمئن، آسان و لذت‌بخش برای مشتریان عزیز است.";

    [JsonProperty("supportLabel"), STJ.JsonPropertyName("supportLabel")]
    public string SupportLabel { get; set; } = "پشتیبانی و مشاوره خرید";

    [JsonProperty("supportPhone"), STJ.JsonPropertyName("supportPhone")]
    public string SupportPhone { get; set; } = "021-91314014";

    [JsonProperty("socialHeading"), STJ.JsonPropertyName("socialHeading")]
    public string SocialHeading { get; set; } = "دای‌تک در شبکه‌های اجتماعی";

    [JsonProperty("copyrightLine1"), STJ.JsonPropertyName("copyrightLine1")]
    public string CopyrightLine1 { get; set; } =
        "تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد";

    [JsonProperty("copyrightLine2"), STJ.JsonPropertyName("copyrightLine2")]
    public string CopyrightLine2 { get; set; } = "دای‌تک ۱۴۰۳ - ۱۴۰۵";

    [JsonProperty("showEnamad"), STJ.JsonPropertyName("showEnamad")]
    public bool ShowEnamad { get; set; } = true;

    [JsonProperty("enamadHref"), STJ.JsonPropertyName("enamadHref")]
    public string EnamadHref { get; set; } = string.Empty;

    [JsonProperty("showSamandehi"), STJ.JsonPropertyName("showSamandehi")]
    public bool ShowSamandehi { get; set; } = true;

    [JsonProperty("samandehiHref"), STJ.JsonPropertyName("samandehiHref")]
    public string SamandehiHref { get; set; } = string.Empty;

    [JsonProperty("features"), STJ.JsonPropertyName("features")]
    public List<FooterFeatureItem> Features { get; set; } = new();

    [JsonProperty("sections"), STJ.JsonPropertyName("sections")]
    public List<FooterSectionConfig> Sections { get; set; } = new();

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static FooterConfig CreateDefault() => new()
    {
        Features = new List<FooterFeatureItem>
        {
            new()
            {
                Id = "feat-faq",
                Key = "faq",
                Title = "درمورد ثبت سفارش سوالی داری؟",
                Subtitle = "اینجا جوابتو پیدا کن!",
                Href = "/page/Faq",
                HasChevron = true,
                IsActive = true,
                DisplayOrder = 1
            },
            new()
            {
                Id = "feat-support",
                Key = "support",
                Title = "پشتیبانی ۷ روزه ۲۴ ساعته",
                Subtitle = "۰۲۱-۹۱۳۱۴۰۱۴",
                Href = "tel:02191314014",
                HasChevron = false,
                IsActive = true,
                DisplayOrder = 2
            },
            new()
            {
                Id = "feat-shipping",
                Key = "shipping",
                Title = "ارسال و تحویل سریع",
                Subtitle = "زیاد منتظر نمی‌مونی!",
                Href = "/page/ShippingInfo",
                HasChevron = false,
                IsActive = true,
                DisplayOrder = 3
            },
            new()
            {
                Id = "feat-authenticity",
                Key = "authenticity",
                Title = "تضمین اصالت محصولات",
                Subtitle = "با خیال راحت خرید کن!",
                Href = "/aboutUs",
                HasChevron = false,
                IsActive = true,
                DisplayOrder = 4
            }
        },
        Sections = new List<FooterSectionConfig>
        {
            new()
            {
                Id = "sec-daitech",
                Title = "دای‌تک",
                Description = string.Empty,
                IsActive = true,
                DisplayOrder = 1,
                Links = new List<FooterLinkItem>
                {
                    new() { Id = "lnk-about", Title = "درباره ما", Href = "/aboutUs", IsActive = true, DisplayOrder = 1 },
                    new() { Id = "lnk-contact", Title = "تماس با ما", Href = "/contact", IsActive = true, DisplayOrder = 2 },
                    new() { Id = "lnk-rules", Title = "قوانین و مقررات", Href = "/rules", IsActive = true, DisplayOrder = 3 },
                    new() { Id = "lnk-faq", Title = "سوالات متداول", Href = "/page/Faq", IsActive = true, DisplayOrder = 4 },
                    new() { Id = "lnk-blog", Title = "بلاگ دای‌تک", Href = "/blog", IsActive = true, DisplayOrder = 5 }
                }
            },
            new()
            {
                Id = "sec-quick",
                Title = "دسترسی سریع",
                Description = string.Empty,
                IsActive = true,
                DisplayOrder = 2,
                Links = new List<FooterLinkItem>
                {
                    new() { Id = "lnk-track", Title = "رهگیری سفارش", Href = "/profile?tab=orders", IsActive = true, DisplayOrder = 1 },
                    new() { Id = "lnk-corp", Title = "خرید سازمانی", Href = "/corporate-sales", IsActive = true, DisplayOrder = 2 },
                    new() { Id = "lnk-req", Title = "درخواست محصول", Href = "/product-request", IsActive = true, DisplayOrder = 3 },
                    new() { Id = "lnk-setup", Title = "تنظیمات دستگاه", Href = "/page/DeviceSetup", IsActive = true, DisplayOrder = 4 },
                    new() { Id = "lnk-ship", Title = "فروش و ارسال کالا", Href = "/page/ShippingInfo", IsActive = true, DisplayOrder = 5 }
                }
            }
        }
    };

    public static FooterConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var cfg = System.Text.Json.JsonSerializer.Deserialize<FooterConfig>(json, JsonOptions);
            return Sanitize(cfg ?? CreateDefault());
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static FooterConfig Sanitize(FooterConfig? cfg)
    {
        var def = CreateDefault();
        if (cfg == null) return def;

        var sanitizedFeatures = (cfg.Features ?? new List<FooterFeatureItem>())
            .Where(f => f != null && !string.IsNullOrWhiteSpace(f.Title))
            .Select((f, idx) => new FooterFeatureItem
            {
                Id = string.IsNullOrWhiteSpace(f.Id) ? $"feat-{idx + 1}" : f.Id.Trim(),
                Key = NormalizeFeatureKey(f.Key),
                Title = f.Title.Trim(),
                Subtitle = (f.Subtitle ?? string.Empty).Trim(),
                Href = SanitizeHref(f.Href, "/"),
                HasChevron = f.HasChevron,
                IsActive = f.IsActive,
                DisplayOrder = f.DisplayOrder > 0 ? f.DisplayOrder : idx + 1
            })
            .OrderBy(f => f.DisplayOrder)
            .ToList();

        if (sanitizedFeatures.Count == 0)
            sanitizedFeatures = def.Features;

        var sanitizedSections = (cfg.Sections ?? new List<FooterSectionConfig>())
            .Where(s => s != null && !string.IsNullOrWhiteSpace(s.Title))
            .Select((s, sIdx) => new FooterSectionConfig
            {
                Id = string.IsNullOrWhiteSpace(s.Id) ? $"sec-{sIdx + 1}" : s.Id.Trim(),
                Title = s.Title.Trim(),
                Description = (s.Description ?? string.Empty).Trim(),
                IsActive = s.IsActive,
                DisplayOrder = s.DisplayOrder > 0 ? s.DisplayOrder : sIdx + 1,
                Links = (s.Links ?? new List<FooterLinkItem>())
                    .Where(l => l != null && !string.IsNullOrWhiteSpace(l.Title))
                    .Select((l, lIdx) => new FooterLinkItem
                    {
                        Id = string.IsNullOrWhiteSpace(l.Id) ? $"lnk-{sIdx + 1}-{lIdx + 1}" : l.Id.Trim(),
                        Title = l.Title.Trim(),
                        Href = SanitizeHref(l.Href, "#"),
                        OpenInNewTab = l.OpenInNewTab,
                        IsActive = l.IsActive,
                        DisplayOrder = l.DisplayOrder > 0 ? l.DisplayOrder : lIdx + 1
                    })
                    .OrderBy(l => l.DisplayOrder)
                    .ToList()
            })
            .OrderBy(s => s.DisplayOrder)
            .ToList();

        if (sanitizedSections.Count == 0)
            sanitizedSections = def.Sections;

        return new FooterConfig
        {
            StoreName = string.IsNullOrWhiteSpace(cfg.StoreName) ? def.StoreName : cfg.StoreName.Trim(),
            AboutDescription = string.IsNullOrWhiteSpace(cfg.AboutDescription) ? def.AboutDescription : cfg.AboutDescription.Trim(),
            SupportLabel = string.IsNullOrWhiteSpace(cfg.SupportLabel) ? def.SupportLabel : cfg.SupportLabel.Trim(),
            SupportPhone = string.IsNullOrWhiteSpace(cfg.SupportPhone) ? def.SupportPhone : cfg.SupportPhone.Trim(),
            SocialHeading = string.IsNullOrWhiteSpace(cfg.SocialHeading) ? def.SocialHeading : cfg.SocialHeading.Trim(),
            CopyrightLine1 = string.IsNullOrWhiteSpace(cfg.CopyrightLine1) ? def.CopyrightLine1 : cfg.CopyrightLine1.Trim(),
            CopyrightLine2 = (cfg.CopyrightLine2 ?? string.Empty).Trim(),
            ShowEnamad = cfg.ShowEnamad,
            EnamadHref = SanitizeOptionalHref(cfg.EnamadHref),
            ShowSamandehi = cfg.ShowSamandehi,
            SamandehiHref = SanitizeOptionalHref(cfg.SamandehiHref),
            Features = sanitizedFeatures,
            Sections = sanitizedSections
        };
    }

    public string Serialize() => System.Text.Json.JsonSerializer.Serialize(Sanitize(this), JsonOptions);

    private static string NormalizeFeatureKey(string? key)
    {
        var k = (key ?? string.Empty).Trim().ToLowerInvariant();
        return k is "faq" or "support" or "shipping" or "authenticity" ? k : "faq";
    }

    private static string SanitizeHref(string? href, string fallback)
    {
        var raw = (href ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(raw)) return fallback;
        if (raw.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            raw.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return fallback;
        return raw;
    }

    private static string SanitizeOptionalHref(string? href)
    {
        var raw = (href ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        if (raw.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            raw.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return string.Empty;
        return raw;
    }
}

public sealed class FooterFeatureItem
{
    [JsonProperty("id"), STJ.JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("key"), STJ.JsonPropertyName("key")]
    public string Key { get; set; } = "faq";

    [JsonProperty("title"), STJ.JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("subtitle"), STJ.JsonPropertyName("subtitle")]
    public string Subtitle { get; set; } = string.Empty;

    [JsonProperty("href"), STJ.JsonPropertyName("href")]
    public string Href { get; set; } = "/";

    [JsonProperty("hasChevron"), STJ.JsonPropertyName("hasChevron")]
    public bool HasChevron { get; set; }

    [JsonProperty("isActive"), STJ.JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;

    [JsonProperty("displayOrder"), STJ.JsonPropertyName("displayOrder")]
    public int DisplayOrder { get; set; } = 1;
}

public sealed class FooterSectionConfig
{
    [JsonProperty("id"), STJ.JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("title"), STJ.JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description"), STJ.JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("isActive"), STJ.JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;

    [JsonProperty("displayOrder"), STJ.JsonPropertyName("displayOrder")]
    public int DisplayOrder { get; set; } = 1;

    [JsonProperty("links"), STJ.JsonPropertyName("links")]
    public List<FooterLinkItem> Links { get; set; } = new();
}

public sealed class FooterLinkItem
{
    [JsonProperty("id"), STJ.JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("title"), STJ.JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("href"), STJ.JsonPropertyName("href")]
    public string Href { get; set; } = "/";

    [JsonProperty("openInNewTab"), STJ.JsonPropertyName("openInNewTab")]
    public bool OpenInNewTab { get; set; }

    [JsonProperty("isActive"), STJ.JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;

    [JsonProperty("displayOrder"), STJ.JsonPropertyName("displayOrder")]
    public int DisplayOrder { get; set; } = 1;
}
