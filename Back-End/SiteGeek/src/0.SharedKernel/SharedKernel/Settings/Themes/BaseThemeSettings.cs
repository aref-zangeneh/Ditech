using SharedKernel.Configuration;

namespace SharedKernel.Settings.Themes;

/// <summary>
/// Represents the base theme settings used for customizing the appearance and behavior of the storefront.
/// </summary>
public class BaseThemeSettings : ISettings
{
    /// <summary>
    /// Indicates whether to show the quantity marker on the shopping cart icon.
    /// </summary>
    public bool ShowCartQuantityMarker { get; set; }

    /// <summary>
    /// Indicates whether to remove the copyright notice from the footer.
    /// </summary>
    public bool RemoveCopyright { get; set; }

    /// <summary>
    /// Indicates whether to remove the "Designed by" attribution from the footer.
    /// </summary>
    public bool RemoveDesignedBy { get; set; }

    /// <summary>
    /// Gets or sets the ID of the logo image.
    /// </summary>
    public int LogoImageId { get; set; }

    /// <summary>
    /// Gets or sets the Pinterest profile URL.
    /// </summary>
    public string PinterestUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Vimeo profile URL.
    /// </summary>
    public string VimeoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Instagram profile URL.
    /// </summary>
    public string InstagramUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets custom CSS styles to be added to the head section of the HTML.
    /// </summary>
    public string CustomHeadStyles { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether to enable lazy loading for images to improve performance.
    /// </summary>
    public bool LazyLoadImages { get; set; }

    /// <summary>
    /// Gets or sets the aspect ratio proportion for product images.
    /// </summary>
    public decimal ProductImageProportion { get; set; }

    /// <summary>
    /// Gets or sets the aspect ratio proportion for category images.
    /// </summary>
    public decimal CategoryImageProportion { get; set; }
}
