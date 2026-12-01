using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Wallets
{
    /// <summary>
    /// Represents a wallet history model
    /// </summary>
    public partial record WalletHistoryDetailModel : BaseSiteGeekEntityModel
    {
        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.CustomerFullName")]
        public string CustomerFullName { get; set; } = "بدون نام";

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.Amount")]
        public string Amount { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.Balance")]
        public string Balance { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.CustomerId")]
        public int CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.AdminFullName")]
        public string AdminFullName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.PaymentTransactionId")]
        public int? PaymentTransactionId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.OrderId")]
        public int? OrderId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.CustomOrderNumber")]
        public string CustomOrderNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.AdminComment")]
        public string AdminComment { get; set; }
        public int? AdminId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.Wallet.CreatedOnUtc")]
        public DateTime CreatedOnUtc { get; set; }
    }
}