namespace Application.Cms;
/// <summary>
/// Represents a service for managing and accessing UI widgets
/// </summary>
public interface IWidgetService
{
    /// <summary>
    /// Get widgets that are active (based on WidgetSettings), optionally filtered by widget zone.
    /// </summary>
    /// <param name="zone">Optional widget zone to filter by</param>
    /// <returns>
    /// A collection of active widgets
    /// </returns>
    IEnumerable<IWidget> GetActiveWidgets(string zone = null);

    /// <summary>
    /// Check whether the widget with the given system name is active.
    /// </summary>
    /// <param name="systemName">The system name of the widget</param>
    /// <returns>
    /// True if the widget is active; otherwise, false
    /// </returns>
    bool IsWidgetActive(string systemName);

    /// <summary>
    /// Get a widget instance by its system name.
    /// </summary>
    /// <param name="systemName">The system name of the widget</param>
    /// <returns>
    /// The widget instance if found; otherwise, null
    /// </returns>
    IWidget GetWidgetBySystemName(string systemName);
}
