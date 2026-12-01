using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a pickup point entity builder
/// </summary>
public partial class PickupPointBuilder : EntityBuilder<PickupPoint>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PickupPoint.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(PickupPoint.CityId)).AsInt32().Nullable()
            .WithColumn(nameof(PickupPoint.Description)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(PickupPoint.ProviderSystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(PickupPoint.Address)).AsString(1000).NotNullable()
            .WithColumn(nameof(PickupPoint.City)).AsString(400).NotNullable()
            .WithColumn(nameof(PickupPoint.StateProvince)).AsString(400).NotNullable()
            .WithColumn(nameof(PickupPoint.StateAbbreviation)).AsString(50).NotNullable()
            .WithColumn(nameof(PickupPoint.StateProvinceCode)).AsString(50).NotNullable()
            .WithColumn(nameof(PickupPoint.ZipPostalCode)).AsString(100).NotNullable()
            .WithColumn(nameof(PickupPoint.Latitude)).AsDecimal(18, 9).Nullable()
            .WithColumn(nameof(PickupPoint.Longitude)).AsDecimal(18, 9).Nullable()
            .WithColumn(nameof(PickupPoint.PickupFee)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(PickupPoint.OpeningHours)).AsString(1000).NotNullable()
            .WithColumn(nameof(PickupPoint.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(PickupPoint.TransitDays)).AsInt32().Nullable();
    }

    #endregion
}