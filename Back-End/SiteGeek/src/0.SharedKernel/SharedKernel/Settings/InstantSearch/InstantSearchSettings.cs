using SharedKernel.Configuration;

namespace SharedKernel.Settings.InstantSearch;

/// <summary>
/// Represents configuration settings for the instant search feature,
/// controlling behavior, appearance, and filtering options
/// </summary>
public class InstantSearchSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether instant search is enabled
    /// </summary>
    public bool Enable { get; set; }

    /// <summary>
    /// Gets or sets the search option mode (e.g., by name, SKU, description)
    /// </summary>
    public int SearchOption { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of products to return in the search results
    /// </summary>
    public int NumberOfProducts { get; set; }

    /// <summary>
    /// Gets or sets the number of products that should be visible at once in the search UI
    /// </summary>
    public int NumberOfVisibleProducts { get; set; }

    /// <summary>
    /// Gets or sets the default sort option for displaying products in search results
    /// </summary>
    public int DefaultProductSortOption { get; set; }

    /// <summary>
    /// Gets or sets the image size (in pixels) used for product thumbnails in search results
    /// </summary>
    public int PictureSize { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to display the SKU in search results
    /// </summary>
    public bool ShowSku { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to automatically highlight and select the first found element
    /// </summary>
    public bool HighlightFirstFoundElementToBeSelected { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include product descriptions in the search
    /// </summary>
    public bool SearchDescriptions { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include product tags in the search
    /// </summary>
    public bool SearchProductTags { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include only products marked as "Visible Individually"
    /// </summary>
    public bool VisibleIndividuallyOnly { get; set; }
}
