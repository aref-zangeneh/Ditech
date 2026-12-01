using SharedKernel.Configuration;

namespace SharedKernel.Settings.Carousel;

/// <summary>
/// Represents global configuration settings for enabling or disabling the JCarousel feature
/// </summary>
public class JCarouselGeneralSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the JCarousel feature is enabled
    /// </summary>
    public bool Enable { get; set; }
}