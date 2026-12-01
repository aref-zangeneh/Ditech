using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents a multi-factor authentication settings model
    /// </summary>
    public partial record MultiFactorAuthenticationSettingsModel : BaseSiteGeekModel, ISettingsModel
    {
        #region Properties

        public int ActiveStoreScopeConfiguration { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.CustomerUser.ForceMultifactorAuthentication")]
        public bool ForceMultifactorAuthentication { get; set; }

        #endregion
    }
}
