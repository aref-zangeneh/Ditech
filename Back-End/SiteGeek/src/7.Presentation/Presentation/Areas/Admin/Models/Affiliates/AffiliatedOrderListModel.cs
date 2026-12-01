using Framework.Models;

namespace Presentation.Areas.Admin.Models.Affiliates
{
    /// <summary>
    /// Represents an affiliated order list model
    /// </summary>
    public partial record AffiliatedOrderListModel : BasePagedListModel<AffiliatedOrderModel>
    {
    }
}