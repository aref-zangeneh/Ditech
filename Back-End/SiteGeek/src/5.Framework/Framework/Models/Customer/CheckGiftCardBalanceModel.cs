using Framework.Mvc.ModelBinding;

namespace Framework.Models.Customer;

public partial record CheckGiftCardBalanceModel : BaseSiteGeekModel
{
    public string Result { get; set; }

    public string Message { get; set; }

    [SiteGeekResourceDisplayName("ShoppingCart.GiftCardCouponCode.Tooltip")]
    public string GiftCardCode { get; set; }
}
