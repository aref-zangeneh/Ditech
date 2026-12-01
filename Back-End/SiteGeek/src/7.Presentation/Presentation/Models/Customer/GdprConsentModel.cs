using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record GdprConsentModel : BaseSiteGeekEntityModel
    {
        public string Message { get; set; }

        public bool IsRequired { get; set; }

        public string RequiredMessage { get; set; }

        public bool Accepted { get; set; }
    }
}