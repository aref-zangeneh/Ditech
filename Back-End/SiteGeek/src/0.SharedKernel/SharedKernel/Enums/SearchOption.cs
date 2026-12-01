namespace SharedKernel.Enums;

/// <summary>
/// Represents the available options for filtering or refining search behavior
/// </summary>
public enum SearchOption
{
    /// <summary>
    /// No specific search filter applied
    /// </summary>
    None = 0,

    /// <summary>
    /// Search is filtered by category
    /// </summary>
    Category = 1,

    /// <summary>
    /// Search is filtered by manufacturer
    /// </summary>
    Manufacturer = 5,

    /// <summary>
    /// Search is filtered by vendor
    /// </summary>
    Vendor = 10
}