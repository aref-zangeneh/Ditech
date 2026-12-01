namespace Domain.ReportLine.Orders;

/// <summary>
/// Represents a best sellers report line
/// </summary>
[Serializable]
public partial class SellingProductsReportLine
{
    public int ProductId { get; set; }

    public decimal Amount { get; set; }

    public int Quantity { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string CreatedOn { get; set; } = string.Empty;

    public string CustomerFullName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string GTIN { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string Manufacturer { get; set; } = string.Empty;

    public string TotalPrice { get; set; } = string.Empty;

    public string DiscountAmount { get; set; } = string.Empty;

    public string Tax { get; set; } = string.Empty;

    public string TotalPriceTaxInclude { get; set; } = string.Empty;

    public string NationalCode { get; set; } = string.Empty;

    public string NationalId { get; set; } = string.Empty;

    public string Phonenumber { get; set; } = string.Empty;

}