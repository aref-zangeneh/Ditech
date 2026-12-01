using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents an email account model
    /// </summary>
    public partial record UrlRedirectModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Seo.UrlRedirect.Fields.OldUrl")]
        public string OldUrl { get; set; }

        [SiteGeekResourceDisplayName("Admin.Seo.UrlRedirect.Fields.NewUrl")]
        public string NewUrl { get; set; }
        #endregion
    }
}