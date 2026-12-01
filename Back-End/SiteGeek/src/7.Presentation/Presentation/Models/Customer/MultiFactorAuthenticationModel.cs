using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record MultiFactorAuthenticationModel : BaseSiteGeekModel
    {
        public MultiFactorAuthenticationModel()
        {
            Providers = new List<MultiFactorAuthenticationProviderModel>();
        }

        [SiteGeekResourceDisplayName("Account.MultiFactorAuthentication.Fields.IsEnabled")]
        public bool IsEnabled { get; set; }

        public List<MultiFactorAuthenticationProviderModel> Providers { get; set; }

        public string Message { get; set; }

    }
}
