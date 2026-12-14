using Domain.Entities.Wallet;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Wallet;

/// <summary>
/// Represents a wallet history entity builder
/// </summary>
public partial class WalletHistoryBuilder : EntityBuilder<WalletHistory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(WalletHistory.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(WalletHistory.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(WalletHistory.TransactionTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(WalletHistory.Amount)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(WalletHistory.Balance)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(WalletHistory.OrderId)).AsInt32().Nullable()
            .WithColumn(nameof(WalletHistory.OrderItemId)).AsInt32().Nullable()
            .WithColumn(nameof(WalletHistory.PaymentTransactionId)).AsInt32().Nullable()
            .WithColumn(nameof(WalletHistory.Description)).AsString(1000).NotNullable()
            .WithColumn(nameof(WalletHistory.AdminComment)).AsString(2000).Nullable()
            .WithColumn(nameof(WalletHistory.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
