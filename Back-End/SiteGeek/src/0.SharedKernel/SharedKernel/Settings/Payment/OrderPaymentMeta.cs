using System.Text.Json;
using System.Text.Json.Serialization;

namespace SharedKernel.Settings.Payment;

/// <summary>
/// Structured immutable payment metadata persisted onto each Order via GenericAttribute
/// so Checkout, Sandbox, User Order History/Details, and Admin Panel Order Edit
/// always display exact payment type (Online IPG / BNPL Installment / Wallet / Offline),
/// gateway title, custom logo, installment count &amp; per-installment amount.
/// </summary>
public class OrderPaymentMeta
{
    public const string OrderKeyGroup = "Order";
    public const string GenericAttributeKey = "DaitechOrderPaymentMeta";

    [JsonPropertyName("methodId")]
    public string MethodId { get; set; } = string.Empty;

    [JsonPropertyName("systemName")]
    public string SystemName { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// online_gateway | installment | wallet | offline
    /// </summary>
    [JsonPropertyName("category")]
    public string Category { get; set; } = "online_gateway";

    [JsonPropertyName("categoryLabel")]
    public string CategoryLabel { get; set; } = "پرداخت آنلاین (درگاه بانکی)";

    [JsonPropertyName("providerType")]
    public string ProviderType { get; set; } = string.Empty;

    [JsonPropertyName("logoUrl")]
    public string LogoUrl { get; set; } = string.Empty;

    [JsonPropertyName("isSandbox")]
    public bool IsSandbox { get; set; }

    [JsonPropertyName("installmentCount")]
    public int InstallmentCount { get; set; } = 1;

    [JsonPropertyName("installmentAmount")]
    public decimal InstallmentAmount { get; set; }

    [JsonPropertyName("bnplPurchaseType")]
    public string BnplPurchaseType { get; set; } = string.Empty;

    [JsonPropertyName("gatewayPaymentToken")]
    public string GatewayPaymentToken { get; set; } = string.Empty;

    [JsonPropertyName("settledOnUtc")]
    public DateTime? SettledOnUtc { get; set; }

    public string Serialize() => JsonSerializer.Serialize(this, PaymentMethodConfig.JsonOptions);

    public static OrderPaymentMeta? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        try
        {
            return JsonSerializer.Deserialize<OrderPaymentMeta>(json, PaymentMethodConfig.JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public static OrderPaymentMeta FromConfig(
        PaymentMethodConfig? cfg,
        string fallbackSystemName,
        string fallbackTitle,
        decimal orderTotal,
        string? paymentToken = null)
    {
        var category = cfg?.Category ?? InferCategory(fallbackSystemName);
        var providerType = cfg?.ProviderType ?? InferProvider(fallbackSystemName);
        var isInstallment = string.Equals(category, "installment", StringComparison.OrdinalIgnoreCase);
        var count = isInstallment ? Math.Max(2, cfg?.InstallmentCount ?? 4) : 1;
        var installmentAmt = isInstallment && count > 0
            ? Math.Round(orderTotal / count, 0, MidpointRounding.AwayFromZero)
            : orderTotal;

        return new OrderPaymentMeta
        {
            MethodId = cfg?.Id ?? providerType,
            SystemName = cfg?.SystemName ?? fallbackSystemName,
            Title = cfg?.Title ?? fallbackTitle,
            Category = category,
            CategoryLabel = PaymentMethodConfig.GetCategoryLabel(category),
            ProviderType = providerType,
            LogoUrl = cfg?.ResolveEffectiveLogoUrl() ?? PaymentMethodConfig.ResolveBuiltInLogo(providerType, providerType),
            IsSandbox = cfg?.IsSandbox ?? false,
            InstallmentCount = count,
            InstallmentAmount = installmentAmt,
            BnplPurchaseType = isInstallment ? (cfg?.BnplPurchaseType ?? "bnpl") : string.Empty,
            GatewayPaymentToken = paymentToken ?? string.Empty
        };
    }

    public static string InferCategory(string? systemName)
    {
        var s = (systemName ?? string.Empty).ToLowerInvariant();
        if (s.Contains("snapp") || s.Contains("digipay") || s.Contains("torob") || s.Contains("tara") || s.Contains("azki") || s.Contains("bnpl") || s.Contains("installment"))
            return "installment";
        if (s.Contains("wallet"))
            return "wallet";
        if (s.Contains("cashondelivery") || s.Contains("cod") || s.Contains("banktransfer"))
            return "offline";
        return "online_gateway";
    }

    public static string InferProvider(string? systemName)
    {
        var s = (systemName ?? string.Empty).ToLowerInvariant();
        if (s.Contains("snapp")) return "snapppay";
        if (s.Contains("digipay")) return "digipay";
        if (s.Contains("torob")) return "torobpay";
        if (s.Contains("mellat") || s.Contains("behpardakht")) return "behpardakht";
        if (s.Contains("saman")) return "saman";
        if (s.Contains("zarinpal")) return "zarinpal";
        if (s.Contains("wallet")) return "wallet";
        if (s.Contains("sandbox")) return "sandbox";
        if (s.Contains("cashondelivery") || s.Contains("cod")) return "cod";
        return "custom";
    }
}
