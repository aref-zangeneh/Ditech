using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents an festival product search model
    /// </summary>
    public partial record FestivalProductSearchModel : BaseSearchModel
    {
        #region Ctor

        public FestivalProductSearchModel()
        {
            AvailableCategories = new List<SelectListItem>();
            AvailableManufacturers = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        public int FestivalId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchFestivalName")]
        public string FestivalName { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchProductId")]
        public int ProductId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchProductName")]
        public string ProductName { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchCategory")]
        public int SearchCategoryId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.SearchManufacturer")]
        public int SearchManufacturerId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Products.List.GoDirectlyToSku")]
        public string Sku { get; set; }

        public IList<SelectListItem> AvailableCategories { get; set; }
        public IList<SelectListItem> AvailableManufacturers { get; set; }


        #endregion
    }
}