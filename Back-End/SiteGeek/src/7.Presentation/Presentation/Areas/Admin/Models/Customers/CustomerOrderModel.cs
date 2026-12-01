using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer order model
    /// </summary>
    public partial record CustomerOrderModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public override int Id { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.CustomOrderNumber")]
        public string CustomOrderNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.OrderStatus")]
        public string OrderStatus { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.OrderStatus")]
        public int OrderStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.PaymentStatus")]
        public string PaymentStatus { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.ShippingStatus")]
        public string ShippingStatus { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.OrderTotal")]
        public string OrderTotal { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.Store")]
        public string StoreName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.Orders.CreatedOn")]
        public DateTime CreatedOn { get; set; }

        #endregion
    }
}