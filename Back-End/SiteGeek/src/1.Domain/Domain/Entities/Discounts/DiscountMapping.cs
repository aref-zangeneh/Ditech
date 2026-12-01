using Domain.Primitives;

namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a discount mapping entity record
/// </summary>
public abstract partial class DiscountMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the discount identifier
    /// </summary>
    public int DiscountId { get; set; }

    /// <summary>
    /// Gets or sets the entity identifier
    /// </summary>
    public abstract int EntityId { get; set; }
}