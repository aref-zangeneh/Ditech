using Domain.Entities.Customers;
using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a return request entity builder
/// </summary>
public partial class ReturnRequestBuilder : EntityBuilder<ReturnRequest>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ReturnRequest.CustomNumber)).AsString(100).NotNullable()
            .WithColumn(nameof(ReturnRequest.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(ReturnRequest.OrderItemId)).AsInt32().ForeignKey<OrderItem>()
            .WithColumn(nameof(ReturnRequest.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(ReturnRequest.Quantity)).AsInt32().NotNullable()
            .WithColumn(nameof(ReturnRequest.ReasonForReturn)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ReturnRequest.RequestedAction)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ReturnRequest.CustomerComments)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ReturnRequest.UploadedFileId)).AsInt32().NotNullable()
            .WithColumn(nameof(ReturnRequest.StaffNotes)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ReturnRequest.ReturnRequestStatusId)).AsInt32().NotNullable()
            .WithColumn(nameof(ReturnRequest.CreatedOnUtc)).AsDateTime2().NotNullable();
    }

    #endregion
}
