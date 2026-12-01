namespace Domain.Entities.SmartProductCollections.Enums;

/// <summary>
/// Represents the available sorting methods for displaying products
/// within a smart product collection
/// </summary>
public enum ProductsSortMethod
{
    /// <summary>
    /// Default sorting order as determined by system or backend logic
    /// </summary>
    DefaultOrder = 0,

    /// <summary>
    /// Sort products by name in ascending (A-Z) order
    /// </summary>
    NameAscending = 20,

    /// <summary>
    /// Sort products by name in descending (Z-A) order
    /// </summary>
    NameDescending = 30,

    /// <summary>
    /// Sort products by price in ascending (low to high) order
    /// </summary>
    PriceAscending = 40,

    /// <summary>
    /// Sort products by price in descending (high to low) order
    /// </summary>
    PriceDescending = 50,

    /// <summary>
    /// Sort products by creation date, showing the newest first
    /// </summary>
    Newest = 60,

    /// <summary>
    /// Sort products that are marked as new
    /// </summary>
    MarkedAsNew = 70,

    /// <summary>
    /// Sort products based on their bestseller status
    /// </summary>
    Bestsellers = 80,

    /// <summary>
    /// Sort products that are marked as featured
    /// </summary>
    Featured = 90,

    /// <summary>
    /// Sort products that are currently on sale or discounted
    /// </summary>
    OnSale = 100,

    /// <summary>
    /// Sort based on a custom-defined product list
    /// </summary>
    CustomList = 110
}