using SharedKernel.Configuration;

namespace SharedKernel.Settings.Attachments;

/// <summary>
/// Represents default settings applied to attachments, such as visibility
/// </summary>
public class AttachmentDefaultSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether attachments should be visible by default
    /// </summary>
    public bool Visible { get; set; }
}