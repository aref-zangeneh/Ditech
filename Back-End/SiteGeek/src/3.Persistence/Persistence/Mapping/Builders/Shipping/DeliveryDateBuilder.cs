using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a delivery date entity builder
/// </summary>
public partial class DeliveryDateBuilder : EntityBuilder<DeliveryDate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DeliveryDate.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(DeliveryDate.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}
