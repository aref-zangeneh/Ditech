using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities.Mapping;

/// <summary>
/// Represents a mapping between an entity and a widget zone, used to determine widget placement and order.
/// </summary>
public class EntityWidgetMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the type of the entity the widget is associated with.
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the entity the widget is associated with.
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the name of the widget zone where the widget should be displayed.
    /// </summary>
    public string WidgetZone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display order of the widget in the specified zone.
    /// </summary>
    public int DisplayOrder { get; set; }
}