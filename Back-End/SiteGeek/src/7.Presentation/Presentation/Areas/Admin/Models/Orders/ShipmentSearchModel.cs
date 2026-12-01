using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a shipment search model
    /// </summary>
    public partial record ShipmentSearchModel : BaseSearchModel
    {
        #region Ctor

        public ShipmentSearchModel()
        {
            AvailableCountries = new List<SelectListItem>();
            AvailableStates = new List<SelectListItem>();
            AvailableWarehouses = new List<SelectListItem>();
            ShipmentItemSearchModel = new ShipmentItemSearchModel();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.TrackingNumber")]
        public string TrackingNumber { get; set; }

        public IList<SelectListItem> AvailableCountries { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.StateProvince")]
        public int StateProvinceId { get; set; }

        public IList<SelectListItem> AvailableStates { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.City")]
        public int CityId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.County")]
        public string County { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.City")]
        public string City { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.LoadNotShipped")]
        public bool LoadNotShipped { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.LoadNotDelivered")]
        public bool LoadNotDelivered { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.Warehouse")]
        public int WarehouseId { get; set; }

        public IList<SelectListItem> AvailableWarehouses { get; set; }

        public ShipmentItemSearchModel ShipmentItemSearchModel { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.List.CustomOrderNumber")]
        public string CustomOrderNumber { get; set; }
        #endregion
    }
}