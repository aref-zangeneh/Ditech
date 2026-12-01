using Framework.Models;

namespace Presentation.Models.Newsletter
{
    public partial record SubscriptionActivationModel : BaseSiteGeekModel
    {
        public string Result { get; set; }
    }
}