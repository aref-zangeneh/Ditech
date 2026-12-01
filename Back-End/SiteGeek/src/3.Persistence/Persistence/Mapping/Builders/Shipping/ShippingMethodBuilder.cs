using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipping method entity builder
/// </summary>
public partial class ShippingMethodBuilder : EntityBuilder<ShippingMethod>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ShippingMethod.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ShippingMethod.Description)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ShippingMethod.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}