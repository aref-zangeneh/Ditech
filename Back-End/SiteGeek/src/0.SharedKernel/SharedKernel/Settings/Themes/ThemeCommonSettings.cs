using SharedKernel.Configuration;

namespace SharedKernel.Settings.Themes;

/// <summary>
/// Represents the common settings related to theme extensions.
/// </summary>
public class ThemeCommonSettings : ISettings
{
    /// <summary>
    /// Indicates whether to enable lazy loading for images to improve page performance.
    /// </summary>
    public bool LazyLoadImages { get; set; }
}