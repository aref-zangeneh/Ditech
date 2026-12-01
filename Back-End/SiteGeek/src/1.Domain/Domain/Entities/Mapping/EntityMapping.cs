using Domain.Entities.Condition.Enums;
using Domain.Entities.Mapping.Enums;
using Domain.Primitives;

namespace Domain.Entities.Mapping;

/// <summary>
/// Represents a mapping between two entities, typically used for establishing relationships such as product-category, tag-entity, etc.
/// </summary>
public class EntityMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the type of the main entity in the mapping.
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the main entity.
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the entity being mapped to.
    /// </summary>
    public int MappedEntityId { get; set; }

    /// <summary>
    /// Gets or sets the display order of the mapped entity in relation to the main entity.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the type of the mapping, defining how the entities are related.
    /// </summary>
    public MappingType MappingType { get; set; }
}