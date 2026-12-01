using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record ProductsByTagModel : BaseSiteGeekEntityModel
    {
        public ProductsByTagModel()
        {
            CatalogProductsModel = new CatalogProductsModel();
        }

        public string TagName { get; set; }
        public string TagSeName { get; set; }

        public CatalogProductsModel CatalogProductsModel { get; set; }
    }
}