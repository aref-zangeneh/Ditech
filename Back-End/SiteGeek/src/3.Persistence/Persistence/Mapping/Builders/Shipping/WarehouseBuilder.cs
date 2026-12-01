using Domain.Entities.Common;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Shipping;

/// <summary>
/// Represents a warehouse entity builder
/// </summary>
public partial class WarehouseBuilder : EntityBuilder<Warehouse>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Warehouse.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Warehouse.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Warehouse.AddressId)).AsInt32().ForeignKey<Address>(onDelete: Rule.None);
    }

    #endregion
}