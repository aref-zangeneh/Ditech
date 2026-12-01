using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents a customer override entity builder
/// </summary>
public partial class CustomerOverrideBuilder : EntityBuilder<CustomerOverride>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerOverride.ConditionId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerOverride.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerOverride.OverrideState)).AsInt32().NotNullable();
    }

    #endregion
}
