using Domain.Primitives;

namespace Domain.Entities.Catalog;

/// <summary>
/// Represents a payment method category product
/// </summary>
public partial class PaymentMethodCategoryProduct : BaseEntity
{
    /// <summary>
    /// Gets or sets the category identifier
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the product identifier
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the payment method system name
    /// </summary>
    public string PaymentMethodSystemName { get; set; } = string.Empty;
}