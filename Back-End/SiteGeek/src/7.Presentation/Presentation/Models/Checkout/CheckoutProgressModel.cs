using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutProgressModel : BaseSiteGeekModel
    {
        public CheckoutProgressStep CheckoutProgressStep { get; set; }
    }

    public enum CheckoutProgressStep
    {
        Cart,
        Address,
        Shipping,
        Payment,
        Confirm,
        Complete
    }
}