using Framework.Models;
using Presentation.Areas.Admin.Models.Payments;
using Presentation.Models.Catalog;
using Presentation.Models.Common;

namespace Presentation.Models.Order
{
    public partial record OrderDetailsModel : BaseSiteGeekEntityModel
    {
        public OrderDetailsModel()
        {
            TaxRates = new List<TaxRate>();
            GiftCards = new List<GiftCard>();
            Items = new List<OrderItemModel>();
            OrderNotes = new List<OrderNote>();
            Shipments = new List<ShipmentBriefModel>();
            BillingAddress = new AddressModel();
            ShippingAddress = new AddressModel();
            PickupAddress = new AddressModel();
            PaymentTransactionModels = new List<PaymentTransactionModel>();
            MergedOrderIds = new List<int>();
            MergedOrders = new List<MergedOrderModel>();

            CustomValues = new Dictionary<string, object>();
        }

        public bool PrintMode { get; set; }
        public bool PdfInvoiceDisabled { get; set; }

        public string CustomOrderNumber { get; set; }

        public string PaymentCompletedSuccessfullyNote { get; set; }

        public string PickupInStoreNote { get; set; }

        public DateTime CreatedOn { get; set; }

        public string OrderStatus { get; set; }
        public int OrderStatusId { get; set; }
        public int ShippingStatusId { get; set; }
        public bool IsReOrderAllowed { get; set; }

        public bool IsReturnRequestAllowed { get; set; }

        public bool IsShippable { get; set; }
        public bool PickupInStore { get; set; }
        public AddressModel PickupAddress { get; set; }
        public string ShippingStatus { get; set; }
        public AddressModel ShippingAddress { get; set; }
        public PaymentTransactionModel PaymentTransactionModel { get; set; }
        public string ShippingMethod { get; set; }
        public IList<ShipmentBriefModel> Shipments { get; set; }
        public bool IsLegal { get; set; }
        public CustomerLegalInfo CustomerLegalInfoModel { get; set; }
        public AddressModel BillingAddress { get; set; }

        public string VatNumber { get; set; }
        public int PaymentStatusId { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentImageUrl { get; internal set; }
        public string TransactionCode { get; set; }
        public string PaymentMethodStatus { get; set; }
        public bool CanRePostProcessPayment { get; set; }
        public Dictionary<string, object> CustomValues { get; set; }

        public string OrderSubtotal { get; set; }
        public string OrderSubTotalDiscount { get; set; }
        public string OrderShipping { get; set; }
        public string PaymentMethodAdditionalFee { get; set; }
        public string CheckoutAttributeInfo { get; set; }

        public bool PricesIncludeTax { get; set; }
        public bool DisplayTaxShippingInfo { get; set; }
        public string Tax { get; set; }
        public IList<TaxRate> TaxRates { get; set; }
        public bool DisplayTax { get; set; }
        public bool DisplayTaxRates { get; set; }

        public string OrderTotalDiscount { get; set; }
        public bool IsOnlinePayment { get; set; }
        public int RedeemedRewardPoints { get; set; }
        public string RedeemedRewardPointsAmount { get; set; }
        public string OrderTotal { get; set; }

        public IList<GiftCard> GiftCards { get; set; }

        public bool ShowSku { get; set; }
        public bool IsEnableDelete { get; set; }

        public IList<OrderItemModel> Items { get; set; }

        public IList<OrderNote> OrderNotes { get; set; }

        public IList<PaymentTransactionModel> PaymentTransactionModels { get; set; }

        public bool ShowVendorName { get; set; }
        public List<OrderItemBundleModel> OrderItemBundleModels { get; set; }

        public int OrderTotalCustomerClubPoints { get; set; }

        //Merged orders
        public bool HasMergedOrders { get; set; }
        public List<int> MergedOrderIds { get; set; }
        public List<MergedOrderModel> MergedOrders { get; set; }


        #region Nested Classes

        public partial record OrderItemModel : BaseSiteGeekEntityModel
        {
            public Guid OrderItemGuid { get; set; }
            public string Sku { get; set; }
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductSeName { get; set; }
            public string UnitPrice { get; set; }
            public string SubTotal { get; set; }
            public int Quantity { get; set; }
            public string AttributeInfo { get; set; }
            public string RentalInfo { get; set; }
            public decimal DiscountValue { get; set; }
            public string Discount { get; set; }

            public string GTIN { get; set; }
            public string VendorName { get; set; }

            //downloadable product properties
            public int DownloadId { get; set; }
            public int LicenseId { get; set; }
            public string PictureThumbUrl { get; set; }
            public string GuaranteeName { get; set; }
            public string ColorName { get; set; }
            public bool? Recommended { get; set; }
            public bool? RecommendedByCustomer { get; set; }
            public int RecommendedCount { get; set; }
            public int? BundleParentId { get; set; }
            public List<ProductAttributeValueModel> AttributeInfoArray { get; set; } = new();
            public int CustomerClubDiscountPoint { get; set; }

        }

        public partial record TaxRate : BaseSiteGeekModel
        {
            public string Rate { get; set; }
            public string Value { get; set; }
        }

        public partial record OrderItemBundleModel : BaseSiteGeekModel
        {
            /// <summary>
            /// Gets or sets the shopping cart bundle item name
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// Gets or sets the quantity
            /// </summary>
            public int Quantity { get; set; }

            /// <summary>
            /// Gets or sets the product identifier
            /// </summary>
            public int OrderItemId { get; set; }

            /// <summary>
            /// Gets or sets the unit price value of shopping cart bundle item
            /// </summary>
            public decimal UnitPriceValue { get; set; }


            public string PictureThumbUrl { get; set; }
            public ProductDetailsModel.ColorModel Color { get; set; }
            public string Guaranty { get; set; }

            public List<ProductAttributeValueModel> AttributeInfo { get; set; }
        }

        public partial record GiftCard : BaseSiteGeekModel
        {
            public string CouponCode { get; set; }
            public string Amount { get; set; }
        }

        public partial record OrderNote : BaseSiteGeekEntityModel
        {
            public bool HasDownload { get; set; }
            public string Note { get; set; }
            public DateTime CreatedOn { get; set; }
        }

        public partial record ShipmentBriefModel : BaseSiteGeekEntityModel
        {
            public string TrackingNumber { get; set; }
            public DateTime? ShippedDate { get; set; }
            public DateTime? DeliveryDate { get; set; }
            public string PostTrackingNumber { get; set; }
            public string TipaxTrackingNumber { get; set; }
        }

        public partial record CustomerLegalInfo : BaseSiteGeekEntityModel
        {
            public string RegistrationNumber { get; set; }
            public string EconomicCode { get; set; }
            public string NationalCode { get; internal set; }
            public string Companyname { get; set; }

        }

        public class MergedOrderModel
        {
            public MergedOrderModel()
            {
                Items = new List<OrderItemModel>();
                PaymentTransactionModels = new List<PaymentTransactionModel>();
            }

            public IList<OrderItemModel> Items { get; set; }
            public IList<PaymentTransactionModel> PaymentTransactionModels { get; set; }
        }
        #endregion
    }
}