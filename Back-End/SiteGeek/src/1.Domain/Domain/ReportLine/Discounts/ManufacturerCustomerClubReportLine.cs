namespace Domain.ReportLine.Discounts;

/// <summary>
/// Represents a best customer report line
/// </summary>
public partial class ManufacturerCustomerClubReportLine
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public string ManufacturerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the order count
    /// </summary>
    public int OrdersCount { get; set; }

    /// <summary>
    /// Gets or sets the item count
    /// </summary>
    public int ItemsCount { get; set; }

    /// <summary>
    /// Gets or sets the item total
    /// </summary>
    public decimal ItemsValue { get; set; }

    /// <summary>
    /// Gets or sets the item total discount
    /// </summary>
    public decimal ItemsTotalDiscountValue { get; set; }
}