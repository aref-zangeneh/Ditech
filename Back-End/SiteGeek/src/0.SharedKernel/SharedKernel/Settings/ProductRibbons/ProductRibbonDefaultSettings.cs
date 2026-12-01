using SharedKernel.Configuration;

namespace SharedKernel.Settings.ProductRibbons;

/// <summary>
/// Represents the default configuration settings for product ribbons,
/// including activation, processing priority, and stopping behavior
/// </summary>
public class ProductRibbonDefaultSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether product ribbons are enabled by default
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to stop evaluating and applying additional ribbons
    /// once this ribbon is applied
    /// </summary>
    public bool StopAddingRibbonsAftherThisOneIsAdded { get; set; }

    /// <summary>
    /// Gets or sets the default priority of the ribbon for evaluation and display order
    /// </summary>
    public int Priority { get; set; }
}