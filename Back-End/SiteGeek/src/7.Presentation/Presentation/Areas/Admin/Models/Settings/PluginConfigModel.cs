using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents a plugin configuration model
    /// </summary>
    public partial record PluginConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Plugin.ClearPluginShadowDirectoryOnStartup")]
        public bool ClearPluginShadowDirectoryOnStartup { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Plugin.CopyLockedPluginAssembilesToSubdirectoriesOnStartup")]
        public bool CopyLockedPluginAssembilesToSubdirectoriesOnStartup { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Plugin.UseUnsafeLoadAssembly")]
        public bool UseUnsafeLoadAssembly { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Plugin.UsePluginsShadowCopy")]
        public bool UsePluginsShadowCopy { get; set; }

        #endregion
    }
}