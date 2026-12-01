using Framework.Models;

namespace Presentation.Areas.Admin.Models.Payments
{
    /// <summary>
    /// Represents an order note search model
    /// </summary>
    public partial record PaymentTransactionSearchModel : BaseSearchModel
    {
        #region Properties

        public int OrderId { get; set; }

        #endregion
    }
}