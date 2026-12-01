using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents an installation configuration model
    /// </summary>
    public partial record InstallationConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Installation.DisableSampleData")]
        public bool DisableSampleData { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Installation.DisabledPlugins")]
        public string DisabledPlugins { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Installation.InstallRegionalResources")]
        public bool InstallRegionalResources { get; set; }

        #endregion
    }
}