using Newtonsoft.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SharedKernel.Settings.Orders;

/// <summary>
/// Dynamic Seller Information displayed on official DaiTech Invoices
/// (both Customer downloadable invoices and Admin Panel order invoices).
/// Managed in Admin Panel (/Admin/InvoiceSettings) and stored in Setting under "daitech.invoice.seller".
/// </summary>
public class InvoiceSellerConfig
{
    public const string SettingKey = "daitech.invoice.seller";

    [JsonProperty("sellerName"), JsonPropertyName("sellerName")]
    public string SellerName { get; set; } = "فروشگاه تخصصی دای‌تک (DaiTech)";

    [JsonProperty("nationalId"), JsonPropertyName("nationalId")]
    public string NationalId { get; set; } = "14009876543";

    [JsonProperty("economicCode"), JsonPropertyName("economicCode")]
    public string EconomicCode { get; set; } = "411654321987";

    [JsonProperty("registrationNumber"), JsonPropertyName("registrationNumber")]
    public string RegistrationNumber { get; set; } = "584120";

    [JsonProperty("province"), JsonPropertyName("province")]
    public string Province { get; set; } = "تهران";

    [JsonProperty("city"), JsonPropertyName("city")]
    public string City { get; set; } = "تهران";

    [JsonProperty("postalCode"), JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = "1511943111";

    [JsonProperty("address"), JsonPropertyName("address")]
    public string Address { get; set; } = "تهران، خیابان ولیعصر، بالاتر از میدان ونک، پلاک ۲۵۴۰، واحد ۴";

    [JsonProperty("phone"), JsonPropertyName("phone")]
    public string Phone { get; set; } = "021-91314014";

    [JsonProperty("website"), JsonPropertyName("website")]
    public string Website { get; set; } = "daitech.ir";

    [JsonProperty("invoiceTitle"), JsonPropertyName("invoiceTitle")]
    public string InvoiceTitle { get; set; } = "صورتحساب فروش کالا";

    [JsonProperty("watermarkText"), JsonPropertyName("watermarkText")]
    public string WatermarkText { get; set; } = "دای‌تک";

    [JsonProperty("signatureTitle"), JsonPropertyName("signatureTitle")]
    public string SignatureTitle { get; set; } = "فروشگاه تخصصی دای‌تک";

    [JsonProperty("footerNote"), JsonPropertyName("footerNote")]
    public string FooterNote { get; set; } = string.Empty;

    [JsonProperty("stampPictureId"), JsonPropertyName("stampPictureId")]
    public int? StampPictureId { get; set; }

    [JsonProperty("stampImageUrl"), JsonPropertyName("stampImageUrl")]
    public string StampImageUrl { get; set; } = string.Empty;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static InvoiceSellerConfig CreateDefault() => new();

    public static InvoiceSellerConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var cfg = System.Text.Json.JsonSerializer.Deserialize<InvoiceSellerConfig>(json, JsonOptions);
            return Sanitize(cfg ?? CreateDefault());
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static InvoiceSellerConfig Sanitize(InvoiceSellerConfig? cfg)
    {
        var def = CreateDefault();
        if (cfg == null) return def;

        return new InvoiceSellerConfig
        {
            SellerName = string.IsNullOrWhiteSpace(cfg.SellerName) ? def.SellerName : cfg.SellerName.Trim(),
            NationalId = (cfg.NationalId ?? string.Empty).Trim(),
            EconomicCode = (cfg.EconomicCode ?? string.Empty).Trim(),
            RegistrationNumber = (cfg.RegistrationNumber ?? string.Empty).Trim(),
            Province = string.IsNullOrWhiteSpace(cfg.Province) ? def.Province : cfg.Province.Trim(),
            City = string.IsNullOrWhiteSpace(cfg.City) ? def.City : cfg.City.Trim(),
            PostalCode = (cfg.PostalCode ?? string.Empty).Trim(),
            Address = string.IsNullOrWhiteSpace(cfg.Address) ? def.Address : cfg.Address.Trim(),
            Phone = string.IsNullOrWhiteSpace(cfg.Phone) ? def.Phone : cfg.Phone.Trim(),
            Website = (cfg.Website ?? string.Empty).Trim(),
            InvoiceTitle = string.IsNullOrWhiteSpace(cfg.InvoiceTitle) ? def.InvoiceTitle : cfg.InvoiceTitle.Trim(),
            WatermarkText = string.IsNullOrWhiteSpace(cfg.WatermarkText) ? def.WatermarkText : cfg.WatermarkText.Trim(),
            SignatureTitle = string.IsNullOrWhiteSpace(cfg.SignatureTitle) ? def.SignatureTitle : cfg.SignatureTitle.Trim(),
            FooterNote = (cfg.FooterNote ?? string.Empty).Trim(),
            StampPictureId = cfg.StampPictureId,
            StampImageUrl = (cfg.StampImageUrl ?? string.Empty).Trim()
        };
    }

    public string Serialize() => System.Text.Json.JsonSerializer.Serialize(Sanitize(this), JsonOptions);
}
