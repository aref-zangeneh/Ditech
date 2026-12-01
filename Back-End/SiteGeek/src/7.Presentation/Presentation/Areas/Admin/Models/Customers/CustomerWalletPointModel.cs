using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a reward point model
    /// </summary>
    public partial record CustomerWalletPointModel : BaseSiteGeekEntityModel
    {
        #region Properties
        [SiteGeekResourceDisplayName("Admin.Customers.WalletPoint.Amount")]
        public decimal Amount { get; set; }

        public int CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.WalletPoint.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.WalletPoint.AdminComment")]
        public string AdminComment { get; set; }

        #endregion
    }
}