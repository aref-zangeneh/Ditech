using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents an order note entity builder
/// </summary>
public partial class OrderNoteBuilder : EntityBuilder<OrderNote>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(OrderNote.Note)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(OrderNote.OrderId)).AsInt32().ForeignKey<Order>()
            .WithColumn(nameof(OrderNote.DownloadId)).AsInt32().NotNullable()
            .WithColumn(nameof(OrderNote.DisplayToCustomer)).AsBoolean().NotNullable()
            .WithColumn(nameof(OrderNote.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
