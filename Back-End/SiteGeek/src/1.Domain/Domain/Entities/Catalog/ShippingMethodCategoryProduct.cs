using Domain.Primitives;

namespace Domain.Entities.Catalog;

/// <summary>
/// Represents the shipping method categoyr product
/// </summary>
public partial class ShippingMethodCategoryProduct : BaseEntity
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
    /// Gets or sets the shipping method identifier
    /// </summary>
    public int ShippingMethodId { get; set; }
}