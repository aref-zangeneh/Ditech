using Domain.Entities.Media.Enums;
using Domain.Primitives;

namespace Domain.Entities.Media;

/// <summary>
/// Represents the banner
/// </summary>
public class Banner : BaseEntity, ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the banner type identifier
    /// </summary>
    public int BannerTypeId { get; set; }

    /// <summary>
    /// Gets or sets the picture identifier
    /// </summary>
    public int PictureId { get; set; }

    /// <summary>
    /// Gets or sets the text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the link
    /// </summary>
    public string Link { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the alt text
    /// </summary>
    public string AltText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the banner is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the banner has been deleted
    /// </summary>
    public bool Deleted { get; set; }

    /// <summary>
    /// Gets or sets the banner type
    /// </summary>
    public BannerType BannerType
    {
        get => (BannerType)BannerTypeId;
        set => BannerTypeId = (int)value;
    }
}