using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents an email account search model
    /// </summary>
    public partial record UrlRedirectSearchModel : BaseSearchModel
    {
        public UrlRedirectSearchModel()
        {
            UrlRedirectModel = new UrlRedirectModel();
        }
        public UrlRedirectModel UrlRedirectModel { get; set; }
    }
}