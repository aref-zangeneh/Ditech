using SharedKernel.Configuration;

namespace SharedKernel.Settings.SmartSEO;

/// <summary>
/// Represents global configuration settings for the Smart SEO feature,
/// controlling behavior for dynamic metadata generation and override protection
/// </summary>
public class SmartSEOSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the Smart SEO feature is enabled
    /// </summary>
    public bool EnableSmartSEO { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to remove the default page title when Smart SEO is active
    /// </summary>
    public bool RemoveDefaultTitle { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to avoid overriding default metadata for products
    /// </summary>
    public bool DontOverrideDefaultProductMetaData { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to avoid overriding default metadata for categories
    /// </summary>
    public bool DontOverrideDefaultCategoryMetaData { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to avoid overriding default metadata for manufacturers
    /// </summary>
    public bool DontOverrideDefaultManufacturerMetaData { get; set; }
}