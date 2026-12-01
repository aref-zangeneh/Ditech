using Domain.Entities.JCarousel.Enums;
using Domain.Primitives;
using SharedKernel.Settings.Carousel;

namespace Domain.Entities.JCarousel;

/// <summary>
/// Represents a configurable carousel used for displaying rotating content (e.g., products, images, banners)
/// with a defined data source and type
/// </summary>
public class Carousel : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the internal name of the carousel
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display title of the carousel
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of data source (e.g., "Category", "Manufacturer", "Custom")
    /// </summary>
    public string DataSourceType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ID of the entity used as the data source for this carousel
    /// </summary>
    public int DataSourceEntityId { get; set; }

    /// <summary>
    /// Gets or sets the type of the carousel (e.g., Basic, Advanced, Custom)
    /// </summary>
    public CarouselType CarouselType { get; set; }

    /// <summary>
    /// Gets or sets the specific settings applied to the carousel's behavior and appearance
    /// </summary>
    public JCarouselEntitySettings JCarouselEntitySettings { get; set; }
}