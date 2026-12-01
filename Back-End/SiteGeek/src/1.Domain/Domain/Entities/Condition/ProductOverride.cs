using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a condition override specific to a product, allowing manual inclusion or exclusion
/// from a condition evaluation
/// </summary>
public class ProductOverride : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the associated condition
    /// </summary>
    public int ConditionId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the product this override applies to
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the override state for the product (Include or Exclude)
    /// </summary>
    public OverrideState ProductState { get; set; }
}