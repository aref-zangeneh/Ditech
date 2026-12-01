using Domain.Entities.Discounts;
using Domain.Primitives;

namespace Domain.Entities.Festival;

public partial class FestivalItem : BaseEntity, ILocalizedEntity, ISlugSupported, IDiscountSupported<DiscountProductMapping>
{
    public int FestivalId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int ItemId { get; set; }
    public decimal Price { get; set; }
    public int? Quantity { get; set; }
}