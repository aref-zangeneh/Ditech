using SharedKernel.Configuration;

namespace SharedKernel.Settings.Messages;

/// <summary>
/// Email account settings
/// </summary>
public class EmailAccountSettings : ISettings
{
    /// <summary>
    /// Gets or sets a store default email account identifier
    /// </summary>
    public int DefaultEmailAccountId { get; set; }

    public List<string> StoreOwnerEmail { get; set; } = [];
}