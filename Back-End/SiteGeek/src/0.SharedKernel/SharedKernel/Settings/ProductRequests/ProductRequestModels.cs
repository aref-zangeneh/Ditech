using Newtonsoft.Json;

namespace SharedKernel.Settings.ProductRequests;

/// <summary>
/// Dynamic CMS content (textual, explanatory & hero image) for the Missing Product Request page (Figma 1504:8468 / 1504:8963).
/// The 5 submission form fields remain fixed by design and schema.
/// Stored in Setting table under key "daitech.product_request.content".
/// </summary>
public class ProductRequestPageConfig
{
    public const string SettingKey = "daitech.product_request.content";
    public const string DefaultHeroImageUrl = "/images/product-request-hero.jpg";

    [JsonProperty("heroImagePictureId")]
    public int? HeroImagePictureId { get; set; }

    [JsonProperty("heroImageUrl")]
    public string HeroImageUrl { get; set; } = DefaultHeroImageUrl;

    [JsonProperty("heroImageAlt")]
    public string HeroImageAlt { get; set; } = "درخواست تأمین محصول ناموجود در دای‌تک";

    [JsonProperty("heroTitle")]
    public string HeroTitle { get; set; } = "محصول مورد نظرتان را پیدا نکردید؟\nما برایتان تأمین می‌کنیم!";

    [JsonProperty("heroDescription")]
    public string HeroDescription { get; set; } =
        "اگر مدل خاصی از ویدئو پروژکتور، برد هوشمند، پرده نمایش یا لوازم جانبی مد نظرتان است که در حال حاضر در فروشگاه دای‌تک موجود نیست، کافیست مشخصات آن را در فرم زیر ثبت کنید. تیم تأمین و کارشناسان فروش دای‌تک موجودی و قیمت دقیق آن را بررسی کرده و در کوتاه‌ترین زمان با شما تماس می‌گیرند.";

    [JsonProperty("consultationLabel")]
    public string ConsultationLabel { get; set; } = "دریافت مشاوره";

    [JsonProperty("consultationPhone")]
    public string ConsultationPhone { get; set; } = "۰۲۱-۹۱۳۱۴۰۱۴";

    [JsonProperty("formTitle")]
    public string FormTitle { get; set; } = "فرم درخواست محصول";

    public static ProductRequestPageConfig CreateDefault() => new();

    public static ProductRequestPageConfig Sanitize(ProductRequestPageConfig? input)
    {
        var defaults = CreateDefault();
        if (input == null)
            return defaults;

        var pictureId = input.HeroImagePictureId is > 0 ? input.HeroImagePictureId : null;
        var rawUrl = (input.HeroImageUrl ?? string.Empty).Trim();
        var effectiveUrl = pictureId.HasValue
            ? $"/api/pictures/{pictureId.Value}"
            : (!string.IsNullOrWhiteSpace(rawUrl) ? rawUrl : DefaultHeroImageUrl);

        return new ProductRequestPageConfig
        {
            HeroImagePictureId = pictureId,
            HeroImageUrl = effectiveUrl,
            HeroImageAlt = string.IsNullOrWhiteSpace(input.HeroImageAlt) ? defaults.HeroImageAlt : input.HeroImageAlt.Trim(),
            HeroTitle = string.IsNullOrWhiteSpace(input.HeroTitle) ? defaults.HeroTitle : input.HeroTitle.Trim(),
            HeroDescription = string.IsNullOrWhiteSpace(input.HeroDescription) ? defaults.HeroDescription : input.HeroDescription.Trim(),
            ConsultationLabel = string.IsNullOrWhiteSpace(input.ConsultationLabel) ? defaults.ConsultationLabel : input.ConsultationLabel.Trim(),
            ConsultationPhone = string.IsNullOrWhiteSpace(input.ConsultationPhone) ? defaults.ConsultationPhone : input.ConsultationPhone.Trim(),
            FormTitle = string.IsNullOrWhiteSpace(input.FormTitle) ? defaults.FormTitle : input.FormTitle.Trim()
        };
    }

    public static ProductRequestPageConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var parsed = JsonConvert.DeserializeObject<ProductRequestPageConfig>(json);
            return Sanitize(parsed);
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static string Serialize(ProductRequestPageConfig config) =>
        JsonConvert.SerializeObject(Sanitize(config), Formatting.None);
}

/// <summary>
/// Persisted user request for a product not yet available on DaiTech, capturing ALL 5 fields from Figma 1504:8468:
/// 1. ProductName (نام محصول)
/// 2. ProductUrl (لینک محصول در سایت تولید کننده یا سایر فروشگاه‌ها)
/// 3. Phone (شماره تماس)
/// 4. Email (ایمیل)
/// 5. Description (توضیحات)
/// Stored atomically in GenericAttribute (KeyGroup = "DaitechProductRequest", Key = "PayloadJson").
/// </summary>
public class ProductRequestRecord
{
    public const string KeyGroup = "DaitechProductRequest";
    public const string AttributeKey = "PayloadJson";

    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("trackingCode")]
    public string TrackingCode { get; set; } = string.Empty;

    [JsonProperty("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonProperty("productUrl")]
    public string ProductUrl { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("customerId")]
    public int? CustomerId { get; set; }

    [JsonProperty("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;

    [JsonProperty("isRead")]
    public bool IsRead { get; set; }

    /// <summary>
    /// Allowed values: "new", "sourcing", "available", "unavailable", "archived"
    /// </summary>
    [JsonProperty("status")]
    public string Status { get; set; } = "new";

    [JsonProperty("adminNote")]
    public string AdminNote { get; set; } = string.Empty;

    [JsonProperty("createdOnUtc")]
    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    [JsonProperty("updatedOnUtc")]
    public DateTime UpdatedOnUtc { get; set; } = DateTime.UtcNow;

    public static ProductRequestRecord? Deserialize(string? json, int attributeId)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var record = JsonConvert.DeserializeObject<ProductRequestRecord>(json);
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

    public static string Serialize(ProductRequestRecord record) =>
        JsonConvert.SerializeObject(record, Formatting.None);
}
