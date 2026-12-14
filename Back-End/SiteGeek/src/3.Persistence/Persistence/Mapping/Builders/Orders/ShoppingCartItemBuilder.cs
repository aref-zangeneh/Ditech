using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a shopping cart item entity builder
/// </summary>
public partial class ShoppingCartItemBuilder : EntityBuilder<ShoppingCartItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ShoppingCartItem.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShoppingCartItem.ShoppingCartTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShoppingCartItem.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(ShoppingCartItem.ProductId)).AsInt32().ForeignKey<Product>()
            .WithColumn(nameof(ShoppingCartItem.AttributesXml)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ShoppingCartItem.CustomerEnteredPrice)).AsDecimal().NotNullable()
            .WithColumn(nameof(ShoppingCartItem.Quantity)).AsInt32().NotNullable()
            .WithColumn(nameof(ShoppingCartItem.RentalStartDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(ShoppingCartItem.RentalEndDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(ShoppingCartItem.GiftParentId)).AsInt32().Nullable()
            .WithColumn(nameof(ShoppingCartItem.CurrentPrice)).AsDecimal().Nullable()
            .WithColumn(nameof(ShoppingCartItem.BundleProductChild)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ShoppingCartItem.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
