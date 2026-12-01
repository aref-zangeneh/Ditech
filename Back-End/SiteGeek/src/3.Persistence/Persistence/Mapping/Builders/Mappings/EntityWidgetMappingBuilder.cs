using Domain.Entities.Mapping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Mappings;

/// <summary>
/// Represents an entity widget mapping entity builder
/// </summary>
public partial class EntityWidgetMappingBuilder : EntityBuilder<EntityWidgetMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(EntityWidgetMapping.EntityType)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityWidgetMapping.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityWidgetMapping.WidgetZone)).AsString(400).NotNullable()
            .WithColumn(nameof(EntityWidgetMapping.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}