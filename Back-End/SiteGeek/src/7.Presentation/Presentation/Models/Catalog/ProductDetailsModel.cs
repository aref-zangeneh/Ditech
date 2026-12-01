using Domain.Entities.Catalog.Enums;
using Domain.Entities.Orders.Enums;
using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Models.Guaranties;
using Presentation.Models.Media;
using Presentation.Models.ShoppingCart;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Catalog
{
    public partial record ProductDetailsModel : BaseSiteGeekEntityModel
    {
        public ProductDetailsModel()
        {
            DefaultPictureModel = new PictureModel();
            PictureModels = new List<PictureModel>();
            GiftCard = new GiftCardModel();
            ProductPrice = new ProductPriceModel();
            AddToCart = new AddToCartModel();
            ProductAttributes = new List<ProductAttributeModel>();
            AssociatedProducts = new List<ProductDetailsModel>();
            VendorModel = new VendorBriefInfoModel();
            Breadcrumb = new ProductBreadcrumbModel();
            ProductTags = new List<ProductTagModel>();
            ProductSpecificationModel = new ProductSpecificationModel();
            ProductManufacturers = new List<ManufacturerBriefInfoModel>();
            ProductReviewOverview = new ProductReviewOverviewModel();
            TierPrices = new List<TierPriceModel>();
            ProductEstimateShipping = new ProductEstimateShippingModel();
            GiftProduct = new GiftProductListModel();
            ProductGuaranty = new GuarantyModel();
            Color = new ColorModel();
            PictureRibonModel = new PictureModel();
        }

        //picture(s)
        public bool DefaultPictureZoomEnabled { get; set; }
        public PictureModel DefaultPictureModel { get; set; }
        public IList<PictureModel> PictureModels { get; set; }
        public string Name { get; set; }
        public string EnglishName { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public string MetaTitle { get; set; }
        public string MetaCanonical { get; set; }
        public string SeName { get; set; }
        public GuarantyModel ProductGuaranty { get; set; }
        public bool VisibleIndividually { get; set; }

        public ProductType ProductType { get; set; }

        public bool ShowSku { get; set; }
        public string Sku { get; set; }

        public bool ShowManufacturerPartNumber { get; set; }
        public string ManufacturerPartNumber { get; set; }

        public bool ShowGtin { get; set; }
        public string Gtin { get; set; }

        public bool ShowVendor { get; set; }
        public VendorBriefInfoModel VendorModel { get; set; }

        public bool HasSampleDownload { get; set; }

        public GiftCardModel GiftCard { get; set; }

        public bool IsShipEnabled { get; set; }
        public bool IsFreeShipping { get; set; }
        public bool FreeShippingNotificationEnabled { get; set; }
        public string DeliveryDate { get; set; }

        public bool IsRental { get; set; }
        public DateTime? RentalStartDate { get; set; }
        public DateTime? RentalEndDate { get; set; }

        public DateTime? AvailableEndDate { get; set; }

        public ManageInventoryMethod ManageInventoryMethod { get; set; }

        public string StockAvailability { get; set; }

        public bool DisplayBackInStockSubscription { get; set; }

        public bool EmailAFriendEnabled { get; set; }
        public bool CompareProductsEnabled { get; set; }

        public string PageShareCode { get; set; }

        public ProductPriceModel ProductPrice { get; set; }

        public AddToCartModel AddToCart { get; set; }

        public ProductBreadcrumbModel Breadcrumb { get; set; }

        public IList<ProductTagModel> ProductTags { get; set; }

        public IList<ProductAttributeModel> ProductAttributes { get; set; }

        public ProductSpecificationModel ProductSpecificationModel { get; set; }

        public ProductSpecificationModel HighlightProductSpecificationModel { get; set; }

        public IList<ManufacturerBriefInfoModel> ProductManufacturers { get; set; }

        public GiftProductListModel GiftProduct { get; set; }

        public ProductReviewOverviewModel ProductReviewOverview { get; set; }

        public ProductEstimateShippingModel ProductEstimateShipping { get; set; }

        public IList<TierPriceModel> TierPrices { get; set; }

        //a list of associated products. For example, "Grouped" products could have several child "simple" products
        public IList<ProductDetailsModel> AssociatedProducts { get; set; }

        public bool DisplayDiscontinuedMessage { get; set; }

        public string CurrentStoreName { get; set; }

        public bool InStock { get; set; }
        public decimal FinalPrice { get; set; }

        public List<string> CategoryNotes { get; set; }
        public string AdminComment { get; set; }

        public bool AllowAddingOnlyExistingAttributeCombinations { get; set; }

        public PictureModel PictureRibonModel { get; set; }
        public bool IsTodaySale { get; set; }
        public DateTime? TodaySaleEndDateTime { get; set; }

        public ColorModel Color { get; set; }
        public int WillReceivePoint { get; set; }

        public int? FestivalId { get; set; }
        public bool Forced { get; set; }

        #region Nested Classes

        public partial record ProductBreadcrumbModel : BaseSiteGeekModel
        {
            public ProductBreadcrumbModel()
            {
                CategoryBreadcrumb = new List<CategorySimpleModel>();
            }

            public bool Enabled { get; set; }
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductSeName { get; set; }
            public IList<CategorySimpleModel> CategoryBreadcrumb { get; set; }
        }

        public partial record AddToCartModel : BaseSiteGeekModel
        {
            public AddToCartModel()
            {
                AllowedQuantities = new List<SelectListItem>();
            }
            public int ProductId { get; set; }

            //qty
            [SiteGeekResourceDisplayName("Products.Qty")]
            public int EnteredQuantity { get; set; }
            public string MinimumQuantityNotification { get; set; }
            public List<SelectListItem> AllowedQuantities { get; set; }
            public int StockQuantity { get; set; }

            //price entered by customers
            [SiteGeekResourceDisplayName("Products.EnterProductPrice")]
            public bool CustomerEntersPrice { get; set; }
            [SiteGeekResourceDisplayName("Products.EnterProductPrice")]
            public decimal CustomerEnteredPrice { get; set; }
            public string CustomerEnteredPriceRange { get; set; }

            public bool DisableBuyButton { get; set; }
            public bool DisableWishlistButton { get; set; }

            //rental
            public bool IsRental { get; set; }

            //pre-order
            public bool AvailableForPreOrder { get; set; }
            public DateTime? PreOrderAvailabilityStartDateTimeUtc { get; set; }
            public string PreOrderAvailabilityStartDateTimeUserTime { get; set; }

            //updating existing shopping cart or wishlist item?
            public int UpdatedShoppingCartItemId { get; set; }
            public ShoppingCartType? UpdateShoppingCartItemType { get; set; }
            public bool CurrentlyInCart { get; set; }
            public int CustomerClubPoint { get; set; }

        }

        public partial record ProductPriceModel : BaseSiteGeekModel
        {
            /// <summary>
            /// The currency (in 3-letter ISO 4217 format) of the offer price 
            /// </summary>
            /// 
            public decimal DiscountPercentage { get; set; }
            public decimal DiscountAmount { get; set; }
            public string CurrencyCode { get; set; }

            public string OldPrice { get; set; }

            public string Price { get; set; }
            public string PriceWithDiscount { get; set; }
            public decimal PriceWithDiscountValue { get; set; }
            public decimal PriceValue { get; set; }

            public bool CustomerEntersPrice { get; set; }

            public bool CallForPrice { get; set; }

            public int ProductId { get; set; }

            public bool HidePrices { get; set; }
            public decimal OldpriceValue { get; set; }
            //rental
            public bool IsRental { get; set; }
            public string RentalPrice { get; set; }

            /// <summary>
            /// A value indicating whether we should display tax/shipping info (used in Germany)
            /// </summary>
            public bool DisplayTaxShippingInfo { get; set; }
            /// <summary>
            /// PAngV baseprice (used in Germany)
            /// </summary>
            public string BasePricePAngV { get; set; }
            public int StockQuantity { get; set; }
            public decimal CustomerClubDiscount { get; set; }
        }

        public partial record ColorModel
        {
            public string Name { get; set; }
            public string Hex { get; set; }
        }

        public partial record GiftCardModel : BaseSiteGeekModel
        {
            public bool IsGiftCard { get; set; }

            [SiteGeekResourceDisplayName("Products.GiftCard.RecipientName")]
            public string RecipientName { get; set; }

            [SiteGeekResourceDisplayName("Products.GiftCard.RecipientEmail")]
            [DataType(DataType.EmailAddress)]
            public string RecipientEmail { get; set; }

            [SiteGeekResourceDisplayName("Products.GiftCard.SenderName")]
            public string SenderName { get; set; }

            [SiteGeekResourceDisplayName("Products.GiftCard.SenderEmail")]
            [DataType(DataType.EmailAddress)]
            public string SenderEmail { get; set; }

            [SiteGeekResourceDisplayName("Products.GiftCard.Message")]
            public string Message { get; set; }

            public GiftCardType GiftCardType { get; set; }
        }

        public partial record TierPriceModel : BaseSiteGeekModel
        {
            public string Price { get; set; }

            public int Quantity { get; set; }
        }

        public partial record ProductAttributeModel : BaseSiteGeekEntityModel
        {
            public ProductAttributeModel()
            {
                AllowedFileExtensions = new List<string>();
                Values = new List<ProductAttributeValueModel>();
            }

            public int ProductId { get; set; }

            public int ProductAttributeId { get; set; }

            public int? GuarantyId { get; set; }

            public GuarantyModel Guaranties { get; set; }

            public string Name { get; set; }

            public string Description { get; set; }

            public string TextPrompt { get; set; }

            public bool IsRequired { get; set; }

            /// <summary>
            /// Default value for textboxes
            /// </summary>
            public string DefaultValue { get; set; }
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
            /// A value indicating whether this attribute depends on some other attribute
            /// </summary>
            public bool HasCondition { get; set; }

            /// <summary>
            /// Allowed file extensions for customer uploaded files
            /// </summary>
            public IList<string> AllowedFileExtensions { get; set; }

            public AttributeControlType AttributeControlType { get; set; }

            public IList<ProductAttributeValueModel> Values { get; set; }
        }

        public partial record ProductAttributeValueModel : BaseSiteGeekEntityModel
        {
            public ProductAttributeValueModel()
            {
                ImageSquaresPictureModel = new PictureModel();
            }

            public string Name { get; set; }

            public string ColorSquaresRgb { get; set; }

            //picture model is used with "image square" attribute type
            public PictureModel ImageSquaresPictureModel { get; set; }

            public string PriceAdjustment { get; set; }

            public bool PriceAdjustmentUsePercentage { get; set; }

            public decimal PriceAdjustmentValue { get; set; }

            public bool IsPreSelected { get; set; }

            //product picture ID (associated to this value)
            public int PictureId { get; set; }

            public bool CustomerEntersQty { get; set; }

            public int Quantity { get; set; }
            public string GarantyName { get; set; }
            public bool Published { get; set; }
            public int DisplayOrder { get; set; }
            public string CombinatedWith { get; set; }
        }

        public partial record ProductEstimateShippingModel : EstimateShippingModel
        {
            public int ProductId { get; set; }
        }

        #endregion
    }
}