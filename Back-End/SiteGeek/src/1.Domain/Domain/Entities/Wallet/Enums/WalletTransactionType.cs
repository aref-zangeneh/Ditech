namespace Domain.Entities.Wallet.Enums;

/// <summary>
/// Represents the type of a wallet transaction
/// </summary>
public enum WalletTransactionType
{
    /// <summary>
    /// Wallet charge transaction
    /// </summary>
    WalletCharge = 1,

    /// <summary>
    /// Payment made using the wallet for an order
    /// </summary>
    OrderPayment = 2,

    /// <summary>
    /// Wallet refund due to an order return
    /// </summary>
    OrderReturn = 3,

    /// <summary>
    /// Wallet refund due to an order cancellation
    /// </summary>
    OrderCancel = 4,

    /// <summary>
    /// Reward received for inviting a friend
    /// </summary>
    InviteFriend = 5,

    /// <summary>
    /// Wallet refund due to a canceled order item
    /// </summary>
    OrderItemCancel = 6,

    /// <summary>
    /// Wallet refund due to a returned order item
    /// </summary>
    OrderItemReturn = 7,

    /// <summary>
    /// Deduction for checkout process before order is placed
    /// </summary>
    Checkout = 8,

    /// <summary>
    /// Initial wallet balance assigned to a customer
    /// </summary>
    InitialBalance = 9,

    /// <summary>
    /// Manual wallet charge performed by an admin or system
    /// </summary>
    ManualWalletCharge = 10
}