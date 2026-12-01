using SharedKernel.Configuration;

namespace SharedKernel.Settings.SmartProductCollections;

/// <summary>
/// Represents configuration settings for displaying smart product collections on category pages,
/// including layout, data sourcing, and widget behavior
/// </summary>
public class SmartProductCollectionsCategorySettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether smart product collections are enabled on category pages
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the widget zone where the product collection should be displayed
    /// </summary>
    public string WidgetZone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether products from subcategories should be included
    /// </summary>
    public bool ShowProductsFromSubcategories { get; set; }

    /// <summary>
    /// Gets or sets the number of products to display in the collection
    /// </summary>
    public int NumberOfProducts { get; set; }

    /// <summary>
    /// Gets or sets the number of subcategories to display as part of the collection
    /// </summary>
    public int NumberOfSubcategoriesToShow { get; set; }

    /// <summary>
    /// Gets or sets the orientation for displaying category images (e.g., "horizontal", "vertical")
    /// </summary>
    public string CategoryImagesOrientation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a comma-separated list of category group IDs used to filter the collection
    /// </summary>
    public string CategoryGroupIds { get; set; } = string.Empty;
}