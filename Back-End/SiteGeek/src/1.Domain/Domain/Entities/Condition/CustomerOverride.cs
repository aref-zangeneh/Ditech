using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a condition override specific to a customer, allowing manual control over condition behavior
/// </summary>
public class CustomerOverride : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the associated condition
    /// </summary>
    public int ConditionId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the customer this override applies to
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the override state, indicating how the condition is handled for the customer
    /// </summary>
    public OverrideState OverrideState { get; set; }
}