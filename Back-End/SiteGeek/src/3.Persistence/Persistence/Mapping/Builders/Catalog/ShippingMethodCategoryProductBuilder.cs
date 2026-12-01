using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a shipping method category product entity builder
/// </summary>
public partial class ShippingMethodCategoryProductBuilder : EntityBuilder<ShippingMethodCategoryProduct>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ShippingMethodCategoryProduct.CategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingMethodCategoryProduct.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingMethodCategoryProduct.ShippingMethodId)).AsInt32().NotNullable();
    }

    #endregion
}
