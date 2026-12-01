using SharedKernel.Configuration;

namespace SharedKernel.Settings.QuickView;

/// <summary>
/// Represents configuration settings for the Quick View feature,
/// which allows users to preview product details in a popup without leaving the current page
/// </summary>
public class QuickViewSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the Quick View feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the CSS selector used to target product items for Quick View
    /// </summary>
    public string ProductItemSelector { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS selector for the child element within a product item that triggers Quick View
    /// </summary>
    public string ProductItemSelectorChild { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the Quick View popup should be draggable
    /// </summary>
    public bool MakeQuickViewPopupDraggable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an overlay should be displayed behind the Quick View popup
    /// </summary>
    public bool EnableQuickViewPopupOverlay { get; set; }

    /// <summary>
    /// Gets or sets the image size used for the main product image in the Quick View popup
    /// </summary>
    public int ProductDetailsPictureSize { get; set; }

    /// <summary>
    /// Gets or sets the image size used for product thumbnails in the Quick View popup
    /// </summary>
    public int ProductThumbPictureSize { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the short product description
    /// </summary>
    public bool ShowShortProductDescription { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the full product description
    /// </summary>
    public bool ShowFullProductDescription { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the product specification section
    /// </summary>
    public bool ShowProductSpecification { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the "Customers Also Purchased" section
    /// </summary>
    public bool ShowProductsAlsoPurchased { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show related products in the Quick View
    /// </summary>
    public bool ShowRelatedProducts { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the "Compare Products" button
    /// </summary>
    public bool ShowCompareProductsButton { get; set; }

    /// <summary>
    /// Gets or sets the CSS value used to control height style for accordion panels (e.g., "auto", "fill", "content")
    /// </summary>
    public string AccordionPanelsHeightStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether to show the "Add to Wishlist" button
    /// </summary>
    public bool ShowAddToWishlistButton { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to enable Cloud Zoom on product images
    /// </summary>
    public bool EnableCloudZoom { get; set; }
}
