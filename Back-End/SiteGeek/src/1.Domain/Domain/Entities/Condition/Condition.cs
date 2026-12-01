using Domain.Primitives;

namespace Domain.Entities.Condition;

/// <summary>
/// Represents a condition
/// </summary>
public class Condition : BaseEntity
{
    /// <summary>
    /// Gets or sets the name of the condition
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the condition is active
    /// </summary>
    public bool Active { get; set; }
}