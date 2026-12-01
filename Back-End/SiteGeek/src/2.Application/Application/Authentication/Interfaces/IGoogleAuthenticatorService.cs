using Domain.Entities.Authentication.MultiFactor;
using Google.Authenticator;
using SharedKernel;

namespace Application.Authentication.Interfaces
{
    public interface IGoogleAuthenticatorService
    {
        Task<IPagedList<GoogleAuthenticatorRecord>> GetPagedConfigurationsAsync(string email = null, int pageIndex = 0, int pageSize = int.MaxValue);
        bool IsRegisteredCustomer(string customerEmail);
        Task AddGoogleAuthenticatorAccountAsync(string customerEmail, string key);
        Task UpdateGoogleAuthenticatorAccountAsync(string customerEmail, string key);
        Task<SetupCode> GenerateSetupCode(string secretkey);
        bool ValidateTwoFactorToken(string secretkey, string token);
        Task<GoogleAuthenticatorRecord> GetConfigurationByIdAsync(int configurationId);
        Task DeleteConfigurationAsync(GoogleAuthenticatorRecord configuration);
        GoogleAuthenticatorRecord GetConfigurationByCustomerEmail(string email);
    }
}