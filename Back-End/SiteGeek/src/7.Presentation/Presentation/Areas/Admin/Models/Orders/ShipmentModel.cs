using Domain.Entities.Customers;
using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a shipment model
    /// </summary>
    public partial record ShipmentModel : BaseSiteGeekEntityModel
    {
        #region Ctor

        public ShipmentModel()
        {
            ShipmentStatusEvents = new List<ShipmentStatusEventModel>();
            Items = new List<ShipmentItemModel>();
            CustomerModel = new Customer();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.ID")]
        public override int Id { get; set; }

        public int OrderId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.CustomOrderNumber")]
        public string CustomOrderNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.TotalWeight")]
        public string TotalWeight { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.TrackingNumber")]
        public string TrackingNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.DeliveryCode")]
        public string DeliveryCode { get; set; }

        public string TrackingNumberUrl { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.ShippedDate")]
        public string ShippedDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.CanShip")]
        public bool CanShip { get; set; }

        public DateTime? ShippedDateUtc { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.DeliveryDate")]
        public string DeliveryDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.CanDeliver")]
        public bool CanDeliver { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.PostTrackingNumber")]
        public string PostTrackingNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.TipaxPostTrackingNumber")]
        public string TipaxPostTrackingNumber { get; set; }

        public DateTime? DeliveryDateUtc { get; set; }

        [SiteGeekResourceDisplayName("Admin.Orders.Shipments.AdminComment")]
        public string AdminComment { get; set; }

        public List<ShipmentItemModel> Items { get; set; }

        public IList<ShipmentStatusEventModel> ShipmentStatusEvents { get; set; }
        public Customer CustomerModel { get; set; }

        public string ShippingAddress { get; set; }
        public string OrderTotal { get; set; }
        public string ShippingZipCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhonenumber { get; set; }
        public string PaymentMethodName { get; set; }
        public bool PickUpInstore { get; set; }
        public string ShippingMethod { get; set; }
        public bool LegalInvoice { get; set; }
        public string RecipientFullName { get; set; }

        #endregion
    }
}