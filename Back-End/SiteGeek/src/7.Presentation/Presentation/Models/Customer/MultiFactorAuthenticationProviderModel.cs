using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record MultiFactorAuthenticationProviderModel : BaseSiteGeekEntityModel
    {
        public bool Selected { get; set; }

        public string Name { get; set; }

        public string SystemName { get; set; }

        public string LogoUrl { get; set; }

        public string Description { get; set; }

        public string ViewComponentName { get; set; }
    }
}
