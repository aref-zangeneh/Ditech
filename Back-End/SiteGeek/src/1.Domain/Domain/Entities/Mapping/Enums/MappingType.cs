namespace Domain.Entities.Mapping.Enums;

/// <summary>
/// Specifies the type of mapping relationship between entities.
/// </summary>
public enum MappingType
{
    /// <summary>
    /// Indicates a mapping to a category.
    /// </summary>
    Category,

    /// <summary>
    /// Indicates a mapping to a manufacturer.
    /// </summary>
    Manufacturer,

    /// <summary>
    /// Indicates a mapping to a product.
    /// </summary>
    Product,

    /// <summary>
    /// Indicates a mapping to a vendor.
    /// </summary>
    Vendor
}