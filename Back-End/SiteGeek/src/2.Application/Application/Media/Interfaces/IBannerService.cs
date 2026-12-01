using Domain.Entities.Media;
using Domain.Entities.Media.Enums;

namespace Application.Media.Interfaces;

/// <summary>
/// Represents a service for managing banners.
/// </summary>
public interface IBannerService
{
    /// <summary>
    /// Gets a banner by its associated picture identifier.
    /// </summary>
    /// <param name="pictureId">The identifier of the picture.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the banner associated with the specified picture.
    /// </returns>
    Task<Banner> GetBannerByPictureIdAsync(int pictureId);

    /// <summary>
    /// Gets all banners, optionally filtered by banner type and visibility.
    /// </summary>
    /// <param name="bannerType">Banner type to filter by; defaults to retrieving all banners.</param>
    /// <param name="showHidden">A value indicating whether to include hidden banners.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of banners.
    /// </returns>
    Task<IList<Banner>> GetAllBannersAsync(BannerType bannerType = BannerType.All, bool showHidden = false);

    /// <summary>
    /// Gets a banner by its identifier.
    /// </summary>
    /// <param name="id">The banner identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the banner.
    /// </returns>
    Task<Banner> GetBannerByIdAsync(int id);

    /// <summary>
    /// Inserts a new banner.
    /// </summary>
    /// <param name="banner">The banner to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertBannerAsync(Banner banner);

    /// <summary>
    /// Deletes an existing banner.
    /// </summary>
    /// <param name="banner">The banner to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteBannerAsync(Banner banner);

    /// <summary>
    /// Updates an existing banner.
    /// </summary>
    /// <param name="banner">The banner to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateBannerAsync(Banner banner);
}
