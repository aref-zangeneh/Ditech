using Framework.Models;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a bestseller list model
    /// </summary>
    public partial record SellingProductListModel : BasePagedListModel<SellingProductModel>
    {
    }
}