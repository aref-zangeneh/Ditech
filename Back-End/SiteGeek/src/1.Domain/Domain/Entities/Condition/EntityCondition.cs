using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a condition associated with a specific entity type and instance,
/// optionally limited to specific stores
/// </summary>
public class EntityCondition : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the associated condition
    /// </summary>
    public int ConditionId { get; set; }

    /// <summary>
    /// Gets or sets the type of entity the condition is applied to (e.g., Slider, Menu, ProductRibbon)
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the target entity instance
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the condition is limited to specific stores
    /// </summary>
    public bool LimitedToStores { get; set; }
}