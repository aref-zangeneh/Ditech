using Domain.Entities.Orders;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipment entity builder
/// </summary>
public partial class ShipmentBuilder : EntityBuilder<Shipment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Shipment.OrderId)).AsInt32().ForeignKey<Order>()
            .WithColumn(nameof(Shipment.TrackingNumber)).AsString(400).Nullable()
            .WithColumn(nameof(Shipment.PostTrackingNumber)).AsString(400).Nullable()
            .WithColumn(nameof(Shipment.DeliveryCode)).AsString(400).Nullable()
            .WithColumn(nameof(Shipment.TotalWeight)).AsDecimal().Nullable()
            .WithColumn(nameof(Shipment.ShippedDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Shipment.DeliveryDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Shipment.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Shipment.TipaxPostTrackingNumber)).AsString(400).Nullable()
            .WithColumn(nameof(Shipment.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}