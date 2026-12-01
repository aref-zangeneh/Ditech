using Domain.Primitives;

namespace Domain.Entities.MegaMenu;

/// <summary>
/// Represents a configurable mega menu entity used for navigation and display in the UI
/// </summary>
public class Menu : BaseEntity
{
    /// <summary>
    /// Gets or sets a value indicating whether the menu is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the display name of the menu
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSS class applied to the menu for styling
    /// </summary>
    public string CssClass { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether dropdowns should be shown on click instead of hover
    /// </summary>
    public bool ShowDropdownsOnClick { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the menu is limited to specific stores
    /// </summary>
    public bool LimitedToStores { get; set; }
}