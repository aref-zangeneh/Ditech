using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public class DiscountByCustomerClubLevelModel
    {
        public DiscountByCustomerClubLevelModel()
        {
            AvailableCustomerClubLevels = new List<SelectListItem>();
        }

        [SiteGeekResourceDisplayName("Plugins.DiscountRules.CustomerClubLevels.Fields.CustomerClubLevel")]
        public int CustomerClubLevelId { get; set; }

        public int DiscountId { get; set; }

        public int RequirementId { get; set; }

        public IList<SelectListItem> AvailableCustomerClubLevels { get; set; }
    }
}
