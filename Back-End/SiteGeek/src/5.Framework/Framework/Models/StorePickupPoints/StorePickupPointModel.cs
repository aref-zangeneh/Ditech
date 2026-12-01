using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;


namespace Framework.Models.StorePickupPoints;

public record StorePickupPointModel : BaseSiteGeekEntityModel
{
    public StorePickupPointModel()
    {
        Address = new AddressModel();
        AvailableStores = new List<SelectListItem>();
    }

    public AddressModel Address { get; set; }

    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.Name")]
    public string Name { get; set; }

    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.Description")]
    public string Description { get; set; }

    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.PickupFee")]
    public decimal PickupFee { get; set; }

    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.OpeningHours")]
    public string OpeningHours { get; set; }

    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public List<SelectListItem> AvailableStores { get; set; }
    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.Store")]
    public int StoreId { get; set; }
    public string StoreName { get; set; }

    [DataType(DataType.Text)]
    [DisplayFormat(DataFormatString = "{0:F8}", ApplyFormatInEditMode = true)]
    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.Latitude")]
    public decimal? Latitude { get; set; }

    [DataType(DataType.Text)]
    [DisplayFormat(DataFormatString = "{0:F8}", ApplyFormatInEditMode = true)]
    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.Longitude")]
    public decimal? Longitude { get; set; }

    [UIHint("Int32Nullable")]
    [SiteGeekResourceDisplayName("Pickup.PickupInStore.Fields.TransitDays")]
    public int? TransitDays { get; set; }
}

public class AddressModel
{
    public AddressModel()
    {
        AvailableCountries = new List<SelectListItem>();
        AvailableStates = new List<SelectListItem>();
    }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.StateProvince")]
    public int? StateProvinceId { get; set; }
    public IList<SelectListItem> AvailableCountries { get; set; }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.City")]
    public int? CityId { get; set; }
    public IList<SelectListItem> AvailableStates { get; set; }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.County")]
    public string County { get; set; }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.City")]
    public string City { get; set; }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.Address1")]
    public string Address1 { get; set; }

    [SiteGeekResourceDisplayName("Admin.Address.Fields.ZipPostalCode")]
    public string ZipPostalCode { get; set; }
}
