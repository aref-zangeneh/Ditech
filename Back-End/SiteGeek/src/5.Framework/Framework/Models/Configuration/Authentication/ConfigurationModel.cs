using Framework.Mvc.ModelBinding;

namespace Framework.Models.Configuration.Authentication;

/// <summary>
/// Represents plugin configuration model
/// </summary>
public record ConfigurationModel : BaseSiteGeekModel
{
    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.APIKey")]
    public string APIKey { get; set; }

    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.TemplateName")]
    public string TemplateName { get; set; }

    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.CodeValidationTimeout")]
    public int CodeValidationTimeout { get; set; }

    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.CodeLength")]
    public int CodeLength { get; set; }
    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.TestMode")]
    public bool TestMode { get; set; }

    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.TestCode")]
    public string TestCode { get; set; }

    [SiteGeekResourceDisplayName("Authentication.OneTimePassword.CustomerRegistrationEmailDomain")]
    public string CustomerRegistrationEmailDomain { get; set; }

}
