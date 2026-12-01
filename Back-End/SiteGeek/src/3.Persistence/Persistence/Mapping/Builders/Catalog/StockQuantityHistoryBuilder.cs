using Domain.Entities.Catalog;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a stock quantity history entity builder
/// </summary>
public partial class StockQuantityHistoryBuilder : EntityBuilder<StockQuantityHistory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(StockQuantityHistory.QuantityAdjustment)).AsInt32().NotNullable()
            .WithColumn(nameof(StockQuantityHistory.StockQuantity)).AsInt32().NotNullable()
            .WithColumn(nameof(StockQuantityHistory.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(StockQuantityHistory.Message)).AsString(1000).Nullable()
            .WithColumn(nameof(StockQuantityHistory.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(StockQuantityHistory.CombinationId)).AsInt32().Nullable()
            .WithColumn(nameof(StockQuantityHistory.WarehouseId)).AsInt32().Nullable().ForeignKey<Warehouse>();
    }

    #endregion
}