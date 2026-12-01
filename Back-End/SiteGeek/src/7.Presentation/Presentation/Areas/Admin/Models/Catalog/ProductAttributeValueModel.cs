using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product attribute value model
    /// </summary>
    public partial record ProductAttributeValueModel : BaseSiteGeekEntityModel, ILocalizedModel<ProductAttributeValueLocalizedModel>
    {
        #region Ctor

        public ProductAttributeValueModel()
        {
            ProductPictureModels = new List<ProductPictureModel>();
            Locales = new List<ProductAttributeValueLocalizedModel>();
            Colors = new List<SelectListItem>();
            AvailableGuaranties = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        public int ProductAttributeMappingId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AttributeValueType")]
        public int AttributeValueTypeId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Guaranty")]
        public int? GuarantyId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.GuarantyName")]
        public string GuarantyName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.PartNumber")]
        public string Gtin { get; set; }

        public IList<SelectListItem> AvailableGuaranties { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AttributeValueType")]
        public string AttributeValueTypeName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct")]
        public int AssociatedProductId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct")]
        public string AssociatedProductName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.ColorSquaresRgb")]
        public string ColorSquaresRgb { get; set; }

        public bool DisplayColorSquaresRgb { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.ImageSquaresPicture")]
        [UIHint("Picture")]
        public int ImageSquaresPictureId { get; set; }

        public bool DisplayImageSquaresPicture { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.PriceAdjustment")]
        public decimal PriceAdjustment { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.OldPriceAdjustment")]
        public decimal OldPriceAdjustment { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.PriceAdjustment")]
        //used only on the values list page
        public string PriceAdjustmentStr { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.PriceAdjustmentUsePercentage")]
        public bool PriceAdjustmentUsePercentage { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.WeightAdjustment")]
        public decimal WeightAdjustment { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.WeightAdjustment")]
        //used only on the values list page
        public string WeightAdjustmentStr { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Cost")]
        public decimal Cost { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.CustomerEntersQty")]
        public bool CustomerEntersQty { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Quantity")]
        public int Quantity { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.IsPreSelected")]
        public bool IsPreSelected { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.IsPublished")]
        public bool IsPublished { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Picture")]
        public int PictureId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Picture")]
        public string PictureThumbnailUrl { get; set; }
        public IList<ProductPictureModel> ProductPictureModels { get; set; }

        public IList<ProductAttributeValueLocalizedModel> Locales { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.TadbirCode")]
        public string TadbirCode { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Warranty")]
        public string Warranty { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.MainProductModel")]
        public string MainProductName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Colors")]
        public List<SelectListItem> Colors { get; set; }

        #endregion
    }

    public partial record ProductAttributeValueLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.Name")]
        public string Name { get; set; }
    }
}