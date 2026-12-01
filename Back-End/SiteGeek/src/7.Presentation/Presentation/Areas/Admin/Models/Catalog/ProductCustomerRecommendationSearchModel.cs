using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Catalog
{
    public partial record ProductCustomerRecommendationSearchModel : BaseSearchModel
    {

        #region Ctor

        public ProductCustomerRecommendationSearchModel()
        {
            AvailableRecommendedOptions = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Catalog.CustomerRecommendations.List.ProductId")]
        public int ProductId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.CustomerRecommendations.List.Recommend")]
        public int SearchRecommend { get; set; }

        public IList<SelectListItem> AvailableRecommendedOptions { get; set; }


        #endregion
    }
}
