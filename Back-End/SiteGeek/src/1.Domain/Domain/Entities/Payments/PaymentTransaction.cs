using Domain.Entities.Payments.Enums;
using Domain.Primitives;

namespace Domain.Entities.Payments;

/// <summary>
/// Represents a payment transaction
/// </summary>
public class PaymentTransaction : BaseEntity
{
    /// <summary>
    /// Gets or sets the tracking number
    /// </summary>
    public string TrackingNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the payment gateway
    /// </summary>
    public string PaymentGateway { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the token
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the amount
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the transaction information
    /// </summary>
    public string TransactionInformation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the paymemnt status identifier
    /// </summary>
    public int PaymentStatusId { get; set; }

    /// <summary>
    /// Gets or sets the payment status
    /// </summary>
    public PaymentStatus PaymentStatus
    {
        get => (PaymentStatus)PaymentStatusId;
        set => PaymentStatusId = (int)value;
    }

    /// <summary>
    /// Gets or set the order identifier
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the res code
    /// </summary>
    public string ResCode { get; set; } = string.Empty;
}