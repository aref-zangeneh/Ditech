using Application.Authentication.Interfaces;
using Domain;
using Domain.Entities.Authentication.MultiFactor;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using Google.Authenticator;
using SharedKernel;
using SharedKernel.Caching;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;

namespace Application.Authentication.MultiFactor
{
    /// <summary>
    /// Represents Google Authenticator service
    /// </summary>
    public class GoogleAuthenticatorService : IGoogleAuthenticatorService
    {
        private readonly IRepository<GoogleAuthenticatorRecord> _repository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IWorkContext _workContext;
        private readonly GoogleAuthenticatorSettings _googleAuthenticatorSettings;
        private TwoFactorAuthenticator _twoFactorAuthenticator;

        public GoogleAuthenticatorService(
            IRepository<GoogleAuthenticatorRecord> repository,
            IStaticCacheManager staticCacheManager,
            IWorkContext workContext,
            GoogleAuthenticatorSettings googleAuthenticatorSettings)
        {
            _repository = repository;
            _staticCacheManager = staticCacheManager;
            _workContext = workContext;
            _googleAuthenticatorSettings = googleAuthenticatorSettings;
        }

        private TwoFactorAuthenticator TwoFactorAuthenticator => _twoFactorAuthenticator ??= new TwoFactorAuthenticator();

        protected async Task InsertConfigurationAsync(GoogleAuthenticatorRecord configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            await _repository.InsertAsync(configuration);
            await _staticCacheManager.RemoveByPrefixAsync(GoogleAuthenticatorDefaults.PrefixCacheKey);
        }

        protected async Task UpdateConfigurationAsync(GoogleAuthenticatorRecord configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            await _repository.UpdateAsync(configuration);
            await _staticCacheManager.RemoveByPrefixAsync(GoogleAuthenticatorDefaults.PrefixCacheKey);
        }

        public async Task DeleteConfigurationAsync(GoogleAuthenticatorRecord configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            await _repository.DeleteAsync(configuration);
            await _staticCacheManager.RemoveByPrefixAsync(GoogleAuthenticatorDefaults.PrefixCacheKey);
        }

        public async Task<GoogleAuthenticatorRecord> GetConfigurationByIdAsync(int configurationId)
        {
            if (configurationId == 0)
                return null;
            var cacheKey = new CacheKey(GoogleAuthenticatorDefaults.ConfigurationCacheKey, GoogleAuthenticatorDefaults.PrefixCacheKey).Create(o => o, configurationId);
            return await _staticCacheManager.GetAsync(cacheKey, async () =>
                await _repository.GetByIdAsync(configurationId));
        }

        public GoogleAuthenticatorRecord GetConfigurationByCustomerEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return null;
            var query = _repository.Table;
            return query.FirstOrDefault(record => record.Customer == email);
        }

        public async Task<IPagedList<GoogleAuthenticatorRecord>> GetPagedConfigurationsAsync(string email = null, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _repository.Table;
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(c => c.Customer.Contains(email));
            query = query.OrderBy(configuration => configuration.Id);
            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        public bool IsRegisteredCustomer(string customerEmail)
        {
            return GetConfigurationByCustomerEmail(customerEmail) != null;
        }

        public virtual async Task AddGoogleAuthenticatorAccountAsync(string customerEmail, string key)
        {
            var account = new GoogleAuthenticatorRecord
            {
                Customer = customerEmail,
                SecretKey = key,
            };
            await InsertConfigurationAsync(account);
        }

        public async Task UpdateGoogleAuthenticatorAccountAsync(string customerEmail, string key)
        {
            var account = GetConfigurationByCustomerEmail(customerEmail);
            if (account != null)
            {
                account.SecretKey = key;
                await UpdateConfigurationAsync(account);
            }
        }

        public async Task<SetupCode> GenerateSetupCode(string secretkey)
        {
            return TwoFactorAuthenticator.GenerateSetupCode(
                _googleAuthenticatorSettings.BusinessPrefix,
                (await _workContext.GetCurrentCustomerAsync()).Email,
                secretkey, false, _googleAuthenticatorSettings.QRPixelsPerModule);
        }

        public bool ValidateTwoFactorToken(string secretkey, string token)
        {
            return TwoFactorAuthenticator.ValidateTwoFactorPIN(secretkey, token);
        }
    }
}