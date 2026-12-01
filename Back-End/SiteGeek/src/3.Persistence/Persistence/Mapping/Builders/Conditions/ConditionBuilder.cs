using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents a condition entity builder
/// </summary>
public partial class ConditionBuilder : EntityBuilder<Condition>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Condition.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Condition.Active)).AsBoolean().NotNullable();
    }

    #endregion
}
