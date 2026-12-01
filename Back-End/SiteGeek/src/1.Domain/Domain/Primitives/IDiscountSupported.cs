using Domain.Entities.Discounts;

namespace Domain.Primitives;

/// <summary>
/// Represents an entity which supports discounts
/// </summary>
public partial interface IDiscountSupported<T> where T : DiscountMapping
{
    int Id { get; set; }
}