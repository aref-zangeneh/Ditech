namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a discount-category mapping class
/// </summary>
public partial class DiscountCityMapping : DiscountMapping
{
    /// <summary>
    /// Gets or sets the state province identifier
    /// </summary>
    public override int EntityId { get; set; }
}