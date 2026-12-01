using Domain.Primitives;

namespace Domain.Entities.Attachments;

/// <summary>
/// Represents a downloadable file associated with an attachment,
/// including file data, content type, and download information
/// </summary>
public class AttachmentDownload : BaseEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the download
    /// </summary>
    public Guid DownloadGuid { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the file should be downloaded from a URL
    /// </summary>
    public bool UseDownloadUrl { get; set; }

    /// <summary>
    /// Gets or sets the URL to download the file from (if <see cref="UseDownloadUrl"/> is true)
    /// </summary>
    public string DownloadUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the binary data of the file
    /// </summary>
    public byte[] FileBinary { get; set; }

    /// <summary>
    /// Gets or sets the MIME content type of the file (e.g., "application/pdf")
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the original filename of the downloaded file
    /// </summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file extension (e.g., ".pdf", ".jpg")
    /// </summary>
    public string Extension { get; set; } = string.Empty;
}