using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer search model
    /// </summary>
    public partial record CustomerClubSearchModel : BaseSearchModel
    {
        #region Ctor

        public CustomerClubSearchModel()
        {
            AvailableWarehouses = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchUsername")]
        public string SearchPhoneNumber { get; set; } = "";

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchFullName")]
        public string SearchName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.List.SearchCreatedFromUtc")]
        [UIHint("DateNullable")]
        public DateTime? SearchCreatedFromUtc { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.List.SearchCreatedToUtc")]
        [UIHint("DateNullable")]
        public DateTime? SearchCreatedToUtc { get; set; }
        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.WarehouseName")]
        public IList<int> SelectedWarehouseIds { get; set; }

        public IList<SelectListItem> AvailableWarehouses { get; set; }
        public IList<int> SelectedLevelIds { get; set; }

        #endregion
    }
}