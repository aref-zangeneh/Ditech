namespace Domain.ReportLine.Customers;

/// <summary>
/// Represents a best customer report line
/// </summary>
public partial class BestCustomerReportLine
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the order total
    /// </summary>
    public decimal OrderTotal { get; set; }

    /// <summary>
    /// Gets or sets the order count
    /// </summary>
    public int OrderCount { get; set; }

    /// <summary>
    /// Gets or sets the city name
    /// </summary>
    public string CityName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the province name
    /// </summary>
    public string ProvinceName { get; set; } = string.Empty;
}