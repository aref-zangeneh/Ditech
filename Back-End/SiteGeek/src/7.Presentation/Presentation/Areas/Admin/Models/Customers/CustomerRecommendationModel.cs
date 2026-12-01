using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Customers
{
    public partial record CustomerRecommendationModel : BaseSiteGeekEntityModel
    {
        [SiteGeekResourceDisplayName("Admin.CustomerRecommendation.Fields.CustomerId")]
        public int CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerRecommendation.Fields.CustomerFullName")]
        public string CustomerFullName { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerRecommendation.Fields.CustomerPhoneNumber")]
        public string CustomerPhoneNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerRecommendation.Fields.Recommend")]
        public bool Recommend { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerRecommendation.Fields.CreatedOn")]
        public DateTime CreatedOn { get; set; }
    }
}
