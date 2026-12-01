using Domain.Entities.Orders;

namespace Application.Payments.Requests;

/// <summary>
/// Represents a request to post-process a payment.
/// Typically used for payment gateways that require redirection to third-party services.
/// </summary>
public partial class PostProcessPaymentRequest
{
    /// <summary>
    /// Gets or sets the order associated with the payment.
    /// Used when the order has already been saved.
    /// </summary>
    public Order Order { get; set; }

    /// <summary>
    /// Gets or sets the payment token used for processing the payment.
    /// </summary>
    public string PaymentToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier for the mobile application initiating the request.
    /// </summary>
    public string MobileApp { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the JavaScript snippet used for redirecting after payment processing.
    /// </summary>
    public string RedirectJavaScript { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the terminal ID associated with the transaction.
    /// </summary>
    public string TerminalId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the transaction ID returned or expected by the payment gateway.
    /// </summary>
    public int TransactionId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the wallet should be charged as part of the payment.
    /// </summary>
    public bool WalletCharge { get; set; }

    /// <summary>
    /// Gets or sets the amount to be charged from the wallet.
    /// </summary>
    public decimal WalletChargeAmount { get; set; }

    /// <summary>
    /// Gets or sets the ID of the customer making the payment.
    /// </summary>
    public int CustomerId { get; set; }
}