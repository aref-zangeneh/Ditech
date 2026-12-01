using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents an email account list model
    /// </summary>
    public partial record UrlRedirectListModel : BasePagedListModel<UrlRedirectModel>
    {
    }
}