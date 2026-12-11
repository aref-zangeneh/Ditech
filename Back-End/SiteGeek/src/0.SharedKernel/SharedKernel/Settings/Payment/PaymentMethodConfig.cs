using System.Text.Json;

namespace SharedKernel.Settings.Payment;

/// <summary>
/// Dynamic payment method / bank gateway configuration shared between Admin Panel and Storefront API.
/// Stored as JSON in the Setting table under key "daitech.payment.methods".
/// </summary>
public class PaymentMethodConfig
{
    public const string SettingKey = "daitech.payment.methods";

    public string Id { get; set; } = string.Empty;
    public string SystemName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// online_gateway | wallet | installment | offline
    /// </summary>
    public string Category { get; set; } = "online_gateway";

    /// <summary>
    /// sandbox | behpardakht | saman | zarinpal | parsian | pasargad | idpay | wallet | snapppay | cod | bank_transfer | custom
    /// </summary>
    public string ProviderType { get; set; } = "sandbox";

    public bool IsActive { get; set; } = true;
    public bool IsSandbox { get; set; } = false;
    public bool IsDefault { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;

    public decimal AdditionalFee { get; set; } = 0m;
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxOrderAmount { get; set; }

    public string MerchantId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = "/payment/callback";
    public string IconKey { get; set; } = "bank";

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static List<PaymentMethodConfig> CreateDefaults() => new()
    {
        new PaymentMethodConfig
        {
            Id = "sandbox",
            SystemName = "Payments.Sandbox",
            Title = "درگاه بانکی تست (سندباکس)",
            Description = "شبیه‌ساز درگاه شاپرک برای تست کامل فرآیند خرید و صدور شماره تراکنش (قابل غیرفعال‌سازی از پنل ادمین)",
            Category = "online_gateway",
            ProviderType = "sandbox",
            IsActive = true,
            IsSandbox = true,
            IsDefault = true,
            DisplayOrder = 1,
            AdditionalFee = 0,
            MerchantId = "SANDBOX-DAITECH-001",
            CallbackUrl = "/payment/sandbox",
            IconKey = "sandbox"
        },
        new PaymentMethodConfig
        {
            Id = "behpardakht",
            SystemName = "Payments.BehpardakhtMellat",
            Title = "درگاه به‌پرداخت ملت",
            Description = "پرداخت آنلاین با کلیه کارت‌های عضو شبکه شتاب از طریق درگاه بانک ملت",
            Category = "online_gateway",
            ProviderType = "behpardakht",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 2,
            AdditionalFee = 0,
            CallbackUrl = "/payment/callback/behpardakht",
            IconKey = "mellat"
        },
        new PaymentMethodConfig
        {
            Id = "saman",
            SystemName = "Payments.SamanKish",
            Title = "درگاه سامان‌کیش",
            Description = "پرداخت آنلاین ایمن با کلیه کارت‌های عضو شتاب از طریق درگاه بانک سامان",
            Category = "online_gateway",
            ProviderType = "saman",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 3,
            AdditionalFee = 0,
            CallbackUrl = "/payment/callback/saman",
            IconKey = "saman"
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
            CallbackUrl = "/payment/callback/zarinpal",
            IconKey = "zarinpal"
        },
        new PaymentMethodConfig
        {
            Id = "wallet",
            SystemName = "Payments.Wallet",
            Title = "پرداخت از کیف پول",
            Description = "پرداخت آنی با استفاده از موجودی کیف پول حساب کاربری",
            Category = "wallet",
            ProviderType = "wallet",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 5,
            AdditionalFee = 0,
            IconKey = "wallet"
        },
        new PaymentMethodConfig
        {
            Id = "snapppay",
            SystemName = "Payments.SnappPay",
            Title = "پرداخت اعتباری اسنپ‌پی",
            Description = "پرداخت در ۴ قسط بدون سود و کارمزد با سرویس اسنپ‌پی",
            Category = "installment",
            ProviderType = "snapppay",
            IsActive = true,
            IsSandbox = false,
            IsDefault = false,
            DisplayOrder = 6,
            AdditionalFee = 0,
            IconKey = "snapppay"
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
            DisplayOrder = 7,
            AdditionalFee = 0,
            IconKey = "cod"
        }
    };

    public static List<PaymentMethodConfig> DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefaults();

        try
        {
            var list = JsonSerializer.Deserialize<List<PaymentMethodConfig>>(json, JsonOptions);
            return list is { Count: > 0 } ? list : CreateDefaults();
        }
        catch
        {
            return CreateDefaults();
        }
    }

    public static string Serialize(List<PaymentMethodConfig> items)
        => JsonSerializer.Serialize(items, JsonOptions);
}
