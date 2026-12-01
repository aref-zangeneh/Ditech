using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record RegisterResultModel : BaseSiteGeekModel
    {
        public string Result { get; set; }
        public string PhoneNumber { get; set; }
        public string ReturnUrl { get; set; }
        public string ValidationCode { get; set; }
        public int RegisterStateStep { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Password")]
        public string Password { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.ConfirmPassword")]
        public string ConfirmPassword { get; set; }
    }
}