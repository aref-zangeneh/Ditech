using Domain.Primitives;

namespace Domain.Entities.Festival;

/// <summary>
/// Represents a festival event entity.
/// </summary>
public partial class Festival : BaseEntity, ILocalizedEntity, ISlugSupported, ISoftDeletedEntity, IAclSupported
{
    /// <summary>
    /// Gets or sets the festival name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the festival description.
    /// </summary>
    public string Descriptions { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date of the festival.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the festival.
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the festival offers free shipping.
    /// </summary>
    public bool IsFreeShipping { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the banner picture from the Pictures table.
    /// </summary>
    public int PictureBannerId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the ribbon picture from the Pictures table.
    /// </summary>
    public int PictureRibonId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the festival is published.
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the festival is deleted.
    /// </summary>
    public bool Deleted { get; set; }

    /// <summary>
    /// Gets or sets the meta keywords for SEO.
    /// </summary>
    public string MetaKeywords { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the meta description for SEO.
    /// </summary>
    public string MetaDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the meta title for SEO.
    /// </summary>
    public string MetaTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the festival should be shown on the homepage.
    /// </summary>
    public bool? ShowInHomePage { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the festival is subject to access control list (ACL) rules.
    /// </summary>
    public bool SubjectToAcl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the festival is related to product promotions.
    /// </summary>
    public bool ProductFestival { get; set; } = false;
}
