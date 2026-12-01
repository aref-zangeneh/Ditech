namespace Application.Discounts.Requests;

/// <summary>
/// Represents a request of discount requirement validation
/// </summary>
public partial class CalculateCustomerClubDiscountRequest
{
    /// <summary>
    /// Gets ot sets the product id (Identifier)
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the product unit price
    /// </summary>
    public decimal ProductUnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the product quantity
    /// </summary>
    public int ProductQuantity { get; set; }
}