namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents a category condition property
/// </summary>
public enum CategoryConditionProperty
{
    /// <summary>
    /// Represents the default or unspecified property.
    /// Used when no specific condition is applied.
    /// </summary>
    Default,

    /// <summary>
    /// Represents the 'Name' property of a category.
    /// Used when conditions are based on the category's name.
    /// </summary>
    Name
}