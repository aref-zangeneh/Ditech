using Domain.Primitives;

namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a customerclub levels
/// </summary>
public partial class CustomerClubDiscountRange‌ : BaseEntity
{
    /// <summary>
    /// Gets or sets from price
    /// </summary>
    public int From { get; set; }

    /// <summary>
    /// Gets or sets to price
    /// </summary>
    public int To { get; set; }

    /// <summary>
    /// Gets or sets Percentage of discount
    /// </summary>
    public int DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets the maximum discount of each level
    /// </summary>
    public decimal MaxDiscount { get; set; }

    /// <summary>
    /// Gets or sets customer club level identifier
    /// </summary>
    public int CustomerClubLevelId { get; set; }

}