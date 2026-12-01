namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the type of entity a condition can be applied to
/// </summary>
public enum ConditionType
{
    /// <summary>
    /// Default or unspecified condition type
    /// </summary>
    Default = 0,

    /// <summary>
    /// Condition related to a manufacturer
    /// </summary>
    Manufacturer = 1,

    /// <summary>
    /// Condition related to a category
    /// </summary>
    Category = 2,

    /// <summary>
    /// Condition related to a specific product
    /// </summary>
    Product = 3,

    /// <summary>
    /// Condition related to a customer
    /// </summary>
    Customer = 4,

    /// <summary>
    /// Condition based on product specifications
    /// </summary>
    ProductSpecification = 5,

    /// <summary>
    /// Condition related to a topic or content item
    /// </summary>
    Topic = 6
}