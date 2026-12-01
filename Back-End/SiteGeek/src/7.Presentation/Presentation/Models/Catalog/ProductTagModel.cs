using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record ProductTagModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public string SeName { get; set; }

        public int ProductCount { get; set; }
    }
}