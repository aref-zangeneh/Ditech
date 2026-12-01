using Framework.Models;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents the app settings model
    /// </summary>
    public partial record AppSettingsModel : BaseSiteGeekModel
    {
        #region Ctor

        public AppSettingsModel()
        {
            CacheConfigModel = new CacheConfigModel();
            DistributedCacheConfigModel = new DistributedCacheConfigModel();
            HostingConfigModel = new HostingConfigModel();
            AzureBlobConfigModel = new AzureBlobConfigModel();
            InstallationConfigModel = new InstallationConfigModel();
            PluginConfigModel = new PluginConfigModel();
            CommonConfigModel = new CommonConfigModel();
            EnvironmentVariables = new List<string>();
        }

        #endregion

        #region Properties

        public CacheConfigModel CacheConfigModel { get; set; }

        public HostingConfigModel HostingConfigModel { get; set; }

        public DistributedCacheConfigModel DistributedCacheConfigModel { get; set; }

        public AzureBlobConfigModel AzureBlobConfigModel { get; set; }

        public InstallationConfigModel InstallationConfigModel { get; set; }

        public PluginConfigModel PluginConfigModel { get; set; }

        public CommonConfigModel CommonConfigModel { get; set; }

        public List<string> EnvironmentVariables { get; set; }

        #endregion
    }
}