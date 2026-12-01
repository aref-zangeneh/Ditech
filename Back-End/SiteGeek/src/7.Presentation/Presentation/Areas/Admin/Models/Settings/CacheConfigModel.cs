using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents a cache configuration model
    /// </summary>
    public partial record CacheConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Cache.DefaultCacheTime")]
        public int DefaultCacheTime { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Cache.ShortTermCacheTime")]
        public int ShortTermCacheTime { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.Cache.BundledFilesCacheTime")]
        public int BundledFilesCacheTime { get; set; }

        #endregion
    }
}