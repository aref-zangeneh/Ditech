using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer club model
    /// </summary>
    public partial record CustomerClubListItemModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.CustomerName")]
        public string CustomerName { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.OrderTotal")]
        public decimal OrderTotal { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.TotalItems")]
        public int TotalItems { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.DiscountValue")]
        public decimal DiscountValue { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.CreatedTime")]
        public string FormatedCreatedTime { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.WarehouseName")]
        public string WarehouseName { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.RecievedPoints")]
        public int RecievedPoints { get; set; }
        public string CustomerClubLevelName { get; set; }

        #endregion
    }
}