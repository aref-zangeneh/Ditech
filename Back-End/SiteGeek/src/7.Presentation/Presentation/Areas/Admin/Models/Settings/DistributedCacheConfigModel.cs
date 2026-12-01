using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents distributed cache configuration model
    /// </summary>
    public partial record DistributedCacheConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.DistributedCacheType")]
        public SelectList DistributedCacheTypeValues { get; set; }
        public int DistributedCacheType { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.Enabled")]
        public bool Enabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.ConnectionString")]
        public string ConnectionString { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.SchemaName")]
        public string SchemaName { get; set; } = "dbo";

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.TableName")]
        public string TableName { get; set; } = "DistributedCache";

        #endregion
    }
}