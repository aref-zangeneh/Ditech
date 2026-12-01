using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Common
{
    /// <summary>
    /// Represents an URL record model
    /// </summary>
    public partial record UrlRecordModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.System.SeNames.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.SeNames.EntityId")]
        public int EntityId { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.SeNames.EntityName")]
        public string EntityName { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.SeNames.IsActive")]
        public bool IsActive { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.SeNames.Language")]
        public string Language { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.SeNames.Details")]
        public string DetailsUrl { get; set; }

        #endregion
    }
}