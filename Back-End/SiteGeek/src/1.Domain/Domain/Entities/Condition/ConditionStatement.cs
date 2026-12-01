using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a logical statement that defines a specific condition rule,
/// including its type, property, comparison operator, and expected value
/// </summary>
public class ConditionStatement : BaseEntity
{
    /// <summary>
    /// Gets or sets the type of the condition (e.g., category, product, etc.)
    /// </summary>
    public ConditionType ConditionType { get; set; }

    /// <summary>
    /// Gets or sets the property identifier the condition applies to
    /// </summary>
    public int ConditionProperty { get; set; }

    /// <summary>
    /// Gets or sets the operator used to compare the property and the value (e.g., equals, greater than)
    /// </summary>
    public OperatorType OperatorType { get; set; }

    /// <summary>
    /// Gets or sets the value used in the condition comparison
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the condition group this statement belongs to
    /// </summary>
    public int ConditionGroupId { get; set; }
}