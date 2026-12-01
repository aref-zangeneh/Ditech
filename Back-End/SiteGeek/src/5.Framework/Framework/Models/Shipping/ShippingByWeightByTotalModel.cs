using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Framework.Models.Shipping;
public record ShippingByWeightByTotalModel : BaseSiteGeekEntityModel
{
    public ShippingByWeightByTotalModel()
    {
        AvailableCities = new List<SelectListItem>();
        AvailableZones = new List<SelectListItem>();
        AvailableStates = new List<SelectListItem>();
        AvailableShippingMethods = new List<SelectListItem>();
        AvailableStores = new List<SelectListItem>();
        AvailableWarehouses = new List<SelectListItem>();
    }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Store")]
    public int StoreId { get; set; }
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Store")]
    public string StoreName { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Warehouse")]
    public int WarehouseId { get; set; }
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Warehouse")]
    public string WarehouseName { get; set; }



    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.stateProvinceId")]
    public int StateProvinceId { get; set; }
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.StateProvinceName")]
    public string StateProvinceName { get; set; }




    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.City")]
    public int CityId { get; set; }


    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.City")]
    public string CityName { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Zone")]
    public int ZoneId { get; set; }
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Zone")]
    public string ZoneName { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Zip")]
    public string Zip { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.ShippingMethod")]
    public int ShippingMethodId { get; set; }
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.ShippingMethod")]
    public string ShippingMethodName { get; set; }

    [UIHint("Int32Nullable")]
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.TransitDays")]
    public int? TransitDays { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.WeightFrom")]
    public decimal WeightFrom { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.WeightTo")]
    public decimal WeightTo { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.OrderSubtotalFrom")]
    public decimal OrderSubtotalFrom { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.OrderSubtotalTo")]
    public decimal OrderSubtotalTo { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.AdditionalFixedCost")]
    public decimal AdditionalFixedCost { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.PercentageRateOfSubtotal")]
    public decimal PercentageRateOfSubtotal { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.RatePerWeightUnit")]
    public decimal RatePerWeightUnit { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.LowerWeightLimit")]
    public decimal LowerWeightLimit { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.DataHtml")]
    public string DataHtml { get; set; }

    public string PrimaryStoreCurrencyCode { get; set; }
    public string BaseWeightIn { get; set; }

    public IList<SelectListItem> AvailableCities { get; set; }
    public IList<SelectListItem> AvailableStates { get; set; }
    public IList<SelectListItem> AvailableZones { get; set; }
    public IList<SelectListItem> AvailableShippingMethods { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }
    public IList<SelectListItem> AvailableWarehouses { get; set; }
}
