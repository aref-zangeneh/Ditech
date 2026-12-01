using Domain.Entities.PickupInSStore;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.PickupInSStore;

/// <summary>
/// Represents a store pickup point entity builder
/// </summary>
public partial class StorePickupPointBuilder : EntityBuilder<StorePickupPoint>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(StorePickupPoint.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(StorePickupPoint.Description)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(StorePickupPoint.AddressId)).AsInt32().NotNullable()
            .WithColumn(nameof(StorePickupPoint.PickupFee)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(StorePickupPoint.OpeningHours)).AsString(1000).NotNullable()
            .WithColumn(nameof(StorePickupPoint.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(StorePickupPoint.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(StorePickupPoint.Latitude)).AsDecimal(18, 9).Nullable()
            .WithColumn(nameof(StorePickupPoint.Longitude)).AsDecimal(18, 9).Nullable()
            .WithColumn(nameof(StorePickupPoint.TransitDays)).AsInt32().Nullable();
    }

    #endregion
}
