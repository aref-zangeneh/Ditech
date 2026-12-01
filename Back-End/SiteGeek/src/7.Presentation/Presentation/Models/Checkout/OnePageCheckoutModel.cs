using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record OnePageCheckoutModel : BaseSiteGeekModel
    {
        public bool ShippingRequired { get; set; }
        public bool DisableBillingAddressCheckoutStep { get; set; }
        public CheckoutBillingAddressModel BillingAddress { get; set; }
    }
}