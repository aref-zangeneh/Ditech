using Domain.Entities.JCarousel;

namespace Application.JCarousels;

/// <summary>
/// Represents a service for managing JCarousels.
/// </summary>
public interface IJCarouselService
{
    /// <summary>
    /// Inserts a new JCarousel.
    /// </summary>
    /// <param name="carousel">The JCarousel to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertCarouselAsync(Carousel carousel);

    /// <summary>
    /// Updates an existing JCarousel.
    /// </summary>
    /// <param name="carousel">The JCarousel to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateCarouselAsync(Carousel carousel);

    /// <summary>
    /// Deletes a JCarousel.
    /// </summary>
    /// <param name="carousel">The JCarousel to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteCarouselAsync(Carousel carousel);

    /// <summary>
    /// Retrieves all available JCarousels.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all JCarousels.
    /// </returns>
    Task<IList<Carousel>> GetAllCarouselsAsync();

    /// <summary>
    /// Retrieves a JCarousel by its name.
    /// </summary>
    /// <param name="carouselName">The name of the JCarousel.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the matched JCarousel.
    /// </returns>
    Task<Carousel> GetCarouselByNameAsync(string carouselName);

    /// <summary>
    /// Retrieves a JCarousel by its identifier.
    /// </summary>
    /// <param name="carouselId">The identifier of the JCarousel.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the matched JCarousel.
    /// </returns>
    Task<Carousel> GetCarouselByIdAsync(int carouselId);

    /// <summary>
    /// Retrieves a list of JCarousels assigned to a specific widget zone.
    /// </summary>
    /// <param name="widgetZone">The widget zone identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of JCarousels for the given widget zone.
    /// </returns>
    Task<IList<Carousel>> GetCarouselsByWidgetZoneAsync(string widgetZone);
}