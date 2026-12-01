using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Order
{
    public partial record SubmitReturnRequestModel : BaseSiteGeekModel
    {
        public SubmitReturnRequestModel()
        {
            Items = new List<OrderItemModel>();
            AvailableReturnReasons = new List<ReturnRequestReasonModel>();
            AvailableReturnActions = new List<ReturnRequestActionModel>();
        }

        public int OrderId { get; set; }
        public string CustomOrderNumber { get; set; }

        public IList<OrderItemModel> Items { get; set; }

        [SiteGeekResourceDisplayName("ReturnRequests.ReturnReason")]
        public int ReturnRequestReasonId { get; set; }
        public IList<ReturnRequestReasonModel> AvailableReturnReasons { get; set; }

        [SiteGeekResourceDisplayName("ReturnRequests.ReturnAction")]
        public int ReturnRequestActionId { get; set; }
        public IList<ReturnRequestActionModel> AvailableReturnActions { get; set; }

        [SiteGeekResourceDisplayName("ReturnRequests.Comments")]
        public string Comments { get; set; }

        public bool AllowFiles { get; set; }
        [SiteGeekResourceDisplayName("ReturnRequests.UploadedFile")]
        public Guid UploadedFileGuid { get; set; }

        public string Result { get; set; }

        #region Nested classes

        public partial record OrderItemModel : BaseSiteGeekEntityModel
        {
            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public string ProductSeName { get; set; }

            public string AttributeInfo { get; set; }

            public string UnitPrice { get; set; }

            public int Quantity { get; set; }
        }

        public partial record ReturnRequestReasonModel : BaseSiteGeekEntityModel
        {
            public string Name { get; set; }
        }

        public partial record ReturnRequestActionModel : BaseSiteGeekEntityModel
        {
            public string Name { get; set; }
        }

        #endregion
    }

}