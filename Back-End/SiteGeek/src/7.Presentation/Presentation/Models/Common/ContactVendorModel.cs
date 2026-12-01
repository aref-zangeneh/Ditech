using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Common
{
    public partial record ContactVendorModel : BaseSiteGeekModel
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("ContactVendor.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("ContactVendor.Subject")]
        public string Subject { get; set; }
        public bool SubjectEnabled { get; set; }

        [SiteGeekResourceDisplayName("ContactVendor.Enquiry")]
        public string Enquiry { get; set; }

        [SiteGeekResourceDisplayName("ContactVendor.FullName")]
        public string FullName { get; set; }

        public bool SuccessfullySent { get; set; }
        public string Result { get; set; }

        public bool DisplayCaptcha { get; set; }
    }
}