using SharedKernel.Configuration;

namespace SharedKernel.Settings.Attachments;

/// <summary>
/// Represents configuration settings for managing attachments across the application
/// </summary>
public class AttachmentsSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the attachment feature is enabled
    /// </summary>
    public bool Enable { get; set; }

    /// <summary>
    /// Gets or sets the title displayed for the attachments panel on the product page
    /// </summary>
    public string ProductAttachmentsPanelTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether attachments should be grouped by category
    /// </summary>
    public bool GroupAttachmentsByCategory { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether files should be stored in the database
    /// </summary>
    public bool StoreFilesInDatabase { get; set; }

    /// <summary>
    /// Gets or sets the file path for storing attachments when not using database storage
    /// </summary>
    public string FileStoragePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the widget zone where attachments will be displayed
    /// </summary>
    public string WidgetZone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether to include attachments in the order complete emails
    /// </summary>
    public bool AddFilesInOrderCompleteEmails { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include attachments in the order placed emails
    /// </summary>
    public bool AddFilesInOrderPlaceEmails { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether attachment links should open in a new browser window
    /// </summary>
    public bool OpenLinksInNewWindow { get; set; }
}