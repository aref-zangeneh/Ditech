using Domain.Entities.Orders;

namespace Application.Payments.Requests;

/// <summary>
/// Represents a CancelRecurringPaymentResult
/// </summary>
public partial class CancelRecurringPaymentRequest
{
    /// <summary>
    /// Gets or sets an order
    /// </summary>
    public Order Order { get; set; }
}