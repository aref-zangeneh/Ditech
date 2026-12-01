namespace Domain.ReportLine.Orders;

/// <summary>
/// Represents an "order by stateProvince" report line
/// </summary>
public partial class OrderByStateProvinceReportLine
{
    /// <summary>
    /// StateProvince identifier; null for unknown stateProvince
    /// </summary>
    public int? StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the number of orders
    /// </summary>
    public int TotalOrders { get; set; }

    /// <summary>
    /// Gets or sets the order total summary
    /// </summary>
    public decimal SumOrders { get; set; }
}