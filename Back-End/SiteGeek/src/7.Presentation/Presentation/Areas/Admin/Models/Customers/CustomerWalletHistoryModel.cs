using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a reward point model
    /// </summary>
    public partial record CustomerWalletHistoryModel : BaseSiteGeekModel
    {
        #region Properties

        public decimal Amount { get; set; }

        public decimal Balance { get; set; }

        public string PaymentRefrence { get; set; }

        public string WalletHistoryNote { get; set; }

        public int? OrderId { get; set; }

        public string CreatedOnString { get; set; }

        public string AdminComment { get; set; }

        #endregion
    }
}