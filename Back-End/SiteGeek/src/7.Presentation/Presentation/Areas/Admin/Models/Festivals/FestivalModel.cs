using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Models.Catalog;
using Presentation.Models.Media;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents an email account model
    /// </summary>
    public partial record FestivalModel : BaseSiteGeekEntityModel, IAclSupportedModel, ILocalizedModel<FestivalLocalizedModel>
    {
        public FestivalModel()
        {
            Locales = new List<FestivalLocalizedModel>();
            SelectedCustomerRoleIds = new List<int>();
            AvailableCustomerRoles = new List<SelectListItem>();
        }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.Name")]
        public string Name { get; set; }
        public bool IsTodaySale { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.Price")]
        public string Price { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.Descriptions")]
        public string Descriptions { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.StartDate")]
        public DateTime StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.EndDate")]
        public DateTime EndDate { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.PictureBannerId")]
        public int? PictureBannerId { get; set; }
        public string PictureBannerUrl { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.PictureRibonId")]
        public int? PictureRibonId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.ShowInHomePage")]
        public bool ShowInHomePage { get; set; }

        public string PictureRibonUrl { get; set; }

        public bool ProductFestival { get; set; } = false;

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.Published")]
        public bool Published { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.AclCustomerRoles")]
        public IList<int> SelectedCustomerRoleIds { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.SelectedCustomerRoleIdsForSms")]
        public IList<int> SelectedCustomerRoleIdsForSms { get; set; }
        public PictureModel PictureBannerModel { get; internal set; }
        public PictureModel PictureRibbonModel { get; internal set; }

        public CatalogProductsModel CatalogProductsModel { get; set; }

        public IList<SelectListItem> AvailableCustomerRoles { get; set; }
        public IList<SelectListItem> AvailableCustomerRolesForSms { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.IsFreeShipping")]
        public bool IsFreeShipping { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Festival.Fields.Deleted")]
        public bool Deleted { get; set; }
        public FestivalProductSearchModel FestivalProductSearchModel { get; set; }
        public IList<FestivalProductSearchModel> FestivalProductListModel { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.GiftProducts.Fields.Product")]
        public string ProductName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchCategory")]
        public int SearchCategoryId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchManufacturer")]
        public int SearchManufacturerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.Fields.Gtin")]
        public string Gtin { get; set; }

        public string Sku { get; set; }
        public string FestivalName { get; set; }
        public int ProductId { get; set; }
        public int FestivalId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.TextMessage")]
        public string TextMessage { get; set; }
        public string UrlRecord { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.SeName")]
        public string SeName { get; set; }

        public IList<FestivalLocalizedModel> Locales { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaTitle")]
        public string MetaTitle { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaDescription")]
        public string MetaDescription { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.GiftProducts.Fields.SMSPhonenumber")]
        public string SMSPhonenumbers { get; set; }

        public List<string> PhonenumbersFromExcel { get; set; }
    }

    public partial record FestivalLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaDescription")]
        public string MetaDescription { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaTitle")]
        public string MetaTitle { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.SeName")]
        public string SeName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.CategoryNote")]
        public string CategoryNote { get; set; }
    }
}