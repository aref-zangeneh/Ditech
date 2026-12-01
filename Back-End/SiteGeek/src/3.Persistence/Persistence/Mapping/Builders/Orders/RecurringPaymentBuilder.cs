using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a recurring payment entity builder
/// </summary>
public partial class RecurringPaymentBuilder : EntityBuilder<RecurringPayment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RecurringPayment.InitialOrderId)).AsInt32().ForeignKey<Order>(onDelete: Rule.None)
            .WithColumn(nameof(RecurringPayment.CycleLength)).AsInt32().NotNullable()
            .WithColumn(nameof(RecurringPayment.CyclePeriodId)).AsInt32().NotNullable()
            .WithColumn(nameof(RecurringPayment.TotalCycles)).AsInt32().NotNullable()
            .WithColumn(nameof(RecurringPayment.StartDateUtc)).AsDateTime().NotNullable()
            .WithColumn(nameof(RecurringPayment.IsActive)).AsBoolean().NotNullable()
            .WithColumn(nameof(RecurringPayment.LastPaymentFailed)).AsBoolean().NotNullable()
            .WithColumn(nameof(RecurringPayment.Deleted)).AsBoolean().NotNullable();
    }

    #endregion
}
