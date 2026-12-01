using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record AdminHeaderLinksModel : BaseSiteGeekModel
    {
        public string ImpersonatedCustomerName { get; set; }
        public bool IsCustomerImpersonated { get; set; }
        public bool DisplayAdminLink { get; set; }
        public string EditPageUrl { get; set; }
    }
}