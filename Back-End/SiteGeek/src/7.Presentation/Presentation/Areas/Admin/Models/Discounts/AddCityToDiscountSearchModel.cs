using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a category search model to add to the discount
    /// </summary>
    public partial record AddCityToDiscountSearchModel : BaseSearchModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.SearchStateProvinces")]
        public string SearchStateProvinceName { get; set; }

        public int SearchProvinceId { get; set; }

        public IList<SelectListItem> ProvinceStates { get; set; }

        #endregion
    }
}