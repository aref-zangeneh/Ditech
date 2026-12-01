using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutCompletedModel : BaseSiteGeekModel
    {
        public int OrderId { get; set; }
        public string CustomOrderNumber { get; set; }
        public bool OnePageCheckoutEnabled { get; set; }
        public bool IsPaid { get; set; }
        public string OrderTotal { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentTime { get; set; }
        public string OrderDate { get; set; }
        public string OrderTime { get; set; }
        public string PaymentTransactionCode { get; set; }
        public string PaymentMethod { get; set; }

        public string TransactionCode { get; set; }
        public string PaymentImageUrl { get; internal set; }

    }
}