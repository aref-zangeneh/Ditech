namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the available product properties that can be used in condition evaluation
/// </summary>
public enum ProductConditionProperty
{
    /// <summary>
    /// Default or unspecified product property
    /// </summary>
    Default,

    /// <summary>
    /// The category the product belongs to
    /// </summary>
    Category,

    /// <summary>
    /// The manufacturer of the product
    /// </summary>
    Manufacturer,

    /// <summary>
    /// The age of the product in hours since it was added
    /// </summary>
    ProductAgeHours,

    /// <summary>
    /// The absolute discount amount applied to the product
    /// </summary>
    DiscountAmmount,

    /// <summary>
    /// The discount percentage applied to the product
    /// </summary>
    DiscountPercentage,

    /// <summary>
    /// The absolute price difference compared to a reference or base price
    /// </summary>
    PriceDifferenceAmmount,

    /// <summary>
    /// The price difference as a percentage compared to a reference or base price
    /// </summary>
    PriceDifferencePercentage,

    /// <summary>
    /// The minimum price of the product
    /// </summary>
    MinPrice,

    /// <summary>
    /// The quantity of the product in stock
    /// </summary>
    Quantity,

    /// <summary>
    /// Indicates whether the product is available for pre-order
    /// </summary>
    PreOrder,

    /// <summary>
    /// Indicates whether the product has free shipping
    /// </summary>
    FreeShipping,

    /// <summary>
    /// Indicates whether the product has a special price
    /// </summary>
    HasSpecialPrice,

    /// <summary>
    /// Indicates whether the product is marked as new
    /// </summary>
    MarkedAsNew,

    /// <summary>
    /// The vendor or supplier of the product
    /// </summary>
    Vendor,

    /// <summary>
    /// The name of the product
    /// </summary>
    Name
}