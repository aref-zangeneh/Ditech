using SharedKernel.Configuration;

namespace SharedKernel.Settings.MegaMenu;

/// <summary>
/// Represents configuration settings for the Mega Menu feature,
/// controlling layout, visibility, and content limits
/// </summary>
public class MegaMenuSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the Mega Menu feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the image size for category icons in the Mega Menu
    /// </summary>
    public int CategoryImageSize { get; set; }

    /// <summary>
    /// Gets or sets the image size for manufacturer icons in the Mega Menu
    /// </summary>
    public int ManufacturerImageSize { get; set; }

    /// <summary>
    /// Gets or sets the image size for vendor icons in the Mega Menu
    /// </summary>
    public int VendorImageSize { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of categories to display in the Mega Menu
    /// </summary>
    public int NumberOfCategories { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of manufacturers to display in the Mega Menu
    /// </summary>
    public int NumberOfManufacturers { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of vendors to display in the Mega Menu
    /// </summary>
    public int NumberOfVendors { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of topics to display in the Mega Menu
    /// </summary>
    public int NumberOfTopics { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of product tags to display in the Mega Menu
    /// </summary>
    public int NumberOfProductTags { get; set; }

    /// <summary>
    /// Gets or sets the number of categories to display per row
    /// </summary>
    public int NumberOfCategoriesPerRow { get; set; }

    /// <summary>
    /// Gets or sets the number of manufacturers to display per row
    /// </summary>
    public int NumberOfManufacturersPerRow { get; set; }

    /// <summary>
    /// Gets or sets the number of vendors to display per row
    /// </summary>
    public int NumberOfVendorsPerRow { get; set; }
}
