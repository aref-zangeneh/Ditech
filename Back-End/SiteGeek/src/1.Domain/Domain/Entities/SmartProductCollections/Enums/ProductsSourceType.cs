namespace Domain.Entities.SmartProductCollections.Enums;

/// <summary>
/// Represents the source from which products are selected for a smart product collection
/// </summary>
public enum ProductsSourceType
{
    /// <summary>
    /// No source selected
    /// </summary>
    NotSelected = 0,

    /// <summary>
    /// Products that are marked as featured
    /// </summary>
    FeaturedProducts = 10,

    /// <summary>
    /// Products with the highest sales volume
    /// </summary>
    BestSellers = 20,

    /// <summary>
    /// Recently added products
    /// </summary>
    NewProducts = 30,

    /// <summary>
    /// Products explicitly marked as new
    /// </summary>
    MarkedAsNew = 35,

    /// <summary>
    /// Products from a specific category
    /// </summary>
    Category = 40,

    /// <summary>
    /// Products from a specific manufacturer
    /// </summary>
    Manufacturer = 50,

    /// <summary>
    /// Products from a specific vendor
    /// </summary>
    Vendor = 60,

    /// <summary>
    /// A custom-defined list of products
    /// </summary>
    CustomList = 70
}