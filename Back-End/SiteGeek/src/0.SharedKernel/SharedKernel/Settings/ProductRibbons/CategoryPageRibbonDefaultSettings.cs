using SharedKernel.Configuration;

namespace SharedKernel.Settings.ProductRibbons;

/// <summary>
/// Represents the default configuration settings for category page ribbons,
/// including styles and visibility options
/// </summary>
public class CategoryPageRibbonDefaultSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the category page ribbon feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the CSS style applied to the ribbon text
    /// </summary>
    public string TextStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the ribbon image
    /// </summary>
    public string ImageStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the main ribbon container
    /// </summary>
    public string ContainerStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the inner container within the ribbon
    /// </summary>
    public string InnerContainerStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS selectors used to target elements for displaying ribbons
    /// </summary>
    public string CssSelectors { get; set; } = string.Empty;
}