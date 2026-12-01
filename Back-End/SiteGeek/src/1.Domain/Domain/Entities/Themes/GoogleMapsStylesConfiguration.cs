using Domain.Primitives;

namespace Domain.Entities.Themes;

/// <summary>
/// Represents the configuration for custom Google Maps styles used in theming or UI customization
/// </summary>
public class GoogleMapsStylesConfiguration : BaseEntity
{
    /// <summary>
    /// Gets or sets the JSON string defining custom map styles for Google Maps
    /// </summary>
    public string CustomMapStyles { get; set; } = string.Empty;
}