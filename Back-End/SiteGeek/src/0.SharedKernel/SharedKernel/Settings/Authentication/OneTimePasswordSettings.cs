using SharedKernel.Configuration;

namespace SharedKernel.Settings.Authentication;
public class OneTimePasswordSettings : ISettings
{
    /// <summary>
    /// Gets or sets SMS provider APIKey
    /// </summary>
    public string APIKey { get; set; }

    /// <summary>
    /// Gets or sets SMS template name
    /// </summary>
    public string TemplateName { get; set; }

    /// <summary>
    /// Gets or sets code validation timeout in second
    /// </summary>
    public int CodeValidationTimeout { get; set; }

    /// <summary>
    /// Gets or sets code length
    /// </summary>
    public int CodeLength { get; set; }

    /// <summary>
    /// Gets or sets a value indicating plugin is in test mode
    /// </summary>
    public bool TestMode { get; set; }

    /// <summary>
    /// Gets or sets test code
    /// </summary>
    public string TestCode { get; set; }

    /// <summary>
    /// Gets or sets customer registration email domain
    /// </summary>
    public string CustomerRegistrationEmailDomain { get; set; }
}
