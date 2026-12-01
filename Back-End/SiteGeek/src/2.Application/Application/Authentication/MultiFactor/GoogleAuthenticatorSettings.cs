using SharedKernel.Configuration;

namespace Application.Authentication.MultiFactor
{
    public class GoogleAuthenticatorSettings : ISettings
    {
        public string BusinessPrefix { get; set; }
        public int QRPixelsPerModule { get; set; }
    }
}