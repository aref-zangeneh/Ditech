using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a group or collection associated with a specific condition
/// </summary>
public class ConditionGroup : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the associated condition
    /// </summary>
    public int ConditionId { get; set; }
}