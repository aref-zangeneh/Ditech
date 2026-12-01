using Framework.Mvc.ModelBinding;

namespace Framework.Models.Customer;

public class ConfirmSMSModel
{
    [SiteGeekResourceDisplayName("Account.PasswordRecovery.SMS")]
    public string ConfirmSMSode { get; set; }
    public string ErrorMessage { get; set; }
}
