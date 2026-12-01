using Domain.Entities.Orders.Enums;
using Framework.Models;
using Presentation.Models.Media;

namespace Presentation.Models.Order
{
    public partial record CustomerOrderListModel : BaseSiteGeekModel
    {
        public CustomerOrderListModel()
        {
            Orders = new List<OrderDetailsModel>();
            RecurringOrders = new List<RecurringOrderModel>();
            RecurringPaymentErrors = new List<string>();
        }

        public IList<OrderDetailsModel> Orders { get; set; }
        public IList<RecurringOrderModel> RecurringOrders { get; set; }
        public IList<string> RecurringPaymentErrors { get; set; }

        #region Nested classes

        public partial record OrderDetailsModel : BaseSiteGeekEntityModel
        {
            public string CustomOrderNumber { get; set; }
            public bool IsEnableDelete { get; set; }
            public string OrderTotal { get; set; }
            public bool IsReturnRequestAllowed { get; set; }
            public OrderStatus OrderStatusEnum { get; set; }
            public string OrderStatus { get; set; }
            public string PaymentStatus { get; set; }
            public string ShippingStatus { get; set; }
            public DateTime CreatedOn { get; set; }
            public List<PictureModel> ProductsImage { get; set; }
            public bool HasMergedOrders { get; set; }
            public List<int> MergedOrderIds { get; set; }
        }

        public partial record RecurringOrderModel : BaseSiteGeekEntityModel
        {
            public string StartDate { get; set; }
            public string CycleInfo { get; set; }
            public string NextPayment { get; set; }
            public int TotalCycles { get; set; }
            public int CyclesRemaining { get; set; }
            public int InitialOrderId { get; set; }
            public bool CanRetryLastPayment { get; set; }
            public string InitialOrderNumber { get; set; }
            public bool CanCancel { get; set; }
        }

        #endregion
    }
}