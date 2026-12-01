using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Guaranties
{
    public partial record GuarantyModel : BaseSiteGeekEntityModel
    {
        [SiteGeekResourceDisplayName("Admin.Catalog.Garanties.Fields.Name")]
        public string Name { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Garanties.Fields.LogoUrl")]
        public string LogoUrl { get; set; }
        public int DisplayOrder { get; set; }
    }
}
