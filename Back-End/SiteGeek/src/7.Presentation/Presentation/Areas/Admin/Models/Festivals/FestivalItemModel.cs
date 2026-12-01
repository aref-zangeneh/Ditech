using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Festivals
{
    public partial record FestivalItemModel : BaseSiteGeekEntityModel, ILocalizedModel<FestivalItemLocalizedModel>
    {
        public FestivalItemModel()
        {
            Locales = new List<FestivalItemLocalizedModel>();
        }

        [SiteGeekResourceDisplayName("Admin.FestivalItem.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.FestivalItem.Fields.Price")]
        public decimal Price { get; set; }

        [SiteGeekResourceDisplayName("Admin.FestivalItem.Fields.Gtin")]
        public string Gtin { get; set; }

        [SiteGeekResourceDisplayName("Admin.FestivalItem.Fields.ItemName")]
        public string ItemName { get; set; }

        [SiteGeekResourceDisplayName("Admin.FestivalItem.Fields.SKU")]
        public string SKU { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.GiftProducts.Fields.Product")]
        public string ProductName { get; set; }

        public IList<FestivalItemLocalizedModel> Locales { get; set; }

    }

    public partial record FestivalItemLocalizedModel : ILocalizedLocaleModel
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
