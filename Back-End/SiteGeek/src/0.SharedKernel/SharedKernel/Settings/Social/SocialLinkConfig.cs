using System.Text.Json;

namespace SharedKernel.Settings.Social;

/// <summary>
/// Dynamic social network link configuration shared between Admin Panel and Storefront API.
/// Stored as JSON in the Setting table under key "daitech.social.links".
/// </summary>
public class SocialLinkConfig
{
    public const string SettingKey = "daitech.social.links";

    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// instagram | telegram | whatsapp | twitter | youtube | linkedin | aparat | facebook | email | custom
    /// </summary>
    public string Platform { get; set; } = "instagram";

    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public bool ShowInFooter { get; set; } = true;
    public bool ShowInLogin { get; set; } = true;
    public int DisplayOrder { get; set; } = 0;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static List<SocialLinkConfig> CreateDefaults() => new()
    {
        new SocialLinkConfig
        {
            Id = "instagram",
            Platform = "instagram",
            Title = "اینستاگرام دای‌تک",
            Url = "https://instagram.com/daitech.ir",
            Handle = "@daitech.ir",
            IsActive = true,
            ShowInFooter = true,
            ShowInLogin = true,
            DisplayOrder = 1
        },
        new SocialLinkConfig
        {
            Id = "telegram",
            Platform = "telegram",
            Title = "تلگرام دای‌تک",
            Url = "https://t.me/daitech_ir",
            Handle = "@daitech_ir",
            IsActive = true,
            ShowInFooter = true,
            ShowInLogin = true,
            DisplayOrder = 2
        },
        new SocialLinkConfig
        {
            Id = "whatsapp",
            Platform = "whatsapp",
            Title = "واتساپ دای‌تک",
            Url = "https://wa.me/982191314014",
            Handle = "021-91314014",
            IsActive = true,
            ShowInFooter = true,
            ShowInLogin = true,
            DisplayOrder = 3
        },
        new SocialLinkConfig
        {
            Id = "twitter",
            Platform = "twitter",
            Title = "توییتر دای‌تک",
            Url = "https://x.com/daitech_ir",
            Handle = "@daitech_ir",
            IsActive = true,
            ShowInFooter = true,
            ShowInLogin = true,
            DisplayOrder = 4
        },
        new SocialLinkConfig
        {
            Id = "youtube",
            Platform = "youtube",
            Title = "یوتیوب دای‌تک",
            Url = "https://youtube.com/@daitech",
            Handle = "@daitech",
            IsActive = true,
            ShowInFooter = true,
            ShowInLogin = true,
            DisplayOrder = 5
        }
    };

    public static bool IsBoilerplateUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        var lower = value.Trim().ToLowerInvariant();
        return lower.Contains("sitegeek") || lower.Contains("yourstore");
    }

    public static List<SocialLinkConfig> DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefaults();

        try
        {
            var list = JsonSerializer.Deserialize<List<SocialLinkConfig>>(json, JsonOptions);
            return list != null ? list : CreateDefaults();
        }
        catch
        {
            return CreateDefaults();
        }
    }

    public static string Serialize(List<SocialLinkConfig> items)
        => JsonSerializer.Serialize(items, JsonOptions);
}
