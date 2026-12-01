using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Wallets
{
    /// <summary>
    /// Represents an order search model
    /// </summary>
    public partial record WalletHistorySearchModel : BaseSearchModel
    {


        #region Properties
        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.CustomerUsername")]
        public string CustomerUsername { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        #endregion
    }
}