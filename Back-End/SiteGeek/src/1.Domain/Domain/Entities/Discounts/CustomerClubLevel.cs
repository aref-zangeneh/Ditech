using Domain.Primitives;

namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a customerclub levels
/// </summary>
public partial class CustomerClubLevel : BaseEntity, ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the level name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets point from value
    /// </summary>
    public int PointsFrom { get; set; }

    /// <summary>
    /// Gets or sets point to value
    /// </summary>
    public int PointsTo { get; set; }

    /// <summary>
    /// Gets or sets the systemname of level
    /// </summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets deleted value
    /// </summary>
    public bool Deleted { get; set; }
}