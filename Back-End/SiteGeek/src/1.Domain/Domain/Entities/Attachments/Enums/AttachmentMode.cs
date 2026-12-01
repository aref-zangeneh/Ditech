namespace Domain.Entities.Attachments.Enums;

/// <summary>
/// Represents the mode used to manage an attachment's behavior or generation
/// </summary>
public enum AttachmentMode
{
    /// <summary>
    /// The attachment is manually created or configured
    /// </summary>
    Manual,

    /// <summary>
    /// The attachment is automatically generated or managed by the system
    /// </summary>
    Automatic
}