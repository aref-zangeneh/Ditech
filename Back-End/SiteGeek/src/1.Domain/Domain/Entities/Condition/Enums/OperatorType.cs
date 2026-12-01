namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the types of comparison operators that can be used in condition evaluation
/// </summary>
public enum OperatorType
{
    /// <summary>
    /// Checks if two values are equal
    /// </summary>
    EqualTo,

    /// <summary>
    /// Checks if two values are not equal
    /// </summary>
    NotEqualTo,

    /// <summary>
    /// Checks if the attribute value contains the specified value
    /// </summary>
    Contains,

    /// <summary>
    /// Checks if the attribute value does not contain the specified value
    /// </summary>
    DoesNotContain,

    /// <summary>
    /// Checks if the specified value is less than the attribute value
    /// </summary>
    LessThan,

    /// <summary>
    /// Checks if the specified value is greater than the attribute value
    /// </summary>
    GreaterThan,

    /// <summary>
    /// Checks if the specified value is less than or equal to the attribute value
    /// </summary>
    LessThanOrEqualTo,

    /// <summary>
    /// Checks if the specified value is greater than or equal to the attribute value
    /// </summary>
    GreaterThanOrEqualTo
}