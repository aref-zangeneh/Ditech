using Domain.Primitives;

namespace Domain.Entities.Attachments;

/// <summary>
/// Represents a mapping between file extensions and a corresponding image/icon,
/// used for visual representation of different file types
/// </summary>
public class FileExtensionImage : BaseEntity
{
    /// <summary>
    /// Gets or sets the name or label of the image mapping
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ID of the image associated with the file extensions
    /// </summary>
    public int ImageId { get; set; }

    /// <summary>
    /// Gets or sets the file extensions this image is associated with (comma-separated, e.g., ".pdf,.docx")
    /// </summary>
    public string FileExtensions { get; set; } = string.Empty;
}