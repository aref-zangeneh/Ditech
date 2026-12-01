using Domain.Primitives;

namespace Domain.Entities.Themes;

/// <summary>
/// Represents configuration settings specific to a SiteGeek templates theme,
/// including custom styles and layout proportions for images
/// </summary>
public class SiteGeekTemplatesThemeConfiguration : BaseEntity
{
    /// <summary>
    /// Gets or sets the custom CSS styles to be injected into the HTML head section
    /// </summary>
    public string CustomHeadStyles { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS class or file reference used to apply a predefined preset style
    /// </summary>
    public string PresetCss { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS class that defines the aspect ratio or proportion for product images
    /// </summary>
    public string ProductImageProportionCss { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS class that defines the aspect ratio or proportion for category images
    /// </summary>
    public string CategoryImageProportionCss { get; set; } = string.Empty;
}