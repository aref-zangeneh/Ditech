using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Framework.Models.Shipping;

public record FixedRateModel : BaseSiteGeekModel
{
    public int ShippingMethodId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.ShippingMethod")]
    public string ShippingMethodName { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Rate")]
    public decimal Rate { get; set; }

    [UIHint("Int32Nullable")]
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.TransitDays")]
    public int? TransitDays { get; set; }
}
