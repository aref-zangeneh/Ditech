using Domain.Entities.Orders;

namespace Application.Payments.Requests;

/// <summary>
/// Represents a VoidPaymentResult
/// </summary>
public partial class VoidPaymentRequest
{
    /// <summary>
    /// Gets or sets an order
    /// </summary>
    public Order Order { get; set; }
}