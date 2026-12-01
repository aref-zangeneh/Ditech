using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer club model
    /// </summary>
    public partial record CustomerClubMainSettingsModel : BaseSiteGeekEntityModel
    {

        #region Properties
        [SiteGeekResourceDisplayName("Admin.CustomerClub.Setting.Active")]
        public bool Active { get; set; }
        [SiteGeekResourceDisplayName("Admin.CustomerClub.Setting.LoyalRoleSystemName")]
        public string LoyalRoleSystemName { get; set; }
        public bool LoyalRoleSystemNameShow { get; set; } = false;
        [SiteGeekResourceDisplayName("Admin.CustomerClub.Setting.CustomerClubProductId")]
        public int CustomerClubProductId { get; set; }
        public bool CustomerClubProductIdShow { get; set; } = false;
        [SiteGeekResourceDisplayName("Admin.CustomerClub.Setting.RegisterPoint")]
        public int RegisterPoint { get; set; }
        public bool RegisterPointShow { get; set; } = false;
        #endregion

    }
}