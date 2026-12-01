using Domain.Primitives;

namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a discount-product mapping class
/// </summary>
public partial class DiscountSkuMapping : BaseEntity
{
    public int DiscountId { get; set; }
    /// <summary>
    /// Gets or sets the product identifier
    /// </summary>
    public string Sku { get; set; } = string.Empty;
}