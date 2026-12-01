using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a wallet history model
    /// </summary>
    public record CustomerWalletHistoryListModel : BasePagedListModel<CustomerWalletHistoryModel>;

}