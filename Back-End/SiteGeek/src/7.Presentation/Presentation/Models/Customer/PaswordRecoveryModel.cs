using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record PasswordRecoveryModel : BaseSiteGeekModel
    {
        //[DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Account.PasswordRecovery.Email")]
        public string Username { get; set; }

        public string Result { get; set; }

        public bool DisplayCaptcha { get; set; }
        public bool IsCodeSent { get; set; }
        public string Code { get; set; }
        public int RemainingTime { get; set; }
        //public int? RecoveryMethod { get; set; }
        public bool SendVerificationAgainrecovery { get; set; }
    }
}