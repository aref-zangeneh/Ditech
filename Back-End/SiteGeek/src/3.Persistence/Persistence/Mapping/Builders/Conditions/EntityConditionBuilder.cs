using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents an entity condition entity builder
/// </summary>
public partial class EntityConditionBuilder : EntityBuilder<EntityCondition>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(EntityCondition.ConditionId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityCondition.EntityType)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityCondition.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(EntityCondition.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}