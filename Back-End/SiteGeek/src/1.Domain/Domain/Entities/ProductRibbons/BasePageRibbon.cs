using Domain.Primitives;

namespace Domain.Entities.ProductRibbons;

/// <summary>
/// Represents a base configuration for displaying a product ribbon on a page,
/// including text, styles, positioning, and optional image
/// </summary>
public class BasePageRibbon : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the ID of the associated product ribbon
    /// </summary>
    public int ProductRibbonId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the picture used in the ribbon (optional)
    /// </summary>
    public int? PictureId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the ribbon is enabled and should be displayed
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the text content displayed in the ribbon
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the position of the ribbon on the page (e.g., "top-left", "bottom-right")
    /// </summary>
    public string Position { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the ribbon's text
    /// </summary>
    public string TextStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the ribbon's image
    /// </summary>
    public string ImageStyle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS style applied to the ribbon container
    /// </summary>
    public string ContainerStyle { get; set; } = string.Empty;
}