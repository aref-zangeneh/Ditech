using Newtonsoft.Json;

namespace SharedKernel.Settings.Contact;

public sealed class ContactMessageRecord
{
    public const string KeyGroup = "DaitechContactMessage";
    public const string AttributeKey = "PayloadJson";

    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("trackingCode")]
    public string TrackingCode { get; set; } = string.Empty;

    [JsonProperty("fullName")]
    public string FullName { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("subject")]
    public string Subject { get; set; } = string.Empty;

    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;

    [JsonProperty("customerId")]
    public int? CustomerId { get; set; }

    [JsonProperty("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;

    [JsonProperty("isRead")]
    public bool IsRead { get; set; }

    /// <summary>
    /// "new" | "in_progress" | "answered" | "archived"
    /// </summary>
    [JsonProperty("status")]
    public string Status { get; set; } = "new";

    [JsonProperty("adminNote")]
    public string AdminNote { get; set; } = string.Empty;

    [JsonProperty("createdOnUtc")]
    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    [JsonProperty("updatedOnUtc")]
    public DateTime? UpdatedOnUtc { get; set; }

    public static string Serialize(ContactMessageRecord record)
    {
        return JsonConvert.SerializeObject(record ?? new ContactMessageRecord(), Formatting.None);
    }

    public static ContactMessageRecord? Deserialize(string? json, int attributeId = 0)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var rec = JsonConvert.DeserializeObject<ContactMessageRecord>(json);
            if (rec == null)
                return null;

            if (attributeId > 0)
                rec.Id = attributeId;

            if (string.IsNullOrWhiteSpace(rec.Status))
                rec.Status = "new";

            return rec;
        }
        catch
        {
            return null;
        }
    }
}

public sealed class ContactPageConfig
{
    public const string SettingKey = "daitech.contact.info";

    [JsonProperty("heroTitle")]
    public string HeroTitle { get; set; } = "روشنایی دقیق، تصویر بی‌نقص — ما\nدای‌تک هستیم!";

    [JsonProperty("heroSubtitle")]
    public string HeroSubtitle { get; set; } = "برای دریافت مشاوره تخصصی خرید ویدئو پروژکتور، پیگیری سفارش‌ها یا ارتباط با کارشناسان پشتیبانی، همیشه می‌توانید از راه‌های زیر با تیم دای‌تک در تماس باشید.";

    [JsonProperty("sectionTitle")]
    public string SectionTitle { get; set; } = "تماس با ما";

    [JsonProperty("introText")]
    public string IntroText { get; set; } = "فرقی نمی‌کنه کارشناس فنی باشید یا کاربر خانگی؛ ما باور داریم ارتباط مؤثر، پایه‌ی اعتماد واقعی‌ست. هر پیام شما برای ما ارزشمنده و تلاش می‌کنیم در کوتاه‌ترین زمان ممکن پاسخ‌گو باشیم. اگر به مشاوره تخصصی نیاز دارید، کافی‌ست با ما تماس بگیرید تا بهترین راهکار متناسب با نیازتان را پیشنهاد کنیم.";

    [JsonProperty("officeAddress")]
    public string OfficeAddress { get; set; } = "تهران میدان ولیعصر. بلوار کشاورز. بعد از فلسطین. نبش کبکانیان. پ ۳ ط ۳ واحد ۱۳";

    [JsonProperty("primaryPhone")]
    public string PrimaryPhone { get; set; } = "۰۲۱-۹۱۳۱۴۰۱۴";

    [JsonProperty("secondaryPhone")]
    public string SecondaryPhone { get; set; } = "۰۹۱۹۶۷۸۲۲۵۴";

    [JsonProperty("workingHours")]
    public string WorkingHours { get; set; } = "شنبه تا چهارشنبه، ساعت ۹ تا ۱۷";

    [JsonProperty("email")]
    public string Email { get; set; } = "info@daitech.com";

    [JsonProperty("formTitle")]
    public string FormTitle { get; set; } = "فرم ارسال پیام";

    public static ContactPageConfig CreateDefault() => new();

    public static string Serialize(ContactPageConfig cfg)
    {
        return JsonConvert.SerializeObject(cfg ?? CreateDefault(), Formatting.None);
    }

    public static ContactPageConfig DeserializeOrDefault(string? json)
    {
        var defaults = CreateDefault();
        if (string.IsNullOrWhiteSpace(json))
            return defaults;

        try
        {
            var parsed = JsonConvert.DeserializeObject<ContactPageConfig>(json);
            if (parsed == null)
                return defaults;

            parsed.HeroTitle = string.IsNullOrWhiteSpace(parsed.HeroTitle) ? defaults.HeroTitle : parsed.HeroTitle.Trim();
            parsed.HeroSubtitle = string.IsNullOrWhiteSpace(parsed.HeroSubtitle) ? defaults.HeroSubtitle : parsed.HeroSubtitle.Trim();
            parsed.SectionTitle = string.IsNullOrWhiteSpace(parsed.SectionTitle) ? defaults.SectionTitle : parsed.SectionTitle.Trim();
            parsed.IntroText = string.IsNullOrWhiteSpace(parsed.IntroText) ? defaults.IntroText : parsed.IntroText.Trim();
            parsed.OfficeAddress = string.IsNullOrWhiteSpace(parsed.OfficeAddress) ? defaults.OfficeAddress : parsed.OfficeAddress.Trim();
            parsed.PrimaryPhone = string.IsNullOrWhiteSpace(parsed.PrimaryPhone) ? defaults.PrimaryPhone : parsed.PrimaryPhone.Trim();
            parsed.SecondaryPhone = (parsed.SecondaryPhone ?? string.Empty).Trim();
            parsed.WorkingHours = string.IsNullOrWhiteSpace(parsed.WorkingHours) ? defaults.WorkingHours : parsed.WorkingHours.Trim();
            parsed.Email = string.IsNullOrWhiteSpace(parsed.Email) ? defaults.Email : parsed.Email.Trim();
            parsed.FormTitle = string.IsNullOrWhiteSpace(parsed.FormTitle) ? defaults.FormTitle : parsed.FormTitle.Trim();
            return parsed;
        }
        catch
        {
            return defaults;
        }
    }
}
