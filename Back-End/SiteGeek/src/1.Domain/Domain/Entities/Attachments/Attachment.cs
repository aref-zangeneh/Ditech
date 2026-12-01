using Domain.Entities.Attachments.Enums;
using Domain.Primitives;

namespace Domain.Entities.Attachments;

/// <summary>
/// Represents an attachment entity, which can include files, images, or embedded videos,
/// and is associated with categories, languages
/// </summary>
public class Attachment : BaseEntity
{
    /// <summary>
    /// Gets or sets the mode of the attachment (e.g., file, image, video)
    /// </summary>
    public AttachmentMode AttachmentMode { get; set; }

    /// <summary>
    /// Gets or sets the name of the attachment
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the short description of the attachment
    /// </summary>
    public string ShortDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display order of the attachment
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the ID of the downloadable file associated with the attachment (if any)
    /// </summary>
    public int? DownloadId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the image associated with the attachment (if any)
    /// </summary>
    public int? ImageId { get; set; }

    /// <summary>
    /// Gets or sets the category ID the attachment is associated with (if any)
    /// </summary>
    public int? CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the language for localization
    /// </summary>
    public int LanguageId { get; set; }

    /// <summary>
    /// Gets or sets the embedded video code (e.g., YouTube iframe)
    /// </summary>
    public string VideoEmbedCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the attachment is visible
    /// </summary>
    public bool Visible { get; set; }

    /// <summary>
    /// Gets or sets the number of times the attachment has been downloaded
    /// </summary>
    public int DownloadCount { get; set; }
}
