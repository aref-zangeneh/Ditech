using Domain.Primitives;

namespace Domain.Entities.SaleOfTheDay;

/// <summary>
/// Represents a special promotional offer displayed as "Sale of the Day",
/// which can be localized and scoped to specific stores
/// </summary>
public class SaleOfTheDayOffer : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets a value indicating whether the offer is published and visible to customers
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets the title of the offer, used for display purposes
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the offer is limited to specific stores
    /// </summary>
    public bool LimitedToStores { get; set; }
}