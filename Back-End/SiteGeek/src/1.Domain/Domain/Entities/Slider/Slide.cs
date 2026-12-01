using Domain.Entities.Slider.Enums;
using Domain.Primitives;

namespace Domain.Entities.Slider;

/// <summary>
/// Represents a single slide item within a slider.
/// </summary>
public class Slide : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// A unique name used to identify the slide in the system.
    /// </summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>
    /// The URL the slide will redirect to when clicked.
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// The alternative text for the slide image (for accessibility and SEO).
    /// </summary>
    public string Alt { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the slide is visible or hidden.
    /// </summary>
    public bool Visible { get; set; }

    /// <summary>
    /// Determines the order in which the slide is displayed.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// The ID of the image used in the slide for desktop or large screens.
    /// </summary>
    public int PictureId { get; set; }

    /// <summary>
    /// The ID of the image used in the slide for mobile devices.
    /// </summary>
    public int MobilePictureId { get; set; }

    /// <summary>
    /// Custom content (e.g., HTML or text) to be shown in the slide.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Specifies the type of the slide (e.g., picture or content).
    /// </summary>
    public SlideType SlideType { get; set; }

    /// <summary>
    /// The ID of the slider to which this slide belongs.
    /// </summary>
    public int SliderId { get; set; }
}