using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents a condition group entity builder
/// </summary>
public partial class ConditionGroupBuilder : EntityBuilder<ConditionGroup>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ConditionGroup.ConditionId)).AsInt32().NotNullable();
    }

    #endregion
}