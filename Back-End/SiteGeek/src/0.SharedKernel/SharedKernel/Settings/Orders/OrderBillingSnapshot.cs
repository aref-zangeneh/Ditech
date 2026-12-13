using Newtonsoft.Json;

namespace SharedKernel.Settings.Orders;

/// <summary>
/// Immutable legal &amp; tax Bill-To snapshot frozen onto an Order at placement time.
/// Stored in GenericAttribute (KeyGroup = "Order", Key = "OrderBillingSnapshotJson")
/// so historical orders &amp; official tax invoices remain legally immutable even if the
/// customer later updates their Individual or Legal profile or switches identities.
/// </summary>
public sealed class OrderBillingSnapshot
{
    public const string OrderKeyGroup = "Order";
    public const string GenericAttributeKey = "OrderBillingSnapshotJson";

    public const string CustomerKeyGroup = "Customer";
    public const string BirthDatePersianKey = "BirthDatePersian";
    public const string LegalProvinceKey = "LegalProvince";

    [JsonProperty("buyerType")]
    public string BuyerType { get; set; } = "individual";

    [JsonProperty("legalInvoice")]
    public bool LegalInvoice { get; set; }

    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonProperty("fullName")]
    public string FullName { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("landlinePhone")]
    public string LandlinePhone { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("nationalCode")]
    public string NationalCode { get; set; } = string.Empty;

    [JsonProperty("company")]
    public string Company { get; set; } = string.Empty;

    [JsonProperty("economicCode")]
    public string EconomicCode { get; set; } = string.Empty;

    [JsonProperty("companyNationalId")]
    public string CompanyNationalId { get; set; } = string.Empty;

    [JsonProperty("registrationNumber")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [JsonProperty("province")]
    public string Province { get; set; } = string.Empty;

    [JsonProperty("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("address1")]
    public string Address1 { get; set; } = string.Empty;

    [JsonProperty("address2")]
    public string Address2 { get; set; } = string.Empty;

    [JsonProperty("zipPostalCode")]
    public string ZipPostalCode { get; set; } = string.Empty;

    [JsonProperty("capturedAtUtc")]
    public DateTime CapturedAtUtc { get; set; } = DateTime.UtcNow;

    public string Serialize() => JsonConvert.SerializeObject(this);

    public static OrderBillingSnapshot? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        try
        {
            return JsonConvert.DeserializeObject<OrderBillingSnapshot>(json);
        }
        catch
        {
            return null;
        }
    }
}
