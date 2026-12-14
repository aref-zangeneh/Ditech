using System.Text.Json;
using System.Text.Json.Serialization;

namespace SharedKernel.Settings.Payment;

/// <summary>
/// Dynamic payment method / online IPG / BNPL installment gateway configuration
/// shared between Admin Panel and Storefront API.
/// Stored as JSON in the Setting table under key "daitech.payment.methods".
/// </summary>
public class PaymentMethodConfig
{
    public const string SettingKey = "daitech.payment.methods";

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("systemName")]
    public string SystemName { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// online_gateway | wallet | installment | offline
    /// </summary>
    [JsonPropertyName("category")]
    public string Category { get; set; } = "online_gateway";

    /// <summary>
    /// Online IPGs: sandbox | behpardakht | saman | zarinpal | parsian | pasargad | idpay | sadad | custom
    /// BNPL Installment: snapppay | digipay | torobpay | tara | azkivam | bnpl_custom
    /// Other: wallet | cod | bank_transfer
    /// </summary>
    [JsonPropertyName("providerType")]
    public string ProviderType { get; set; } = "sandbox";

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;

    [JsonPropertyName("isSandbox")]
    public bool IsSandbox { get; set; } = false;

    [JsonPropertyName("isDefault")]
    public bool IsDefault { get; set; } = false;

    [JsonPropertyName("displayOrder")]
    public int DisplayOrder { get; set; } = 0;

    [JsonPropertyName("additionalFee")]
    public decimal AdditionalFee { get; set; } = 0m;

    [JsonPropertyName("commissionPercent")]
    public decimal CommissionPercent { get; set; } = 0m;

    [JsonPropertyName("minOrderAmount")]
    public decimal? MinOrderAmount { get; set; }

    [JsonPropertyName("maxOrderAmount")]
    public decimal? MaxOrderAmount { get; set; }

    // Gateway Credentials (Online IPGs & BNPL OAuth2 providers: SnappPay, DigiPay, TorobPay)
    [JsonPropertyName("merchantId")]
    public string MerchantId { get; set; } = string.Empty;

    [JsonPropertyName("terminalId")]
    public string TerminalId { get; set; } = string.Empty;

    [JsonPropertyName("apiKey")]
    public string ApiKey { get; set; } = string.Empty;

    [JsonPropertyName("clientId")]
    public string ClientId { get; set; } = string.Empty;

    [JsonPropertyName("clientSecret")]
    public string ClientSecret { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("baseUrl")]
    public string BaseUrl { get; set; } = string.Empty;

    [JsonPropertyName("callbackUrl")]
    public string CallbackUrl { get; set; } = "/payment/callback";

    // Branding / Custom Logo
    [JsonPropertyName("iconKey")]
    public string IconKey { get; set; } = "bank";

    [JsonPropertyName("logoUrl")]
    public string LogoUrl { get; set; } = string.Empty;

    [JsonPropertyName("logoPictureId")]
    public int? LogoPictureId { get; set; }

    // BNPL / Installment Specific Configuration
    [JsonPropertyName("installmentCount")]
    public int InstallmentCount { get; set; } = 1;

    [JsonPropertyName("installmentSubtitle")]
    public string InstallmentSubtitle { get; set; } = string.Empty;

    /// <summary>
    /// bnpl | credit | postpaid | ipg (DigiPay uses type=5 BNPL, type=13 Credit, type=11 IPG)
    /// </summary>
    [JsonPropertyName("bnplPurchaseType")]
    public string BnplPurchaseType { get; set; } = "bnpl";

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public bool HasConfiguredCredentials()
    {
        return !string.IsNullOrWhiteSpace(MerchantId)
            || !string.IsNullOrWhiteSpace(TerminalId)
            || !string.IsNullOrWhiteSpace(ClientId)
            || !string.IsNullOrWhiteSpace(ApiKey)
            || !string.IsNullOrWhiteSpace(Username);
    }

    public string ResolveEffectiveLogoUrl()
    {
        if (!string.IsNullOrWhiteSpace(LogoUrl))
            return LogoUrl.Trim();
        if (LogoPictureId.HasValue && LogoPictureId.Value > 0)
            return $"/api/pictures/{LogoPictureId.Value}";
        return ResolveBuiltInLogo(ProviderType, IconKey);
    }

    public static string ResolveBuiltInLogo(string? providerType, string? iconKey)
    {
        var key = $"{providerType} {iconKey}".ToLowerInvariant();
        if (key.Contains("behpardakht") || key.Contains("mellat"))
            return "/images/checkout/behpardakht-mellat.png";
        if (key.Contains("saman"))
            return "/images/checkout/saman-kish.png";
        if (key.Contains("snapppay") || key.Contains("snapp"))
            return "/images/checkout/snapppay.png";
        if (key.Contains("digipay") || key.Contains("digi"))
            return "/images/checkout/digipay.svg";
        if (key.Contains("torobpay") || key.Contains("torob"))
            return "/images/checkout/torobpay.svg";
        if (key.Contains("wallet"))
            return "/images/checkout/wallet.svg";
        return string.Empty;
    }

    public static string GetCategoryLabel(string? category) => (category ?? string.Empty).ToLowerInvariant() switch
    {
        "online_gateway" => "پرداخت آنلاین (درگاه بانکی)",
        "installment" => "پرداخت اقساطی (BNPL)",
        "wallet" => "پرداخت از کیف پول دای‌تک",
        "offline" => "پرداخت در محل / کارت به کارت",
        _ => "پرداخت آنلاین"
    };

    public static string GetDefaultBaseUrl(string? providerType) => (providerType ?? string.Empty).ToLowerInvariant() switch
    {
        "snapppay" => "https://api.snapppay.ir",
        "digipay" => "https://gateway.mydigipay.com",
        "torobpay" => "https://api.torobpay.com",
        "zarinpal" => "https://payment.zarinpal.com",
        "behpardakht" => "https://bpm.shaparak.ir",
        "saman" => "https://sep.shaparak.ir",
        "idpay" => "https://api.idpay.ir",
        _ => string.Empty
    };

    public static List<PaymentMethodConfig> CreateDefaults() => new()
    {
        new PaymentMethodConfig
        {
            Id = "sandbox",
            SystemName = "Payments.Sandbox",
            Title = "درگاه بانکی تست (سندباکس)",
            Description = "شبیه‌ساز درگاه شاپرک برای تست کامل فرآیند خرید آنلاین و صدور شماره تراکنش (قابل غیرفعال‌سازی از پنل ادمین)",
            Category = "online_gateway",
            ProviderType = "sandbox",
            IsActive = true,
            IsSandbox = true,
            IsDefault = true,
            DisplayOrder = 1,
            AdditionalFee = 0,
            MerchantId = "SANDBOX-DAITECH-001",
            CallbackUrl = "/payment/sandbox",
            IconKey = "sandbox",
            InstallmentCount = 1
        },
        new PaymentMethodConfig
        {
            Id = "behpardakht",
            SystemName = "Payments.BehpardakhtMellat",
            Title = "به‌پرداخت ملت",
            Description = "پرداخت آنلاین با کلیه کارت‌های عضو شبکه شتاب از طریق درگاه بانک ملت",
            Category = "online_gateway",
            ProviderType = "behpardakht",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 2,
            AdditionalFee = 0,
            BaseUrl = "https://bpm.shaparak.ir",
            CallbackUrl = "/payment/callback/behpardakht",
            IconKey = "mellat",
            LogoUrl = "/images/checkout/behpardakht-mellat.png",
            InstallmentCount = 1
        },
        new PaymentMethodConfig
        {
            Id = "saman",
            SystemName = "Payments.SamanKish",
            Title = "سامان کیش",
            Description = "پرداخت آنلاین ایمن با کلیه کارت‌های عضو شتاب از طریق درگاه بانک سامان",
            Category = "online_gateway",
            ProviderType = "saman",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 3,
            AdditionalFee = 0,
            BaseUrl = "https://sep.shaparak.ir",
            CallbackUrl = "/payment/callback/saman",
            IconKey = "saman",
            LogoUrl = "/images/checkout/saman-kish.png",
            InstallmentCount = 1
        },
        new PaymentMethodConfig
        {
            Id = "zarinpal",
            SystemName = "Payments.ZarinPal",
            Title = "درگاه زرین‌پال",
            Description = "پرداخت آنلاین از طریق درگاه زرین‌پال (پس از وارد کردن MerchantId فعال کنید)",
            Category = "online_gateway",
            ProviderType = "zarinpal",
            IsActive = false,
            IsSandbox = true,
            IsDefault = false,
            DisplayOrder = 4,
            AdditionalFee = 0,
            BaseUrl = "https://payment.zarinpal.com",
            CallbackUrl = "/payment/callback/zarinpal",
            IconKey = "zarinpal",
            InstallmentCount = 1
        },
        new PaymentMethodConfig
        {
            Id = "wallet",
            SystemName = "Payments.Wallet",
            Title = "کیف پول دای‌تک",
            Description = "پرداخت آنی با استفاده از موجودی کیف پول حساب کاربری دای‌تک",
            Category = "wallet",
            ProviderType = "wallet",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 5,
            AdditionalFee = 0,
            IconKey = "wallet",
            LogoUrl = "/images/checkout/wallet.svg",
            InstallmentCount = 1
        },
        new PaymentMethodConfig
        {
            Id = "snapppay",
            SystemName = "Payments.SnappPay",
            Title = "اسنپ‌پی (SnappPay)",
            Description = "خرید اقساطی در ۴ قسط ماهانه بدون سود، کارمزد و ضامن با سرویس اعتباری اسنپ‌پی",
            Category = "installment",
            ProviderType = "snapppay",
            IsActive = true,
            IsSandbox = true,
            IsDefault = false,
            DisplayOrder = 6,
            AdditionalFee = 0,
            MinOrderAmount = 100000m,
            MaxOrderAmount = 1000000000m,
            BaseUrl = "https://api.snapppay.ir",
            CallbackUrl = "/payment/callback/snapppay",
            IconKey = "snapppay",
            LogoUrl = "/images/checkout/snapppay.png",
            InstallmentCount = 4,
            InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه بدون پیش‌پرداخت و سود",
            BnplPurchaseType = "bnpl"
        },
        new PaymentMethodConfig
        {
            Id = "digipay",
            SystemName = "Payments.DigiPay",
            Title = "دیجی‌پی (DigiPay)",
            Description = "خرید اعتباری و اقساطی ۴ ماهه بدون چک و ضامن از طریق درگاه دیجی‌پی",
            Category = "installment",
            ProviderType = "digipay",
            IsActive = true,
            IsSandbox = true,
            IsDefault = false,
            DisplayOrder = 7,
            AdditionalFee = 0,
            MinOrderAmount = 100000m,
            MaxOrderAmount = 1000000000m,
            BaseUrl = "https://gateway.mydigipay.com",
            CallbackUrl = "/payment/callback/digipay",
            IconKey = "digipay",
            LogoUrl = "/images/checkout/digipay.svg",
            InstallmentCount = 4,
            InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه با اعتبار دیجی‌پی",
            BnplPurchaseType = "bnpl"
        },
        new PaymentMethodConfig
        {
            Id = "torobpay",
            SystemName = "Payments.TorobPay",
            Title = "ترب‌پی (TorobPay)",
            Description = "خرید اقساطی ۴ قسطه سریع و آسان از طریق سرویس اعتباری ترب‌پی",
            Category = "installment",
            ProviderType = "torobpay",
            IsActive = true,
            IsSandbox = true,
            IsDefault = false,
            DisplayOrder = 8,
            AdditionalFee = 0,
            MinOrderAmount = 100000m,
            MaxOrderAmount = 1000000000m,
            BaseUrl = "https://api.torobpay.com",
            CallbackUrl = "/payment/callback/torobpay",
            IconKey = "torobpay",
            LogoUrl = "/images/checkout/torobpay.svg",
            InstallmentCount = 4,
            InstallmentSubtitle = "پرداخت در ۴ قسط ماهانه با اعتبار ترب‌پی",
            BnplPurchaseType = "bnpl"
        },
        new PaymentMethodConfig
        {
            Id = "cod",
            SystemName = "Payments.CashOnDelivery",
            Title = "پرداخت در محل",
            Description = "پرداخت نقدی یا با کارتخوان سیار هنگام تحویل سفارش",
            Category = "offline",
            ProviderType = "cod",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 9,
            AdditionalFee = 0,
            IconKey = "cod",
            InstallmentCount = 1
        }
    };

    public static List<PaymentMethodConfig> DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefaults();

        try
        {
            var list = JsonSerializer.Deserialize<List<PaymentMethodConfig>>(json, JsonOptions);
            if (list is { Count: > 0 })
            {
                foreach (var item in list)
                {
                    if (item.InstallmentCount <= 0)
                        item.InstallmentCount = item.Category == "installment" ? 4 : 1;
                    if (string.IsNullOrWhiteSpace(item.LogoUrl) && (!item.LogoPictureId.HasValue || item.LogoPictureId.Value <= 0))
                        item.LogoUrl = ResolveBuiltInLogo(item.ProviderType, item.IconKey);
                    if (string.IsNullOrWhiteSpace(item.BaseUrl))
                        item.BaseUrl = GetDefaultBaseUrl(item.ProviderType);
                }
                return list;
            }
            return CreateDefaults();
        }
        catch
        {
            return CreateDefaults();
        }
    }

    public static string Serialize(List<PaymentMethodConfig> items)
        => JsonSerializer.Serialize(items, JsonOptions);
}
