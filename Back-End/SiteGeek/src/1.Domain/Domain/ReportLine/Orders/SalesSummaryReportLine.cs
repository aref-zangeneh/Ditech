namespace Domain.ReportLine.Orders;

/// <summary>
/// Represents sales summary report line
/// </summary>
public partial class SalesSummaryReportLine
{
    /// <summary>
    /// Gets or sets the summary
    /// </summary>
    public string Summary { get; set; }

    /// <summary>
    /// Gets or sets the number of orders
    /// </summary>
    public int NumberOfOrders { get; set; }

    /// <summary>
    /// Gets or sets the profit
    /// </summary>
    public decimal Profit { get; set; }

    /// <summary>
    /// Gets or sets profit string
    /// </summary>
    public string ProfitStr { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the shipping
    /// </summary>
    public string Shipping { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the tax
    /// </summary>
    public string Tax { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the order total
    /// </summary>
    public string OrderTotal { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the summary type
    /// </summary>
    public int SummaryType { get; set; }
}