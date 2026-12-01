using Domain.Entities.SaleOfTheDay;

namespace Application.SaleOfTheDay;

/// <summary>
/// Represents a service for managing "Sale of the Day" offers.
/// </summary>
public interface ISaleOfTheDayService
{
    /// <summary>
    /// Retrieves all "Sale of the Day" offers.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all offers.
    /// </returns>
    Task<IList<SaleOfTheDayOffer>> GetAllOffersAsync();

    /// <summary>
    /// Retrieves a "Sale of the Day" offer by its identifier.
    /// </summary>
    /// <param name="id">The offer identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the offer with the specified ID.
    /// </returns>
    Task<SaleOfTheDayOffer> GetOfferByIdAsync(int id);

    /// <summary>
    /// Creates a new "Sale of the Day" offer.
    /// </summary>
    /// <param name="offer">The offer to create.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// </returns>
    Task CreateOfferAsync(SaleOfTheDayOffer offer);

    /// <summary>
    /// Updates an existing "Sale of the Day" offer.
    /// </summary>
    /// <param name="offer">The offer to update.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// </returns>
    Task UpdateOfferAsync(SaleOfTheDayOffer offer);

    /// <summary>
    /// Deletes a "Sale of the Day" offer.
    /// </summary>
    /// <param name="offer">The offer to delete.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// </returns>
    Task DeleteOfferAsync(SaleOfTheDayOffer offer);

    /// <summary>
    /// Retrieves all published "Sale of the Day" offers by widget zone.
    /// </summary>
    /// <param name="widgetZone">The widget zone identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of published offers for the specified widget zone.
    /// </returns>
    Task<IList<SaleOfTheDayOffer>> GetAllPublishedOffersByWidgetZoneAsync(string widgetZone);
}