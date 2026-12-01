using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record CategoryProductOverviewModel : BaseSiteGeekEntityModel
    {
        public string CategoryName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryPageURL { get; set; }
        public List<ProductOverviewModel> Products { get; set; }

    }
}