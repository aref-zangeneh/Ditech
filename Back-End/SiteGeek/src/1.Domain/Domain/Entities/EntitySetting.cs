using Domain.Entities.Condition.Enums;
using Domain.Primitives;

namespace Domain.Entities;

/// <summary>
/// Represents a setting associated with a specific entity, stored in the database.
/// </summary>
public class EntitySetting : BaseEntity
{
    /// <summary>
    /// Gets or sets the type of the entity the setting is related to.
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the entity the setting is associated with.
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the key name of the setting.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value of the setting.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}