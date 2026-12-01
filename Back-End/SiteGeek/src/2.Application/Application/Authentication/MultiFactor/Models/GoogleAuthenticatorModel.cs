namespace Application.Authentication.MultiFactor.Models
{
    public class GoogleAuthenticatorModel
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public string SecretKey { get; set; }
    }
}