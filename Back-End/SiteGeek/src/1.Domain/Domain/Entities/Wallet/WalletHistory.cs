using Domain.Entities.Wallet.Enums;
using Domain.Primitives;

namespace Domain.Entities.Wallet;

/// <summary>
/// Represents a wallet history
/// </summary>
public partial class WalletHistory : BaseEntity
{
    /// <summary>
    /// Gets or sets the store identifier
    /// </summary>
    public int StoreId { get; set; }

    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the transaction type
    /// </summary>
    /// 
    public int TransactionTypeId { get; set; }

    /// <summary>
    /// Gets or sets the amount
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the wallet balance
    /// </summary>
    public decimal Balance { get; set; }

    /// <summary>
    /// Gets or sets the order identifier
    /// </summary>
    public int? OrderId { get; set; }

    /// <summary>
    /// Gets or sets the related order item identifier
    /// </summary>
    public int? OrderItemId { get; set; }

    /// <summary>
    /// Gets or sets the payment transaction identifier
    /// </summary>
    public int? PaymentTransactionId { get; set; }

    /// <summary>
    /// Gets or sets the description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    #region Custom properties

    /// <summary>
    /// Gets or sets the wallet transaction type
    /// </summary>
    public WalletTransactionType TransactionType
    {
        get => (WalletTransactionType)TransactionTypeId;
        set => TransactionTypeId = (int)value;
    }

    /// <summary>
    /// Gets or sets the admin comment
    /// </summary>
    public string? AdminComment { get; set; }

    #endregion
}