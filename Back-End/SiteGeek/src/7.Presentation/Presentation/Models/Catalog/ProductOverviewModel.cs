using Domain.Entities.Catalog.Enums;
using Framework.Models;
using Presentation.Models.Media;

namespace Presentation.Models.Catalog
{
    public partial record ProductOverviewModel : BaseSiteGeekEntityModel
    {
        public ProductOverviewModel()
        {
            ProductPrice = new ProductPriceModel();
            DefaultPictureModel = new PictureModel();
            ProductSpecificationModel = new ProductSpecificationModel();
            ReviewOverviewModel = new ProductReviewOverviewModel();
            PictureRibonModel = new PictureModel();
            SelectedCombination = new ProductSelectedCombinationModel();
        }
        public ProductSelectedCombinationModel SelectedCombination { get; set; }
        public bool DisableBuyButton { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string SeName { get; set; }
        public string LastCategoryName { get; set; }
        public string Sku { get; set; }
        public string Gtin { get; set; }
        public int CustomerClubPoint { get; set; }
        public List<ProductDetailsModel.ColorModel> Colors { get; set; }
        public ProductType ProductType { get; set; }
        public int[]? CategoryId { get; set; }
        public int StockQuantity { get; set; }
        public bool InStock { get; set; }
        public bool IsTodaySale { get; set; }
        public bool MarkAsNew { get; set; }
        public string SpecialOfferPrice { get; set; }
        public int WillReceivePoint { get; set; }

        //price
        public ProductPriceModel ProductPrice { get; set; }

        public bool CallForPrice { get; set; }
        //picture
        public PictureModel DefaultPictureModel { get; set; }
        ///ribon
        public PictureModel PictureRibonModel { get; set; }

        //specification attributes
        public ProductSpecificationModel ProductSpecificationModel { get; set; }

        /// <summary>
        /// For specification highlight
        /// </summary>
        public ProductSpecificationModel HighlightProductSpecificationModel { get; set; }
        //price
        public ProductReviewOverviewModel ReviewOverviewModel { get; set; }

        #region Nested Classes

        public partial record ProductPriceModel : BaseSiteGeekModel
        {
            public int ProductId { get; set; }
            public string PriceWithDiscount { get; set; }
            public decimal PriceWithDiscountValue { get; set; }
            public decimal DiscountPercentage { get; set; }
            public decimal DiscountAmount { get; set; }
            public string OldPrice { get; set; }
            public decimal OldPriceValue { get; set; }
            public string Price { get; set; }
            public decimal PriceValue { get; set; }
            /// <summary>
            /// PAngV baseprice (used in Germany)
            /// </summary>
            public string BasePricePAngV { get; set; }

            public bool DisableBuyButton { get; set; }
            public bool DisableWishlistButton { get; set; }
            public bool DisableAddToCompareListButton { get; set; }

            public bool AvailableForPreOrder { get; set; }
            public DateTime? PreOrderAvailabilityStartDateTimeUtc { get; set; }

            public bool IsRental { get; set; }

            public bool ForceRedirectionAfterAddingToCart { get; set; }

            /// <summary>
            /// A value indicating whether we should display tax/shipping info (used in Germany)
            /// </summary>
            public bool DisplayTaxShippingInfo { get; set; }
        }

        public partial record ProductSelectedCombinationModel
        {
            public int CombinationId { get; set; }
            public List<ProductSelectedAttributeValue> AttributeModel { get; set; }
        }
        public partial record ProductSelectedAttributeValue
        {
            public int ProductAttributeId { get; set; }
            public string ProductAttributeName { get; set; }
            public int ProductAttributeValueId { get; set; }
            public string ProductAttributeValueName { get; set; }
            public string ProductAttributeValueColorHex { get; set; }

        }
        #endregion
    }
}