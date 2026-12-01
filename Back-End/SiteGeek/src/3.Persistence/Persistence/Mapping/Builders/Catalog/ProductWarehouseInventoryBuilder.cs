using Domain.Entities.Catalog;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product warehouse inventory entity builder
/// </summary>
public partial class ProductWarehouseInventoryBuilder : EntityBuilder<ProductWarehouseInventory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductWarehouseInventory.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductWarehouseInventory.WarehouseId)).AsInt32().NotNullable().ForeignKey<Warehouse>()
            .WithColumn(nameof(ProductWarehouseInventory.StockQuantity)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductWarehouseInventory.ReservedQuantity)).AsInt32().NotNullable();
    }

    #endregion
}