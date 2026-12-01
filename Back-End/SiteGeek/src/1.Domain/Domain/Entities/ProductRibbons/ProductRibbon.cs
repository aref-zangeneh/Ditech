using Domain.Primitives;

namespace Domain.Entities.ProductRibbons;

/// <summary>
/// Represents a product ribbon definition that can be conditionally applied to products,
/// with support for scheduling, priority, and store scoping
/// </summary>
public class ProductRibbon : BaseEntity
{
    /// <summary>
    /// Gets or sets a value indicating whether the ribbon is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the name of the ribbon for identification and management
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether further ribbons should be skipped 
    /// once this ribbon is applied to a product
    /// </summary>
    public bool StopAddingRibbonsAftherThisOneIsAdded { get; set; }

    /// <summary>
    /// Gets or sets the priority of the ribbon, used to determine order of evaluation and display
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// Gets or sets the start date from which the ribbon becomes active (optional)
    /// </summary>
    public DateTime? FromDate { get; set; }

    /// <summary>
    /// Gets or sets the end date after which the ribbon is no longer active (optional)
    /// </summary>
    public DateTime? ToDate { get; set; }
}