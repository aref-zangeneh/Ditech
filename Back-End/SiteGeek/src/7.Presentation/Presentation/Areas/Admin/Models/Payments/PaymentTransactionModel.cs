using Domain.Entities.Payments.Enums;
using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Payments
{
    /// <summary>
    /// Represents an order note model
    /// </summary>
    public partial record PaymentTransactionModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.TrackingNumber")]
        public string TrackingNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.PaymentGateway")]
        public string PaymentGateway { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.Token")]
        public string Token { get; set; }

        public int CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.CreateDate")]
        public DateTime CreateDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.Amount")]
        public decimal Amount { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.TransactionInformation")]
        public string TransactionInformation { get; set; }

        public int PaymentStatusId { get; set; }

        public PaymentStatus PaymentStatus
        {
            get => (PaymentStatus)PaymentStatusId;
            set => PaymentStatusId = (int)value;
        }

        public int OrderId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.PaymentTransaction.Fields.ResCode")]
        public string ResCode { get; set; }

        #endregion
    }
}