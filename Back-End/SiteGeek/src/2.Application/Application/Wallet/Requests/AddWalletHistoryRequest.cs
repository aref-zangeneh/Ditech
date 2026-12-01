namespace Application.Wallet.Requests;

public class AddWalletHistoryRequest
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the amount
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the related order identifier
    /// </summary>
    public int? OrderId { get; set; }

    /// <summary>
    /// Gets or sets the payment transaction identifier
    /// </summary>
    public int? TransactionId { get; set; }

    /// <summary>
    /// Gets or sets the description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the customer description
    /// </summary>
    public string AdminComment { get; set; } = string.Empty;
}