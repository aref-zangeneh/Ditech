using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record AccountActivationModel : BaseSiteGeekModel
    {
        public string Result { get; set; }

        public string ReturnUrl { get; set; }
    }
}