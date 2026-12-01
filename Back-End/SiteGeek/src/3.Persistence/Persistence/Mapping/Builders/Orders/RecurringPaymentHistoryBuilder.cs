using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a recurring payment history entity builder
/// </summary>
public partial class RecurringPaymentHistoryBuilder : EntityBuilder<RecurringPaymentHistory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RecurringPaymentHistory.RecurringPaymentId)).AsInt32().ForeignKey<RecurringPayment>()
            .WithColumn(nameof(RecurringPaymentHistory.OrderId)).AsInt32().ForeignKey<Order>();
    }

    #endregion
}
