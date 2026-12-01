using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a product search model to add to the discount
    /// </summary>
    public partial record AddSkuToDiscountSearchModel : BaseSearchModel
    {
        #region Properties
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchSku")]
        public string SearchSku { get; set; }
        #endregion
    }
}