using Domain.Entities.Discounts;
using Domain.Primitives;

namespace Domain.Entities.Festival;
public partial class FestivalProduct : BaseEntity, ILocalizedEntity, ISlugSupported, IDiscountSupported<DiscountProductMapping>
{
    /// <summary>
    /// festival id from festival data
    /// </summary>
    public int FestivalId { get; set; }
    /// <summary>
    /// product id from product data
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// price
    /// </summary>
    public decimal Price { get; set; }
}
