using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record CheckGiftCardBalanceModel : BaseSiteGeekModel
    {
        public string Result { get; set; }

        public string Message { get; set; }

        [SiteGeekResourceDisplayName("ShoppingCart.GiftCardCouponCode.Tooltip")]
        public string GiftCardCode { get; set; }
    }
}
