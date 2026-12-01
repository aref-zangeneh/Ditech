using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a related product list model
    /// </summary>
    public partial record RelatedProductListModel : BasePagedListModel<RelatedProductModel>
    {
    }
}