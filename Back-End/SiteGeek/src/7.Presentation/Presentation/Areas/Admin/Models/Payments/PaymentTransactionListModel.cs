using Framework.Models;

namespace Presentation.Areas.Admin.Models.Payments
{
    /// <summary>
    /// Represents an order note list model
    /// </summary>
    public partial record PaymentTransactionListModel : BasePagedListModel<PaymentTransactionModel>
    {
    }
}