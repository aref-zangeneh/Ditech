using Newtonsoft.Json;

namespace SharedKernel.Settings.CorporateSales;

public class CorporateSalesBenefitItem
{
    /// <summary>
    /// Supported icons matching Figma 780:6445: "repair", "hot-price", "payment"
    /// </summary>
    [JsonProperty("icon")]
    public string Icon { get; set; } = "repair";

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("subtitle")]
    public string Subtitle { get; set; } = string.Empty;
}

/// <summary>
/// Dynamic CMS content (textual, explanatory & hero image) for the Corporate Sales page (Figma 780:6445 / 1115:11601).
/// Form submission fields remain fixed by design and schema.
/// Stored in Setting table under key "daitech.corporate_sales.content".
/// </summary>
public class CorporateSalesPageConfig
{
    public const string SettingKey = "daitech.corporate_sales.content";
    public const string DefaultHeroImageUrl = "/images/corporate-sales-hero.jpg";

    private static readonly HashSet<string> AllowedIcons = new(StringComparer.OrdinalIgnoreCase)
    {
        "repair", "hot-price", "payment"
    };

    [JsonProperty("heroTitle")]
    public string HeroTitle { get; set; } = "خرید سازمانی و تجهیز حرفه‌ای سالن‌ها با دای‌تک";

    [JsonProperty("heroDescription")]
    public string HeroDescription { get; set; } =
        "دای‌تک با ارائه مشاوره تخصصی، قیمت‌گذاری همکاری، امکان صدور پیش‌فاکتور و فاکتور رسمی ارزش افزوده، همراه مطمئن پروژه‌های تجهیز سالن‌های کنفرانس، آمفی‌تئاترها و کلاس‌های هوشمند است.";

    /// <summary>
    /// Optional Picture.Id stored in PostgreSQL Picture/PictureBinary tables when uploaded from Admin Panel.
    /// When set (> 0), HeroImageUrl resolves to "/api/pictures/{HeroImagePictureId}".
    /// </summary>
    [JsonProperty("heroImagePictureId")]
    public int? HeroImagePictureId { get; set; }

    [JsonProperty("heroImageUrl")]
    public string HeroImageUrl { get; set; } = DefaultHeroImageUrl;

    [JsonProperty("heroImageAlt")]
    public string HeroImageAlt { get; set; } = "خرید سازمانی و تجهیز سالن‌های کنفرانس با دای‌تک";

    [JsonProperty("consultationLabel")]
    public string ConsultationLabel { get; set; } = "دریافت مشاوره";

    [JsonProperty("consultationPhone")]
    public string ConsultationPhone { get; set; } = "۰۲۱-۹۱۳۱۴۰۱۴";

    [JsonProperty("benefitsTitle")]
    public string BenefitsTitle { get; set; } = "مزایای خرید سازمانی از دای‌تک";

    [JsonProperty("benefits", ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<CorporateSalesBenefitItem> Benefits { get; set; } = new();

    [JsonProperty("introParagraph")]
    public string IntroParagraph { get; set; } =
        "ما در دای‌تک تلاش می‌کنیم فراتر از فروش عمل کنیم؛ از بررسی ابعاد فضا و شرایط نوری گرفته تا پیشنهاد مدل مناسب و نصب تخصصی، تمام مراحل را با دقت و همراهی انجام می‌دهیم. هدف ما این است که بهترین تجربه‌ی نمایش تصویر را برای محیط‌های حرفه‌ای فراهم کنیم، بدون پیچیدگی‌های فنی و هزینه\u200cهای اضافی.";

    [JsonProperty("formTitle")]
    public string FormTitle { get; set; } = "فرم درخواست خرید سازمانی";

    public static List<CorporateSalesBenefitItem> DefaultBenefits() => new()
    {
        new CorporateSalesBenefitItem
        {
            Icon = "repair",
            Title = "نصب تخصصی",
            Subtitle = "نصب و راه‌اندازی کامل"
        },
        new CorporateSalesBenefitItem
        {
            Icon = "hot-price",
            Title = "قیمت ویژه",
            Subtitle = "تخفیف خرید عمده و سازمانی"
        },
        new CorporateSalesBenefitItem
        {
            Icon = "payment",
            Title = "فاکتور رسمی",
            Subtitle = "امکان صدور فاکتور رسمی معتبر"
        }
    };

    public static CorporateSalesPageConfig CreateDefault() => new()
    {
        Benefits = DefaultBenefits()
    };

    public static CorporateSalesPageConfig Sanitize(CorporateSalesPageConfig? input)
    {
        var defaults = CreateDefault();
        if (input == null)
            return defaults;

        var pictureId = input.HeroImagePictureId is > 0 ? input.HeroImagePictureId : null;
        var rawUrl = (input.HeroImageUrl ?? string.Empty).Trim();
        var effectiveUrl = pictureId.HasValue
            ? $"/api/pictures/{pictureId.Value}"
            : (!string.IsNullOrWhiteSpace(rawUrl) ? rawUrl : DefaultHeroImageUrl);

        var cleanedBenefits = new List<CorporateSalesBenefitItem>();
        if (input.Benefits != null)
        {
            foreach (var b in input.Benefits.Take(6))
            {
                var title = (b?.Title ?? string.Empty).Trim();
                var subtitle = (b?.Subtitle ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(subtitle))
                    continue;
                var icon = (b?.Icon ?? string.Empty).Trim().ToLowerInvariant();
                if (!AllowedIcons.Contains(icon))
                    icon = "repair";

                cleanedBenefits.Add(new CorporateSalesBenefitItem
                {
                    Icon = icon,
                    Title = title,
                    Subtitle = subtitle
                });
            }
        }

        if (cleanedBenefits.Count == 0)
            cleanedBenefits = DefaultBenefits();

        return new CorporateSalesPageConfig
        {
            HeroTitle = string.IsNullOrWhiteSpace(input.HeroTitle) ? defaults.HeroTitle : input.HeroTitle.Trim(),
            HeroDescription = string.IsNullOrWhiteSpace(input.HeroDescription) ? defaults.HeroDescription : input.HeroDescription.Trim(),
            HeroImagePictureId = pictureId,
            HeroImageUrl = effectiveUrl,
            HeroImageAlt = string.IsNullOrWhiteSpace(input.HeroImageAlt) ? defaults.HeroImageAlt : input.HeroImageAlt.Trim(),
            ConsultationLabel = string.IsNullOrWhiteSpace(input.ConsultationLabel) ? defaults.ConsultationLabel : input.ConsultationLabel.Trim(),
            ConsultationPhone = string.IsNullOrWhiteSpace(input.ConsultationPhone) ? defaults.ConsultationPhone : input.ConsultationPhone.Trim(),
            BenefitsTitle = string.IsNullOrWhiteSpace(input.BenefitsTitle) ? defaults.BenefitsTitle : input.BenefitsTitle.Trim(),
            Benefits = cleanedBenefits,
            IntroParagraph = string.IsNullOrWhiteSpace(input.IntroParagraph) ? defaults.IntroParagraph : input.IntroParagraph.Trim(),
            FormTitle = string.IsNullOrWhiteSpace(input.FormTitle) ? defaults.FormTitle : input.FormTitle.Trim()
        };
    }

    public static CorporateSalesPageConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var parsed = JsonConvert.DeserializeObject<CorporateSalesPageConfig>(json);
            return Sanitize(parsed);
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static string Serialize(CorporateSalesPageConfig config) =>
        JsonConvert.SerializeObject(Sanitize(config), Formatting.None);
}

/// <summary>
/// Persisted B2B Corporate Sales inquiry capturing ALL 4 fields from Figma 780:6445:
/// 1. OrganizationName (نام سازمان / شرکت)
/// 2. Phone (شماره همراه)
/// 3. ActivityType (نوع فعالیت)
/// 4. Message (متن پیام)
/// Stored as an atomic row in GenericAttribute (KeyGroup = "DaitechCorporateSalesRequest", Key = "PayloadJson").
/// </summary>
public class CorporateSalesRequestRecord
{
    public const string KeyGroup = "DaitechCorporateSalesRequest";
    public const string AttributeKey = "PayloadJson";

    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("trackingCode")]
    public string TrackingCode { get; set; } = string.Empty;

    [JsonProperty("organizationName")]
    public string OrganizationName { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("activityType")]
    public string ActivityType { get; set; } = string.Empty;

    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;

    [JsonProperty("customerId")]
    public int? CustomerId { get; set; }

    [JsonProperty("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;

    [JsonProperty("isRead")]
    public bool IsRead { get; set; }

    /// <summary>
    /// Allowed values: "new", "in_progress", "quoted", "completed", "archived"
    /// </summary>
    [JsonProperty("status")]
    public string Status { get; set; } = "new";

    [JsonProperty("adminNote")]
    public string AdminNote { get; set; } = string.Empty;

    [JsonProperty("createdOnUtc")]
    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    [JsonProperty("updatedOnUtc")]
    public DateTime UpdatedOnUtc { get; set; } = DateTime.UtcNow;

    public static CorporateSalesRequestRecord? Deserialize(string? json, int attributeId)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var record = JsonConvert.DeserializeObject<CorporateSalesRequestRecord>(json);
            if (record == null)
                return null;

            record.Id = attributeId;
            return record;
        }
        catch
        {
            return null;
        }
    }

    public static string Serialize(CorporateSalesRequestRecord record) =>
        JsonConvert.SerializeObject(record, Formatting.None);
}
