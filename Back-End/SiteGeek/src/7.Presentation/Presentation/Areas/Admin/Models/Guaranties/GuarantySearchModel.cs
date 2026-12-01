using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Guaranties
{
    public partial record GuarantySearchModel : BaseSearchModel
    {
        public int ParentId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchGuarantyName")]
        public string SearchGuarantyName { get; set; }
    }
}
