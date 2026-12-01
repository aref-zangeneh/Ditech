using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutPaymentInfoModel : BaseSiteGeekModel
    {
        public string PaymentViewComponentName { get; set; }

        /// <summary>
        /// Used on one-page checkout page
        /// </summary>
        public bool DisplayOrderTotals { get; set; }
    }
}