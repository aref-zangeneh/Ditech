using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Framework.Models.Configuration.Shipping;

public record ConfigurationModel : BaseSearchModel
{
    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.LimitMethodsToCreated")]
    public bool LimitMethodsToCreated { get; set; }

    public bool ShippingByWeightByTotalEnabled { get; set; }

    public ConfigurationModel()
    {
        AvailableCountries = new List<SelectListItem>();
        AvailableStates = new List<SelectListItem>();
        AvailableShippingMethods = new List<SelectListItem>();
        AvailableStores = new List<SelectListItem>();
        AvailableWarehouses = new List<SelectListItem>();
        AvailableZones = new List<SelectListItem>();
    }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Store")]
    public int SearchStoreId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Warehouse")]
    public int SearchWarehouseId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.StateProvince")]
    public int SearchStateProvinceId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.City")]
    public int SearchCityId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Zone")]
    public int SearchZoneId { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.Zip")]
    public string SearchZip { get; set; }

    [SiteGeekResourceDisplayName("Shipping.FixedByWeightByTotal.Fields.ShippingMethod")]
    public int SearchShippingMethodId { get; set; }

    public IList<SelectListItem> AvailableCountries { get; set; }
    public IList<SelectListItem> AvailableZones { get; set; }
    public IList<SelectListItem> AvailableStates { get; set; }
    public IList<SelectListItem> AvailableShippingMethods { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }
    public IList<SelectListItem> AvailableWarehouses { get; set; }
}
