using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Common
{
    public partial record ContactUsModel : BaseSiteGeekModel
    {
        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("ContactUs.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("ContactUs.Subject")]
        public string Subject { get; set; }
        public bool SubjectEnabled { get; set; }

        [SiteGeekResourceDisplayName("ContactUs.Enquiry")]
        public string Enquiry { get; set; }

        [SiteGeekResourceDisplayName("ContactUs.FullName")]
        public string FullName { get; set; }

        public bool SuccessfullySent { get; set; }
        public string Result { get; set; }

        public bool DisplayCaptcha { get; set; }
    }
}