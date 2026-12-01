using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product attribute combination entity builder
/// </summary>
public partial class ProductAttributeCombinationBuilder : EntityBuilder<ProductAttributeCombination>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductAttributeCombination.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductAttributeCombination.AttributesXml)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.StockQuantity)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.AllowOutOfStockOrders)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.Sku)).AsString(400).Nullable()
            .WithColumn(nameof(ProductAttributeCombination.ManufacturerPartNumber)).AsString(400).Nullable()
            .WithColumn(nameof(ProductAttributeCombination.Gtin)).AsString(400).Nullable()
            .WithColumn(nameof(ProductAttributeCombination.OverriddenPrice)).AsDecimal(18, 4).Nullable()
            .WithColumn(nameof(ProductAttributeCombination.OldPrice)).AsDecimal(18, 4).Nullable()
            .WithColumn(nameof(ProductAttributeCombination.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.NotifyAdminForQuantityBelow)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeCombination.MinStockQuantity)).AsInt32().NotNullable();
    }

    #endregion
}
