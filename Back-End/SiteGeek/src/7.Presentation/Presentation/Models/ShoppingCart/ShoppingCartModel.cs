using Domain.Entities.Catalog.Enums;
using Domain.Entities.Discounts;
using Framework.Models;
using Framework.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Models.Festivals;
using Presentation.Models.Catalog;
using Presentation.Models.Media;

namespace Presentation.Models.ShoppingCart
{
    public partial record ShoppingCartModel : BaseSiteGeekModel
    {
        public ShoppingCartModel()
        {
            Items = new List<ShoppingCartItemModel>();
            Warnings = new List<string>();
            DiscountBox = new DiscountBoxModel();
            GiftCardBox = new GiftCardBoxModel();
            CheckoutAttributes = new List<CheckoutAttributeModel>();
            OrderReviewData = new OrderReviewDataModel();
            GiftCardList = new List<GiftCardItem>();
            ButtonPaymentMethodViewComponentNames = new List<string>();
        }

        public bool CustomerAllowedToCheckout { get; set; }
        public bool OnePageCheckoutEnabled { get; set; }
        public bool ShowSku { get; set; }
        public bool ShowProductImages { get; set; }
        public bool IsEditable { get; set; }
        public IList<ShoppingCartItemModel> Items { get; set; }
        public decimal CartTotalValue { get; set; }
        public string CartTotal { get; set; }
        public string SubTotal { get; set; }
        public decimal SubTotalValue { get; set; }
        public IList<CheckoutAttributeModel> CheckoutAttributes { get; set; }

        public IList<string> Warnings { get; set; }
        public string MinOrderSubtotalWarning { get; set; }
        public bool DisplayTaxShippingInfo { get; set; }
        public bool TermsOfServiceOnShoppingCartPage { get; set; }
        public bool TermsOfServiceOnOrderConfirmPage { get; set; }
        public bool TermsOfServicePopup { get; set; }
        public DiscountBoxModel DiscountBox { get; set; }
        public GiftCardBoxModel GiftCardBox { get; set; }
        public List<GiftCardItem> GiftCardList { get; set; }

        public OrderReviewDataModel OrderReviewData { get; set; }

        public IList<string> ButtonPaymentMethodViewComponentNames { get; set; }

        public bool HideCheckoutButton { get; set; }
        public bool ShowVendorName { get; set; }

        public bool HasDiscount { get; set; }
        public string ClubDiscountCoupon { get; set; }
        public decimal ClubDiscountTotalValue { get; set; }
        public CustomerClubDiscountRange ClubDiscountRange { get; set; }
        public bool CanMergeOrder { get; set; }
        public Domain.Entities.Orders.Order MergeableOrder { get; set; }
        public decimal? ShipppingDiscountValue { get; set; }

        public int CustomerClubTotalPoint { get; set; }
        public decimal CustomerClubDiscountValue { get; set; }
        public List<FestivalItemModel> BundleItems { get; set; }

        #region Nested Classes

        public partial record ShoppingCartItemModel : BaseSiteGeekEntityModel
        {
            public ShoppingCartItemModel()
            {
                Picture = new PictureModel();
                AllowedQuantities = new List<SelectListItem>();
                Warnings = new List<string>();
                BundleItems = new List<BundleItemModel>();
                IsGiftCardCoupon = false;
            }

            public string Sku { get; set; }

            public string VendorName { get; set; }

            public PictureModel Picture { get; set; }

            public int ProductId { get; set; }
            public int? GiftParentId { get; set; }

            public string ProductName { get; set; }

            public string ProductSeName { get; set; }

            public string UnitPrice { get; set; }
            public decimal UnitPriceValue { get; set; }

            public string UnitOldPrice { get; set; }
            public decimal UnitOldPriceValue { get; set; }

            public string SubTotal { get; set; }
            public decimal SubTotalValue { get; set; }

            public string Discount { get; set; }
            public decimal DiscountValue { get; set; }
            public int? MaximumDiscountedQty { get; set; }
            public int OrderMaximumQuantity { get; set; }
            public int Quantity { get; set; }
            public List<SelectListItem> AllowedQuantities { get; set; }

            public List<ProductAttributeValueModel> AttributeInfo { get; set; }

            public string RecurringInfo { get; set; }

            public string RentalInfo { get; set; }

            public List<BundleItemModel> BundleItems { get; }

            public bool AllowItemEditing { get; set; }

            public bool DisableRemoval { get; set; }

            public IList<string> Warnings { get; set; }
            public int InStockQuantity { get; set; }
            public string Guaranty { get; set; }
            public ProductDetailsModel.ColorModel Color { get; set; }
            public int CustomerClubCartItemPoint { get; set; }
            public decimal CustomerClubDiscount { get; set; }
            public bool IsGiftCardCoupon { get; set; }

            public partial record BundleItemModel : BaseSiteGeekEntityModel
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
                public int ShoppingCartItemId { get; set; }

                /// <summary>
                /// Gets or sets the unit price value of shopping cart bundle item
                /// </summary>
                public decimal UnitPriceValue { get; set; }


                public string PictureThumbUrl { get; set; }
                public ProductDetailsModel.ColorModel Color { get; set; }
                public string Guaranty { get; set; }

                public List<ProductAttributeValueModel> AttributeInfo { get; set; }
            }

        }

        public partial record CheckoutAttributeModel : BaseSiteGeekEntityModel
        {
            public CheckoutAttributeModel()
            {
                AllowedFileExtensions = new List<string>();
                Values = new List<CheckoutAttributeValueModel>();
            }

            public string Name { get; set; }

            public string DefaultValue { get; set; }

            public string TextPrompt { get; set; }

            public bool IsRequired { get; set; }

            /// <summary>
            /// Selected day value for datepicker
            /// </summary>
            public int? SelectedDay { get; set; }
            /// <summary>
            /// Selected month value for datepicker
            /// </summary>
            public int? SelectedMonth { get; set; }
            /// <summary>
            /// Selected year value for datepicker
            /// </summary>
            public int? SelectedYear { get; set; }

            /// <summary>
            /// Allowed file extensions for customer uploaded files
            /// </summary>
            public IList<string> AllowedFileExtensions { get; set; }

            public AttributeControlType AttributeControlType { get; set; }

            public IList<CheckoutAttributeValueModel> Values { get; set; }
        }

        public partial record CheckoutAttributeValueModel : BaseSiteGeekEntityModel
        {
            public string Name { get; set; }

            public string ColorSquaresRgb { get; set; }

            public string PriceAdjustment { get; set; }

            public bool IsPreSelected { get; set; }
        }

        public partial record DiscountBoxModel : BaseSiteGeekModel
        {
            public DiscountBoxModel()
            {
                AppliedDiscountsWithCodes = new List<DiscountInfoModel>();
                Messages = new List<string>();
            }

            public List<DiscountInfoModel> AppliedDiscountsWithCodes { get; set; }
            public bool Display { get; set; }
            public List<string> Messages { get; set; }
            public bool IsApplied { get; set; }

            public record DiscountInfoModel : BaseSiteGeekEntityModel
            {
                public string CouponCode { get; set; }
            }
        }

        public partial record GiftCardBoxModel : BaseSiteGeekModel
        {
            public int Id { get; set; }
            public bool Display { get; set; }
            public string Message { get; set; }
            public bool IsApplied { get; set; }
            public decimal RemainingAmountAfterThisOrder { get; set; }
            public decimal RemainingAmount { get; set; }
            public int RemainingDays { get; set; }
            public string Name { get; set; }
            public string TemplatePictureUrl { get; set; }
        }

        public partial record GiftCardItem
        {
            public int Id { get; set; }
            public string Message { get; set; }
            public decimal RemainingAmount { get; set; }
            public int RemainingDays { get; set; }
            public string Name { get; set; }
            public string TemplatePictureUrl { get; set; }
            public string Code { get; set; }
            public decimal Amount { get; set; }
            public bool IsApplied { get; set; }
        }

        public partial record OrderReviewDataModel : BaseSiteGeekModel
        {
            public OrderReviewDataModel()
            {
                BillingAddress = new AddressModel();
                ShippingAddress = new AddressModel();
                PickupAddress = new AddressModel();
                CustomValues = new Dictionary<string, object>();
            }
            public bool Display { get; set; }

            public AddressModel BillingAddress { get; set; }

            public bool IsShippable { get; set; }
            public AddressModel ShippingAddress { get; set; }
            public bool SelectedPickupInStore { get; set; }
            public AddressModel PickupAddress { get; set; }
            public string ShippingMethod { get; set; }

            public string PaymentMethod { get; set; }

            public Dictionary<string, object> CustomValues { get; set; }
        }

        #endregion
    }
}