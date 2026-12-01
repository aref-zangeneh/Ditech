using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Framework.Models.Payment;

public record PaymentInfoModel : BaseSiteGeekModel
{
    public PaymentInfoModel()
    {
        CreditCardTypes = new List<SelectListItem>();
        ExpireMonths = new List<SelectListItem>();
        ExpireYears = new List<SelectListItem>();
    }

    [SiteGeekResourceDisplayName("Payment.SelectCreditCard")]
    public string CreditCardType { get; set; }

    [SiteGeekResourceDisplayName("Payment.SelectCreditCard")]
    public IList<SelectListItem> CreditCardTypes { get; set; }

    [SiteGeekResourceDisplayName("Payment.CardholderName")]
    public string CardholderName { get; set; }

    [SiteGeekResourceDisplayName("Payment.CardNumber")]
    public string CardNumber { get; set; }

    [SiteGeekResourceDisplayName("Payment.ExpirationDate")]
    public string ExpireMonth { get; set; }

    [SiteGeekResourceDisplayName("Payment.ExpirationDate")]
    public string ExpireYear { get; set; }

    public IList<SelectListItem> ExpireMonths { get; set; }

    public IList<SelectListItem> ExpireYears { get; set; }

    [SiteGeekResourceDisplayName("Payment.CardCode")]
    public string CardCode { get; set; }
}
