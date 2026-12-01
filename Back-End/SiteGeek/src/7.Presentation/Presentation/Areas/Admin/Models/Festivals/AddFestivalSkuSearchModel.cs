using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents a related product search model to add to the product
    /// </summary>
    public partial record AddFestivalSkuSearchModel : BaseSearchModel
    {
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchSku")]
        public string SearchSku { get; set; }
    }
}