using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents a condition statement entity builder
/// </summary>
public partial class ConditionStatementBuilder : EntityBuilder<ConditionStatement>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ConditionStatement.ConditionType)).AsInt32().NotNullable()
            .WithColumn(nameof(ConditionStatement.ConditionProperty)).AsInt32().NotNullable()
            .WithColumn(nameof(ConditionStatement.OperatorType)).AsInt32().NotNullable()
            .WithColumn(nameof(ConditionStatement.Value)).AsString(1000).NotNullable()
            .WithColumn(nameof(ConditionStatement.ConditionGroupId)).AsInt32().NotNullable();
    }

    #endregion
}