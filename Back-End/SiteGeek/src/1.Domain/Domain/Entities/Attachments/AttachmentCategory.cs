using Domain.Primitives;

namespace Domain.Entities.Attachments;

/// <summary>
/// Represents a category used to organize attachments
/// </summary>
public class AttachmentCategory : BaseEntity
{
    /// <summary>
    /// Gets or sets the name of the attachment category
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display order of the category
    /// </summary>
    public int DisplayOrder { get; set; }
}