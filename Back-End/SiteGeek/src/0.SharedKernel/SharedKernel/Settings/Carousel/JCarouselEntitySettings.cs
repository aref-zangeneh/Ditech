using SharedKernel.Configuration;
using SharedKernel.Configuration.MarkerInterfaces;

namespace SharedKernel.Settings.Carousel;

/// <summary>
/// Represents configuration settings for a JCarousel component,
/// controlling appearance, navigation, behavior, and item display
/// </summary>
public class JCarouselEntitySettings : ISettings, IEntitySettings
{
    /// <summary>
    /// Gets or sets the total number of items to load into the carousel
    /// </summary>
    public int NumberOfItems { get; set; }

    /// <summary>
    /// Gets or sets the number of items visible at one time in the carousel viewport
    /// </summary>
    public int NumberOfVisibleItems { get; set; }

    /// <summary>
    /// Gets or sets the skin or theme applied to the carousel (e.g., "modern", "minimal")
    /// </summary>
    public string Skin { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the index of the first item to display
    /// </summary>
    public int StartIndex { get; set; }

    /// <summary>
    /// Gets or sets the number of items to scroll per navigation action
    /// </summary>
    public int ScrollItems { get; set; }

    /// <summary>
    /// Gets or sets the interval (in milliseconds) for auto-scrolling
    /// </summary>
    public int Autoscroll { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether auto-scrolling should pause when the user hovers over the carousel
    /// </summary>
    public bool AutoscrollHoverPause { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the carousel items should loop infinitely
    /// </summary>
    public bool LoopItems { get; set; }

    /// <summary>
    /// Gets or sets the wrapping behavior (e.g., "circular", "first", "last")
    /// </summary>
    public string WrapItems { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the speed of the scroll animation (e.g., "slow", "normal", "fast")
    /// </summary>
    public string AnimationSpeed { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether navigation dots (pagination indicators) should be shown
    /// </summary>
    public bool NavigationDots { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether navigation arrows should be shown
    /// </summary>
    public bool NavigationArrows { get; set; }

    /// <summary>
    /// Gets or sets the size of the product images displayed in the carousel
    /// </summary>
    public int ProductImageSize { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show the title of the carousel
    /// </summary>
    public bool ShowTitle { get; set; }
}
