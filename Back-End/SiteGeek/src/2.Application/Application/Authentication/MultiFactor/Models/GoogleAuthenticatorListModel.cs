namespace Application.Authentication.MultiFactor.Models
{
    public class GoogleAuthenticatorListModel
    {
        public string Customer { get; set; }
        public string SecretKey { get; set; }
    }
}