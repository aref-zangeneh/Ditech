using Domain.Entities.Directory;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipping method stateProvince mapping entity builder
/// </summary>
public partial class ShippingMethodStateProvinceMappingBuilder : EntityBuilder<ShippingMethodStateProvinceMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(ShippingMethodStateProvinceMapping), nameof(ShippingMethodStateProvinceMapping.ShippingMethodId)))
                .AsInt32().PrimaryKey().ForeignKey<ShippingMethod>()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(ShippingMethodStateProvinceMapping), nameof(ShippingMethodStateProvinceMapping.StateProvinceId)))
                .AsInt32().PrimaryKey().ForeignKey<StateProvince>();
    }

    #endregion
}