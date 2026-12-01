using Domain.Entities.Condition;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Conditions;

/// <summary>
/// Represents a product override entity builder
/// </summary>
public partial class ProductOverrideBuilder : EntityBuilder<ProductOverride>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductOverride.ConditionId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductOverride.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductOverride.ProductState)).AsInt32().NotNullable();
    }

    #endregion
}