using Domain.Entities.Orders;

namespace Application.Payments.Requests;

/// <summary>
/// Represents a CapturePaymentRequest
/// </summary>
public partial class CapturePaymentRequest
{
    /// <summary>
    /// Gets or sets an order
    /// </summary>
    public Order Order { get; set; }
}