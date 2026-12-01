using Domain.Entities.Customers;
using Domain.Entities.Shipping;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer note mapping entity builder
/// </summary>
public partial class CustomerNoteMappingBuilder : EntityBuilder<CustomerNote>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(CustomerNote.Note)).AsString(int.MaxValue).NotNullable()
             .WithColumn(nameof(CustomerNote.CustomerId)).AsInt32().ForeignKey<Customer>()
             .WithColumn(nameof(CustomerNote.WarehouseId)).AsInt32().ForeignKey<Warehouse>()
             .WithColumn(nameof(CustomerNote.IssuerId)).AsInt32().ForeignKey<Customer>().OnDelete(Rule.None)
             .WithColumn(nameof(CustomerNote.CreatedOnUtc)).AsDateTime2().NotNullable();
    }

    #endregion
}