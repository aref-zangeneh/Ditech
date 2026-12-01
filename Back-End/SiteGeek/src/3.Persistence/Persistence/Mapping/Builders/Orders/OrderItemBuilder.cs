using Domain.Entities.Catalog;
using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a order item entity builder
/// </summary>
public partial class OrderItemBuilder : EntityBuilder<OrderItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(OrderItem.OrderItemGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(OrderItem.OrderId)).AsInt32().ForeignKey<Order>()
            .WithColumn(nameof(OrderItem.ProductId)).AsInt32().ForeignKey<Product>()
            .WithColumn(nameof(OrderItem.Quantity)).AsInt32().NotNullable()
            .WithColumn(nameof(OrderItem.UnitPriceInclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.UnitPriceExclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.PriceInclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.PriceExclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.DiscountAmountInclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.DiscountAmountExclTax)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.OriginalProductCost)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(OrderItem.DownloadCount)).AsInt32().NotNullable()
            .WithColumn(nameof(OrderItem.IsDownloadActivated)).AsBoolean().NotNullable()
            .WithColumn(nameof(OrderItem.LicenseDownloadId)).AsInt32().Nullable()
            .WithColumn(nameof(OrderItem.ItemWeight)).AsDecimal(18, 4).Nullable()
            .WithColumn(nameof(OrderItem.Recommended)).AsBoolean().Nullable()
            .WithColumn(nameof(OrderItem.BundleParentId)).AsInt32().Nullable();
    }

    #endregion
}
