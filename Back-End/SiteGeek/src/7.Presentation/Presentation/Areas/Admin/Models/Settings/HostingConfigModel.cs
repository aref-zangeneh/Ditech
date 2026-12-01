using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents a hosting configuration model
    /// </summary>
    public partial record HostingConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Hosting.UseHttpClusterHttps")]
        public bool UseHttpClusterHttps { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Hosting.UseHttpXForwardedProto")]
        public bool UseHttpXForwardedProto { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Hosting.ForwardedHttpHeader")]
        public string ForwardedHttpHeader { get; set; }

        #endregion
    }
}