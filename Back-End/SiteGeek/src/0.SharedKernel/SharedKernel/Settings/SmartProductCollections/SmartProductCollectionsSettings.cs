using SharedKernel.Configuration;

namespace SharedKernel.Settings.SmartProductCollections;

/// <summary>
/// Represents global configuration settings for Smart Product Collections,
/// including feature toggling and thumbnail image sizes
/// </summary>
public class SmartProductCollectionsSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the Smart Product Collections feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the thumbnail image size (in pixels) for products within the collection
    /// </summary>
    public int ProductThumbImageSize { get; set; }

    /// <summary>
    /// Gets or sets the thumbnail image size (in pixels) for categories within the collection
    /// </summary>
    public int CategoryThumbImageSize { get; set; }
}