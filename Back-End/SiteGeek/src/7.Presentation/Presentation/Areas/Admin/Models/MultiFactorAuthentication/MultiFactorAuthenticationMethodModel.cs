using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.MultiFactorAuthentication
{
    /// <summary>
    /// Represents an multi-factor authentication method model
    /// </summary>
    public partial record MultiFactorAuthenticationMethodModel : BaseSiteGeekModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.FriendlyName")]
        public string FriendlyName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.SystemName")]
        public string SystemName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.IsActive")]
        public bool IsActive { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Configure")]
        public string ConfigurationUrl { get; set; }

        public string LogoUrl { get; set; }

        #endregion
    }
}
