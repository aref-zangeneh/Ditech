using Domain.Entities;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Settings;

/// <summary>
/// Represents an entity setting entity builder
/// </summary>
public partial class EntitySettingBuilder : EntityBuilder<EntitySetting>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(EntitySetting.EntityType)).AsInt32().NotNullable()
            .WithColumn(nameof(EntitySetting.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntitySetting.Key)).AsString(400).NotNullable()
            .WithColumn(nameof(EntitySetting.Value)).AsString(int.MaxValue).NotNullable();
    }

    #endregion
}