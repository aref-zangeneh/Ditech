using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record ExternalAuthenticationMethodModel : BaseSiteGeekModel
    {
        public string ViewComponentName { get; set; }
    }
}