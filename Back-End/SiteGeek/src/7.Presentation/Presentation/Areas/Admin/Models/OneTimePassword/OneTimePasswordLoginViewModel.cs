namespace Presentation.Areas.Admin.Models.OneTimePassword
{
    public class OneTimePasswordLoginViewModel
    {
        public string PhoneNumber { get; set; }
        public string Code { get; set; }
        public string ReturnUrl { get; set; }
        public string Step { get; set; } = "login"; // "login" or "verify"
    }
}