namespace SharedKernel.Enums;

/// <summary>
/// Represents available options for grouping data in reports or queries.
/// </summary>
public enum GroupByOptions
{
    /// <summary>
    /// Group data by day.
    /// </summary>
    Day = 0,

    /// <summary>
    /// Group data by week.
    /// </summary>
    Week = 1,

    /// <summary>
    /// Group data by month.
    /// </summary>
    Month = 2,

    /// <summary>
    /// Group data by individual orders.
    /// </summary>
    Orders = 3
}