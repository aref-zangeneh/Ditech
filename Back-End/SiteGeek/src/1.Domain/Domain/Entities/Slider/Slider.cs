using Domain.Primitives;

namespace Domain.Entities.Slider;

/// <summary>
/// Represents an slider
/// </summary>
public class Slider : BaseEntity
{
    /// <summary>
    /// A unique name used to identify the slider in the system.
    /// </summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>
    /// Determines whether the first slide should be preloaded.
    /// </summary>
    public bool PreLoadFirstSlide { get; set; }

    /// <summary>
    /// Enables or disables automatic slide transitions.
    /// </summary>
    public bool Autoplay { get; set; }

    /// <summary>
    /// Interval in milliseconds between autoplay slide transitions.
    /// </summary>
    public int AutoplaySpeed { get; set; }

    /// <summary>
    /// Speed in milliseconds for transitioning between slides.
    /// </summary>
    public int Speed { get; set; }

    /// <summary>
    /// Determines whether slide transitions use a fade effect instead of sliding.
    /// </summary>
    public bool Fade { get; set; }

    /// <summary>
    /// Indicates whether navigation dots are displayed.
    /// </summary>
    public bool Dots { get; set; }

    /// <summary>
    /// Indicates whether navigation arrows are displayed.
    /// </summary>
    public bool Arrows { get; set; }

    /// <summary>
    /// Breakpoint (in pixels) below which the slider is adjusted for mobile devices.
    /// </summary>
    public int MobileBreakpoint { get; set; }

    /// <summary>
    /// Custom CSS class for applying additional styling to the slider.
    /// </summary>
    public string CustomClass { get; set; } = string.Empty;

    /// <summary>
    /// Identifier for the language associated with this slider.
    /// </summary>
    public int LanguageId { get; set; }

    /// <summary>
    /// Indicates whether the slider is limited to specific stores.
    /// </summary>
    public bool LimitedToStores { get; set; }
}