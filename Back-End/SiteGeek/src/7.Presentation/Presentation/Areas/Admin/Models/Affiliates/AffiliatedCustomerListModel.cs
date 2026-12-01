using Framework.Models;

namespace Presentation.Areas.Admin.Models.Affiliates
{
    /// <summary>
    /// Represents an affiliated customer list model
    /// </summary>
    public partial record AffiliatedCustomerListModel : BasePagedListModel<AffiliatedCustomerModel>
    {
    }
}