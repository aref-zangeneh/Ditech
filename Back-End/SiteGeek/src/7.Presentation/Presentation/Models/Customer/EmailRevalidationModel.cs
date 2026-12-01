using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record EmailRevalidationModel : BaseSiteGeekModel
    {
        public string Result { get; set; }

        public string ReturnUrl { get; set; }
    }
}