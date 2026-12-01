using Domain.Entities.Condition.Enums;

namespace Infrastructure.Caching.CacheObjects;

/// <summary>
/// Represents a cached setting associated with a specific entity, used to improve performance by reducing repeated database access.
/// </summary>
[Serializable]
public class EntitySettingForCaching
{
    /// <summary>
    /// Gets or sets the unique identifier of the setting.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the type of the entity the setting is associated with.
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