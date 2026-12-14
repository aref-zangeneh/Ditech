using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Models.Festivals;
using Presentation.Areas.Admin.Models.Settings;

namespace Presentation.Areas.Admin.Models.Catalog
{
    public partial record ProductModel : BaseSiteGeekEntityModel,
        IAclSupportedModel, IDiscountSupportedModel, ILocalizedModel<ProductLocalizedModel>, IStoreMappingSupportedModel
    {
        public ProductModel()
        {
            ProductPictureModels = new List<ProductPictureModel>();
            Locales = new List<ProductLocalizedModel>();
            CopyProductModel = new CopyProductModel();
            AddPictureModel = new ProductPictureModel();
            ProductWarehouseInventoryModels = new List<ProductWarehouseInventoryModel>();
            ProductEditorSettingsModel = new ProductEditorSettingsModel();
            StockQuantityHistory = new StockQuantityHistoryModel();

            AvailableBasepriceUnits = new List<SelectListItem>();
            AvailableBasepriceBaseUnits = new List<SelectListItem>();
            AvailableProductTemplates = new List<SelectListItem>();
            AvailableTaxCategories = new List<SelectListItem>();
            AvailableDeliveryDates = new List<SelectListItem>();
            AvailableProductAvailabilityRanges = new List<SelectListItem>();
            AvailableWarehouses = new List<SelectListItem>();
            ProductsTypesSupportedByProductTemplates = new Dictionary<int, IList<SelectListItem>>();

            AvailableVendors = new List<SelectListItem>();

            SelectedStoreIds = new List<int>();
            AvailableStores = new List<SelectListItem>();

            SelectedManufacturerIds = new List<int>();
            AvailableManufacturers = new List<SelectListItem>();

            SelectedCategoryIds = new List<int>();
            AvailableCategories = new List<SelectListItem>();
            AvailableGuaranties = new List<SelectListItem>();

            SelectedCustomerRoleIds = new List<int>();
            AvailableCustomerRoles = new List<SelectListItem>();

            SelectedDiscountIds = new List<int>();
            AvailableDiscounts = new List<SelectListItem>();

            RelatedProductSearchModel = new RelatedProductSearchModel();
            GiftProductSearchModel = new GiftProductSearchModel();
            CrossSellProductSearchModel = new CrossSellProductSearchModel();
            AssociatedProductSearchModel = new AssociatedProductSearchModel();
            ProductPictureSearchModel = new ProductPictureSearchModel();
            ProductSpecificationAttributeSearchModel = new ProductSpecificationAttributeSearchModel();
            ProductOrderSearchModel = new ProductOrderSearchModel();
            TierPriceSearchModel = new TierPriceSearchModel();
            FestivalProductSearchModel = new FestivalProductSearchModel();
            StockQuantityHistorySearchModel = new StockQuantityHistorySearchModel();
            ProductAttributeMappingSearchModel = new ProductAttributeMappingSearchModel();
            ProductAttributeCombinationSearchModel = new ProductAttributeCombinationSearchModel();
            BaseProductAttributeMapping = new ProductAttributeMappingModel();
            FestivalModel = new FestivalModel();
            ProductCustomerRecommendationSearchModel = new ProductCustomerRecommendationSearchModel();
        }

        // -----------  IMPORTANT: Non-bindable models ---------------

        [BindNever] public ProductPictureSearchModel ProductPictureSearchModel { get; set; }
        [BindNever] public ProductSpecificationAttributeSearchModel ProductSpecificationAttributeSearchModel { get; set; }
        [BindNever] public ProductOrderSearchModel ProductOrderSearchModel { get; set; }
        [BindNever] public RelatedProductSearchModel RelatedProductSearchModel { get; set; }
        [BindNever] public GiftProductSearchModel GiftProductSearchModel { get; set; }
        [BindNever] public CrossSellProductSearchModel CrossSellProductSearchModel { get; set; }
        [BindNever] public AssociatedProductSearchModel AssociatedProductSearchModel { get; set; }
        [BindNever] public TierPriceSearchModel TierPriceSearchModel { get; set; }
        [BindNever] public FestivalProductSearchModel FestivalProductSearchModel { get; set; }
        [BindNever] public StockQuantityHistorySearchModel StockQuantityHistorySearchModel { get; set; }
        [BindNever] public ProductAttributeMappingSearchModel ProductAttributeMappingSearchModel { get; set; }
        [BindNever] public ProductAttributeCombinationSearchModel ProductAttributeCombinationSearchModel { get; set; }
        [BindNever] public ProductCustomerRecommendationSearchModel ProductCustomerRecommendationSearchModel { get; set; }

        [BindNever] public FestivalModel FestivalModel { get; set; }
        [BindNever] public CopyProductModel CopyProductModel { get; set; }
        [BindNever] public IList<ProductPictureModel> ProductPictureModels { get; set; }
        [BindNever] public IList<ProductWarehouseInventoryModel> ProductWarehouseInventoryModels { get; set; }

        [BindNever] public ProductEditorSettingsModel ProductEditorSettingsModel { get; set; }
        [BindNever] public StockQuantityHistoryModel StockQuantityHistory { get; set; }
        [BindNever] public ProductAttributeMappingModel BaseProductAttributeMapping { get; set; }

        [BindNever] public IList<ProductLocalizedModel> Locales { get; set; }
        [BindNever] public IList<SelectListItem> AvailableCategories { get; set; }
        [BindNever] public IList<SelectListItem> AvailableManufacturers { get; set; }
        [BindNever] public IList<SelectListItem> AvailableVendors { get; set; }
        [BindNever] public IList<SelectListItem> AvailableDiscounts { get; set; }
        [BindNever] public IList<SelectListItem> AvailableCustomerRoles { get; set; }
        [BindNever] public IList<SelectListItem> AvailableStores { get; set; }
        [BindNever] public IList<SelectListItem> AvailableProductTemplates { get; set; }
        [BindNever] public IList<SelectListItem> AvailableDeliveryDates { get; set; }
        [BindNever] public IList<SelectListItem> AvailableTaxCategories { get; set; }
        [BindNever] public IList<SelectListItem> AvailableProductAvailabilityRanges { get; set; }
        [BindNever] public IList<SelectListItem> AvailableWarehouses { get; set; }
        [BindNever] public IList<SelectListItem> AvailableBasepriceUnits { get; set; }
        [BindNever] public IList<SelectListItem> AvailableBasepriceBaseUnits { get; set; }
        [BindNever] public IList<SelectListItem> AvailableGuaranties { get; set; }

        [BindNever] public Dictionary<int, IList<SelectListItem>> ProductsTypesSupportedByProductTemplates { get; set; }

        // ---------------- Normal bindable properties (your real fields) ------------------

        public string CombinationProductNameSearch { get; set; } = string.Empty;

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.PictureThumbnailUrl")]
        public string PictureThumbnailUrl { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductType")]
        public int ProductTypeId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductType")]
        public string ProductTypeName { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AssociatedToProductName")]
        public int AssociatedToProductId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AssociatedToProductName")]
        public string AssociatedToProductName { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.VisibleIndividually")]
        public bool VisibleIndividually { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductTemplate")]
        public int ProductTemplateId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Name")]
        public string Name { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ItemName")]
        public string ItemName { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ShortDescription")]
        public string ShortDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.FullDescription")]
        public string FullDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.AdminComment")]
        public string AdminComment { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.ShowOnHomepage")]
        public bool ShowOnHomepage { get; set; }
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.MetaKeywords")]
        public string MetaKeywords { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.MetaDescription")]
        public string MetaDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.MetaCanonical")]
        public string MetaCanonical { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.MetaTitle")]
        public string MetaTitle { get; set; } = string.Empty;

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Vendor")]
        public int VendorId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SeName")]
        public string SeName { get; set; } = string.Empty;

        //specification attributes
        public bool HasAvailableSpecificationAttributes { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Consumable")]
        public bool State { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AllowCustomerReviews")]
        public bool AllowCustomerReviews { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductTags")]
        public string ProductTags { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.InitialProductTags")]
        public string InitialProductTags { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsCombination")]
        public bool IsCombination { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Sku")]
        public string Sku { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ManufacturerPartNumber")]
        public string ManufacturerPartNumber { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Color")]
        public string Color { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Gtin")]
        public virtual string Gtin { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsGiftCard")]
        public bool IsGiftCard { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.GiftCardTypeId")]
        public int GiftCardTypeId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.OverriddenGiftCardAmount")]
        public decimal? OverriddenGiftCardAmount { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RequireOtherProducts")]
        public bool RequireOtherProducts { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RequiredProductIds")]
        public string RequiredProductIds { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AutomaticallyAddRequiredProducts")]
        public bool AutomaticallyAddRequiredProducts { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsDownload")]
        public bool IsDownload { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DownloadId")]
        public int DownloadId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.UnlimitedDownloads")]
        public bool UnlimitedDownloads { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MaxNumberOfDownloads")]
        public int MaxNumberOfDownloads { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DownloadExpirationDays")]
        public int? DownloadExpirationDays { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DownloadActivationTypeId")]
        public int DownloadActivationTypeId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.HasSampleDownload")]
        public bool HasSampleDownload { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SampleDownloadId")]
        public int SampleDownloadId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.HasUserAgreement")]
        public bool HasUserAgreement { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.UserAgreementText")]
        public string UserAgreementText { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsRecurring")]
        public bool IsRecurring { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RecurringCycleLength")]
        public int RecurringCycleLength { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RecurringCyclePeriodId")]
        public int RecurringCyclePeriodId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RecurringTotalCycles")]
        public int RecurringTotalCycles { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsRental")]
        public bool IsRental { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RentalPriceLength")]
        public int RentalPriceLength { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.RentalPricePeriodId")]
        public int RentalPricePeriodId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsShipEnabled")]
        public bool IsShipEnabled { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsFreeShipping")]
        public bool IsFreeShipping { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ShipSeparately")]
        public bool ShipSeparately { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AdditionalShippingCharge")]
        public decimal AdditionalShippingCharge { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DeliveryDateId")]
        public int DeliveryDateId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsTaxExempt")]
        public bool IsTaxExempt { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.TaxCategoryId")]
        public int TaxCategoryId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.IsTelecommunicationsOrBroadcastingOrElectronicServices")]
        public bool IsTelecommunicationsOrBroadcastingOrElectronicServices { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ManageInventoryMethodId")]
        public int ManageInventoryMethodId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductAvailabilityRangeId")]
        public int ProductAvailabilityRangeId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.UseMultipleWarehouses")]
        public bool UseMultipleWarehouses { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.WarehouseId")]
        public int WarehouseId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.GuarantyId")]
        public int? GuarantyId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.StockQuantity")]
        public int StockQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.LastStockQuantity")]
        public int LastStockQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.StockQuantityStr")]
        public string StockQuantityStr { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DisplayStockAvailability")]
        public bool DisplayStockAvailability { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DisplayStockQuantity")]
        public bool DisplayStockQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MinStockQuantity")]
        public int MinStockQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.LowStockActivityId")]
        public int LowStockActivityId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.NotifyAdminForQuantityBelow")]
        public int NotifyAdminForQuantityBelow { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BackorderModeId")]
        public int BackorderModeId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AllowBackInStockSubscriptions")]
        public bool AllowBackInStockSubscriptions { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.OrderMinimumQuantity")]
        public int OrderMinimumQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.OrderMaximumQuantity")]
        public int OrderMaximumQuantity { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AllowedQuantities")]
        public string AllowedQuantities { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AllowAddingOnlyExistingAttributeCombinations")]
        public bool AllowAddingOnlyExistingAttributeCombinations { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.NotReturnable")]
        public bool NotReturnable { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DisableBuyButton")]
        public bool DisableBuyButton { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DisableWishlistButton")]
        public bool DisableWishlistButton { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AvailableForPreOrder")]
        public bool AvailableForPreOrder { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.PreOrderAvailabilityStartDateTimeUtc")]
        public DateTime? PreOrderAvailabilityStartDateTimeUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.CallForPrice")]
        public bool CallForPrice { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Price")]
        public decimal Price { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.OldPrice")]
        public decimal OldPrice { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ProductCost")]
        public decimal ProductCost { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.CustomerEntersPrice")]
        public bool CustomerEntersPrice { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MinimumCustomerEnteredPrice")]
        public decimal MinimumCustomerEnteredPrice { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MaximumCustomerEnteredPrice")]
        public decimal MaximumCustomerEnteredPrice { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BasepriceEnabled")]
        public bool BasepriceEnabled { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BasepriceAmount")]
        public decimal BasepriceAmount { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BasepriceUnitId")]
        public int BasepriceUnitId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BasepriceBaseAmount")]
        public decimal BasepriceBaseAmount { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BasepriceBaseUnitId")]
        public int BasepriceBaseUnitId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MarkAsNew")]
        public bool MarkAsNew { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MarkAsNewStartDateTimeUtc")]
        public DateTime? MarkAsNewStartDateTimeUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MarkAsNewEndDateTimeUtc")]
        public DateTime? MarkAsNewEndDateTimeUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Weight")]
        public decimal Weight { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Length")]
        public decimal Length { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Width")]
        public decimal Width { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Height")]
        public decimal Height { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AvailableStartDateTimeUtc")]
        public DateTime? AvailableStartDateTimeUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AvailableEndDateTimeUtc")]
        public DateTime? AvailableEndDateTimeUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }
        [SiteGeekResourceDisplayName("admin.catalog.products.fields.Published")]
        public bool Published { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.PrimaryStoreCurrencyCode")]
        public string PrimaryStoreCurrencyCode { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BaseDimensionIn")]
        public string BaseDimensionIn { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.BaseWeightIn")]
        public string BaseWeightIn { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedCustomerRoleIds")]
        public IList<int> SelectedCustomerRoleIds { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedStoreIds")]
        public IList<int> SelectedStoreIds { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedCategoryIds")]
        public IList<int> SelectedCategoryIds { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedManufacturerIds")]
        public IList<int> SelectedManufacturerIds { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedDiscountIds")]
        public IList<int> SelectedDiscountIds { get; set; }

        public bool IsLoggedInAsVendor { get; set; }

        public ProductPictureModel AddPictureModel { get; set; }

        public List<SelectListItem> Colors { get; set; }

        public bool ProductAttributesExist { get; set; }
        public bool CanCreateCombinations { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.CreatedOn")]
        public string CreatedOn { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.UpdatedOn")]
        public string UpdatedOn { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.CustomerClubPoint")]
        public int CustomerClubPoint { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SearchRecommend")]
        public int SearchRecommend { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.TotalRecommendedCount")]
        public int TotalRecommendedCount { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.TotalNotRecommendedCount")]
        public int TotalNotRecommendedCount { get; set; }
    }



    public partial record ProductLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Name")]
        public string Name { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.ShortDescription")]
        public string ShortDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.FullDescription")]
        public string FullDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MetaDescription")]
        public string MetaDescription { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MetaCanonical")]
        public string MetaCanonical { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.MetaTitle")]
        public string MetaTitle { get; set; } = string.Empty;
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SeName")]
        public string SeName { get; set; } = string.Empty;
    }
}
