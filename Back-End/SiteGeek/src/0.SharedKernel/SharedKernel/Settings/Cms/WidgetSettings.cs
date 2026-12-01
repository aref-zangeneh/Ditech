using SharedKernel.Configuration;

namespace SharedKernel.Settings.Cms;

/// <summary>
/// Widget settings
/// </summary>
public class WidgetSettings : ISettings
{
    /// <summary>
    /// Gets or sets a system names of active widgets
    /// </summary>
    public List<string> ActiveWidgetSystemNames { get; set; } = new();
}