using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer activity log list model
    /// </summary>
    public partial record CustomerWalletActivityLogListModel : BasePagedListModel<CustomerWalletActivityLogModel>
    {
    }
}