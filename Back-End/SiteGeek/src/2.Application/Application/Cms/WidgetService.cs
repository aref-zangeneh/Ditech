using SharedKernel.Settings.Cms;

namespace Application.Cms;

/// <summary>
/// Represents a service for managing and retrieving UI widgets based on configured widget settings.
/// </summary>
public class WidgetService : IWidgetService
{
    #region Fields

    private readonly IEnumerable<IWidget> _widgets;
    private readonly WidgetSettings _settings;

    #endregion

    #region Methods

    /// <summary>
    /// Initializes a new instance of the <see cref="WidgetService"/> class.
    /// </summary>
    /// <param name="widgets">All available widget implementations registered via dependency injection.</param>
    /// <param name="settings">Widget settings that define which widgets are active.</param>
    public WidgetService(IEnumerable<IWidget> widgets, WidgetSettings settings)
    {
        _widgets = widgets;
        _settings = settings;
    }

    /// <summary>
    /// Get widgets that are active (based on <see cref="WidgetSettings"/>), optionally filtered by widget zone.
    /// </summary>
    /// <param name="zone">Optional widget zone to filter by (e.g., "home_page_top")</param>
    /// <returns>
    /// A collection of active widgets matching the zone criteria (if provided).
    /// </returns>
    public IEnumerable<IWidget> GetActiveWidgets(string zone = null)
    {
        var active = _widgets
            .Where(w => _settings.ActiveWidgetSystemNames
                .Contains(w.GetType().Name, StringComparer.InvariantCultureIgnoreCase));

        if (!string.IsNullOrWhiteSpace(zone))
        {
            active = active.Where(w => w.Zones
                .Any(z => z.Equals(zone, StringComparison.InvariantCultureIgnoreCase)));
        }

        return active;
    }

    /// <summary>
    /// Check whether the widget with the given system name is currently active.
    /// </summary>
    /// <param name="systemName">The system name of the widget class (e.g., "HomeSliderWidget")</param>
    /// <returns>
    /// True if the widget is active; otherwise, false.
    /// </returns>
    public bool IsWidgetActive(string systemName)
    {
        return _settings.ActiveWidgetSystemNames
            .Contains(systemName, StringComparer.InvariantCultureIgnoreCase);
    }

    /// <summary>
    /// Get a widget instance by its system name.
    /// </summary>
    /// <param name="systemName">The system name of the widget class.</param>
    /// <returns>
    /// The widget instance if found and active; otherwise, null.
    /// </returns>
    public IWidget GetWidgetBySystemName(string systemName)
    {
        return _widgets.FirstOrDefault(w =>
            w.GetType().Name.Equals(systemName, StringComparison.InvariantCultureIgnoreCase));
    }

    #endregion
}