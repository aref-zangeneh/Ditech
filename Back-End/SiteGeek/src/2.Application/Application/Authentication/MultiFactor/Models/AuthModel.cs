namespace Application.Authentication.MultiFactor.Models
{
    public class AuthModel
    {
        public string Token { get; set; }
        public string SecretKey { get; set; }
        public string QrCodeImageUrl { get; set; }
        public string ManualEntryQrCode { get; set; }
        public string Account { get; set; }
    }
}