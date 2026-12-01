using SharedKernel.Configuration;

namespace SharedKernel.Settings.Messages;

/// <summary>
/// Email account settings
/// </summary>
public class SMSAccountSettings : ISettings
{
    /// <summary>
    /// Gets or sets a store default email account identifier
    /// </summary>
    public int DefaultSMSAccountId { get; set; }
}