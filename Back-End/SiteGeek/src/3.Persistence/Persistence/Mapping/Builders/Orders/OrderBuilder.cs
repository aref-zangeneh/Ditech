using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a order entity builder
/// </summary>
public partial class OrderBuilder : EntityBuilder<Order>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Order.OrderGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(Order.CustomOrderNumber)).AsString(100).NotNullable()
            .WithColumn(nameof(Order.CustomerId)).AsInt32().ForeignKey<Customer>(onDelete: Rule.None)
            .WithColumn(nameof(Order.BillingAddressId)).AsInt32().ForeignKey<Address>(onDelete: Rule.None)
            .WithColumn(nameof(Order.ShippingAddressId)).AsInt32().Nullable().ForeignKey<Address>(onDelete: Rule.None)
            .WithColumn(nameof(Order.PickupAddressId)).AsInt32().Nullable().ForeignKey<Address>(onDelete: Rule.None)
            .WithColumn(nameof(Order.OrderStatusId)).AsInt32().NotNullable()
            .WithColumn(nameof(Order.PaymentStatusId)).AsInt32().NotNullable()
            .WithColumn(nameof(Order.ShippingStatusId)).AsInt32().NotNullable()
            .WithColumn(nameof(Order.PaymentMethodSystemName)).AsString(200).Nullable()
            .WithColumn(nameof(Order.CustomerCurrencyCode)).AsString(5).NotNullable()
            .WithColumn(nameof(Order.CurrencyRate)).AsDecimal(18, 8).NotNullable()
            .WithColumn(nameof(Order.OrderTotal)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Order.Deleted)).AsBoolean().WithDefaultValue(false)
            .WithColumn(nameof(Order.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
