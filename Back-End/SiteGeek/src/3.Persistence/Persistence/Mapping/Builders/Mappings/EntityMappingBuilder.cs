using Domain.Entities.Mapping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Mappings;

/// <summary>
/// Represents an entity mapping entity builder
/// </summary>
public partial class EntityMappingBuilder : EntityBuilder<EntityMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(EntityMapping.EntityType)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityMapping.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityMapping.MappedEntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityMapping.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityMapping.MappingType)).AsInt32().NotNullable();
    }

    #endregion
}