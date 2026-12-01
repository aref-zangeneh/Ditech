using Framework.Models;
using Framework.Mvc.ModelBinding;
using SharedKernel.Enums;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Customer
{
    public partial record LoginModel : BaseSiteGeekModel
    {
        public bool CheckoutAsGuest { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Account.Login.Fields.Email")]
        public string Email { get; set; }

        public bool UsernamesEnabled { get; set; }

        public UserRegistrationType RegistrationType { get; set; }

        [SiteGeekResourceDisplayName("Account.Login.Fields.Username")]
        public string Username { get; set; }

        [DataType(DataType.Password)]
        [SiteGeekResourceDisplayName("Account.Login.Fields.Password")]
        public string Password { get; set; }

        [SiteGeekResourceDisplayName("Account.Login.Fields.RememberMe")]
        public bool RememberMe { get; set; }

        public bool DisplayCaptcha { get; set; }
    }
}