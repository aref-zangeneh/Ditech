using Domain.Primitives;

namespace Domain.Entities.SmartProductCollections;

/// <summary>
/// Represents a group of smart products to be displayed together in a widget zone,
/// with customizable title, store scope, and display options
/// </summary>
public class ProductsGroup : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets a value indicating whether the product group is published and visible
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets the title of the product group for display purposes
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the widget zone where the product group should be displayed
    /// </summary>
    public string WidgetZone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the store this group is associated with
    /// </summary>
    public int Store { get; set; }

    /// <summary>
    /// Gets or sets the number of products to display per item in the group
    /// </summary>
    public int NumberOfProductsPerItem { get; set; }

    /// <summary>
    /// Gets or sets the display order of the product group relative to others
    /// </summary>
    public int DisplayOrder { get; set; }
}