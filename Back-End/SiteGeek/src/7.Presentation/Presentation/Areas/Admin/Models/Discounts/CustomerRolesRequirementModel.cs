using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public class CustomerRolesRequirementModel
    {
        public CustomerRolesRequirementModel()
        {
            AvailableCustomerRoles = new List<SelectListItem>();
        }

        [SiteGeekResourceDisplayName("Plugins.DiscountRules.CustomerRoles.Fields.CustomerRole")]
        public int CustomerRoleId { get; set; }
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        public IList<SelectListItem> AvailableCustomerRoles { get; set; }
    }
}