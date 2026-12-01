using Domain.Entities.Discounts;
using Domain.Primitives;

namespace Domain.Entities.Festival;

/// <summary>
/// festival products mapping
/// </summary>
public partial class FestivalSku : BaseEntity, ILocalizedEntity, ISlugSupported, IDiscountSupported<DiscountProductMapping>
{
    /// <summary>
    /// festival id from festival data
    /// </summary>
    public int FestivalId { get; set; }
    /// <summary>
    /// product id from product data
    /// </summary>
    public string Sku { get; set; }

    /// <summary>
    /// price
    /// </summary>
    public decimal Price { get; set; }
}
