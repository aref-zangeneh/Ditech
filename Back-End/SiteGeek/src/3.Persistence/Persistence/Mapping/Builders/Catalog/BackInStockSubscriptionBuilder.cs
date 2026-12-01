using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a back in stock subscription entity builder
/// </summary>
public partial class BackInStockSubscriptionBuilder : EntityBuilder<BackInStockSubscription>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(BackInStockSubscription.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(BackInStockSubscription.ProductId)).AsInt32().ForeignKey<Product>().NotNullable()
            .WithColumn(nameof(BackInStockSubscription.CustomerId)).AsInt32().ForeignKey<Customer>().NotNullable()
            .WithColumn(nameof(BackInStockSubscription.ProductName)).AsString(500).NotNullable()
            .WithColumn(nameof(BackInStockSubscription.CustomerName)).AsString(255).NotNullable()
            .WithColumn(nameof(BackInStockSubscription.CustomerPhone)).AsString(100).NotNullable()
            .WithColumn(nameof(BackInStockSubscription.TadbirCode)).AsString(100).NotNullable()
            .WithColumn(nameof(CustomerNote.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(BackInStockSubscription.WarehouseId)).AsInt32().NotNullable();
    }

    #endregion
}