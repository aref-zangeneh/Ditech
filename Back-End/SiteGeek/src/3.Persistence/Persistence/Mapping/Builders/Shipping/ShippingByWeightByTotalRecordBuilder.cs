using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipping by weight and total record entity builder
/// </summary>
public partial class ShippingByWeightByTotalRecordBuilder : EntityBuilder<ShippingByWeightByTotalRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ShippingByWeightByTotalRecord.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.WarehouseId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.StateProvinceId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.ZoneId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.CityId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.Zip)).AsString(200).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.ShippingMethodId)).AsInt32().NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.TransitDays)).AsInt32().Nullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.WeightFrom)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.WeightTo)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.OrderSubtotalFrom)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.OrderSubtotalTo)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.AdditionalFixedCost)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.PercentageRateOfSubtotal)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.RatePerWeightUnit)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(ShippingByWeightByTotalRecord.LowerWeightLimit)).AsDecimal(18, 2).NotNullable();
    }

    #endregion
}
