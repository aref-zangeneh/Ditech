using SharedKernel.Configuration;

namespace SharedKernel.Settings.ProductRibbons;

/// <summary>
/// Represents global settings for the product ribbons feature,
/// including enablement and CSS selectors for DOM placement
/// </summary>
public class ProductRibbonsSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the product ribbons feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the CSS selector used to identify the product box element in listings
    /// </summary>
    public string ProductBoxSelector { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS selector used to identify the container for product box images
    /// </summary>
    public string ProductBoxPictureContainerSelector { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS selector used to identify the container for product images on the product details page
    /// </summary>
    public string ProductPagePicturesParentContainerSelector { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS selector used to identify the primary (large) product image container on the product page
    /// </summary>
    public string ProductPageBugPictureContainerSelector { get; set; } = string.Empty;
}