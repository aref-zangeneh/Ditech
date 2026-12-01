namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the available customer properties that can be used in condition evaluation
/// </summary>
public enum CustomerConditionProperty
{
    /// <summary>
    /// Default or unspecified customer property
    /// </summary>
    Default,

    /// <summary>
    /// The customer's username
    /// </summary>
    UserName,

    /// <summary>
    /// The customer's email address
    /// </summary>
    Email,

    /// <summary>
    /// Indicates whether the customer is logged in
    /// </summary>
    IsLoggedIn,

    /// <summary>
    /// Indicates whether the customer belongs to a specific role
    /// </summary>
    IsInRole,

    /// <summary>
    /// Indicates whether the customer does not belong to a specific role
    /// </summary>
    IsNotInRole
}