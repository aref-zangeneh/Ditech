namespace Application.Cms;

/// <summary>
/// Represents a UI widget component that can be rendered in specific zones.
/// </summary>
public interface IWidget
{
    /// <summary>
    /// Gets a value indicating whether to hide this widget from the admin widget list.
    /// </summary>
    bool HideFromAdminList { get; }

    /// <summary>
    /// Gets the widget zones where this widget should be rendered (e.g., "home_page_top", "footer").
    /// </summary>
    /// <returns>
    /// A collection of zone names associated with the widget.
    /// </returns>
    IEnumerable<string> Zones { get; }

    /// <summary>
    /// Gets the name of the view component used to render this widget in the specified zone.
    /// </summary>
    /// <param name="widgetZone">The name of the widget zone.</param>
    /// <returns>
    /// The name of the view component.
    /// </returns>
    string GetViewComponentName(string widgetZone);
}