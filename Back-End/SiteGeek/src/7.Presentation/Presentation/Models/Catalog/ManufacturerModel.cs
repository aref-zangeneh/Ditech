using Framework.Models;
using Framework.Mvc.ModelBinding;
using Presentation.Models.Media;

namespace Presentation.Models.Catalog
{
    public partial record ManufacturerModel : BaseSiteGeekEntityModel
    {
        public ManufacturerModel()
        {
            PictureModel = new PictureModel();
            FeaturedProducts = new List<ProductOverviewModel>();
            CatalogProductsModel = new CatalogProductsModel();
        }

        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.Name")]
        public string Name { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.Description")]
        public string Description { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.MetaDescription")]
        public string MetaDescription { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.MetaTitle")]
        public string MetaTitle { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Manufacturers.Fields.SeName")]
        public string SeName { get; set; }
        public int SliderId { get; set; }
        public int ShortcutId { get; set; }
        public string ColorSet { get; set; }
        public PictureModel PictureModel { get; set; }
        public PictureModel LandingPictureModel { get; set; }


        public IList<ProductOverviewModel> FeaturedProducts { get; set; }

        public CatalogProductsModel CatalogProductsModel { get; set; }
    }
}