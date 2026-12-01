using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a category model
    /// </summary>
    public partial record CategoryModel : BaseSiteGeekEntityModel, IAclSupportedModel, IDiscountSupportedModel,
        ILocalizedModel<CategoryLocalizedModel>, IStoreMappingSupportedModel
    {
        #region Ctor

        public CategoryModel()
        {
            if (PageSize < 1)
            {
                PageSize = 5;
            }

            Locales = new List<CategoryLocalizedModel>();
            AvailableCategoryTemplates = new List<SelectListItem>();
            AvailableCategories = new List<SelectListItem>();
            AvailableDiscounts = new List<SelectListItem>();
            SelectedDiscountIds = new List<int>();

            SelectedCustomerRoleIds = new List<int>();
            AvailableCustomerRoles = new List<SelectListItem>();

            SelectedStoreIds = new List<int>();
            AvailableStores = new List<SelectListItem>();

            CategoryProductSearchModel = new CategoryProductSearchModel();
            AttributeCategorySearchModel = new AttributeCategorySearchModel();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.CategoryNote")]
        public string CategoryNote { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.AdminComment")]
        public string AdminComment { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.CategoryTemplate")]
        public int CategoryTemplateId { get; set; }
        public IList<SelectListItem> AvailableCategoryTemplates { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaDescription")]
        public string MetaDescription { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.MetaTitle")]
        public string MetaTitle { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.SeName")]
        public string SeName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Parent")]
        public int ParentCategoryId { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Picture")]
        public int PictureId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.PageSize")]
        public int PageSize { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.AllowCustomersToSelectPageSize")]
        public bool AllowCustomersToSelectPageSize { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Showinhomepagemidsection")]
        public bool ShowInHomepageMidSection { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Showinhomepagetopsection")]
        public bool ShowInHomepageTopSection { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Showinhomepagebuttomsection")]
        public bool ShowInHomepageButtomSection { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Showinhomepageheadersection")]
        public bool ShowInHomepageHeaderSection { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.ShowAsProductCategoryTop")]
        public bool ShowAsProductCategoryTop { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.ShowAsProductCategoryBottom")]
        public bool ShowAsProductCategoryBottom { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.PageSizeOptions")]
        public string PageSizeOptions { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.PriceRangeFiltering")]
        public bool PriceRangeFiltering { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.PriceFrom")]
        public decimal PriceFrom { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.PriceTo")]
        public decimal PriceTo { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.ManuallyPriceRange")]
        public bool ManuallyPriceRange { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.ShowOnHomepage")]
        public bool ShowOnHomepage { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.IncludeInTopMenu")]
        public bool IncludeInTopMenu { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Published")]
        public bool Published { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Deleted")]
        public bool Deleted { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        public IList<CategoryLocalizedModel> Locales { get; set; }

        public string Breadcrumb { get; set; } = string.Empty;

        //ACL (customer roles)
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.AclCustomerRoles")]
        public IList<int> SelectedCustomerRoleIds { get; set; }
        public IList<SelectListItem> AvailableCustomerRoles { get; set; }

        //store mapping
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.LimitedToStores")]
        public IList<int> SelectedStoreIds { get; set; }
        public IList<SelectListItem> AvailableStores { get; set; }

        public IList<SelectListItem> AvailableCategories { get; set; }

        //discounts
        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.Discounts")]
        public IList<int> SelectedDiscountIds { get; set; }
        public IList<SelectListItem> AvailableDiscounts { get; set; }

        public CategoryProductSearchModel CategoryProductSearchModel { get; set; }
        public AttributeCategorySearchModel AttributeCategorySearchModel { get; set; }

        public string PrimaryStoreCurrencyCode { get; set; } = string.Empty;

        public SpecificationAttributeGroupListModel SpecificationAttributeGroupListModel { get; set; } = new();

        [SiteGeekResourceDisplayName("Admin.Catalog.CustomerClubPoint")]
        public int CustomerClubPoint { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.SliderId")]
        public int SliderId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.ShortcutId")]
        public int ShortcutId { get; set; }
        #endregion
    }

    public partial record CategoryLocalizedModel : ILocalizedLocaleModel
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