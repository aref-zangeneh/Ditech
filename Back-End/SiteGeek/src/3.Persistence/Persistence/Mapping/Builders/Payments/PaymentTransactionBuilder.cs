using Domain.Entities.Payments;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Payments;

/// <summary>
/// Represents a payment transaction entity builder
/// </summary>
public partial class PaymentTransactionBuilder : EntityBuilder<PaymentTransaction>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PaymentTransaction.TrackingNumber)).AsString(200).NotNullable()
            .WithColumn(nameof(PaymentTransaction.PaymentGateway)).AsString(100).NotNullable()
            .WithColumn(nameof(PaymentTransaction.Token)).AsString(200).NotNullable()
            .WithColumn(nameof(PaymentTransaction.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(PaymentTransaction.Amount)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(PaymentTransaction.TransactionInformation)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(PaymentTransaction.PaymentStatusId)).AsInt32().NotNullable()
            .WithColumn(nameof(PaymentTransaction.OrderId)).AsInt32().NotNullable()
            .WithColumn(nameof(PaymentTransaction.ResCode)).AsString(100).NotNullable();
    }

    #endregion
}