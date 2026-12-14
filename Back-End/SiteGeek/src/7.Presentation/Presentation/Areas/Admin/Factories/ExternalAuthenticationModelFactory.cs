using Framework.Models.Extensions;
using Presentation.Areas.Admin.Models.ExternalAuthentication;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Customers;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the external authentication method model factory implementation
    /// </summary>
    public partial class ExternalAuthenticationMethodModelFactory : IExternalAuthenticationMethodModelFactory
    {
        #region Fields

        private readonly ExternalAuthenticationSettings _externalAuthenticationSettings;

        #endregion

        #region Ctor

        public ExternalAuthenticationMethodModelFactory(ExternalAuthenticationSettings externalAuthenticationSettings)
        {
            _externalAuthenticationSettings = externalAuthenticationSettings;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare external authentication method search model
        /// </summary>
        public virtual ExternalAuthenticationMethodSearchModel PrepareExternalAuthenticationMethodSearchModel(
            ExternalAuthenticationMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.SetGridPageSize();
            return searchModel;
        }

        /// <summary>
        /// Prepare paged external authentication method list model
        /// </summary>
        public virtual async Task<ExternalAuthenticationMethodListModel> PrepareExternalAuthenticationMethodListModelAsync(
            ExternalAuthenticationMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var active = _externalAuthenticationSettings?.ActiveAuthenticationMethodSystemNames ?? new List<string>();
            const string otpSystemName = "ExternalAuth.OneTimePassword";
            var isOtpActive = active.Count == 0 || active.Contains(otpSystemName, StringComparer.OrdinalIgnoreCase);

            var methods = new List<ExternalAuthenticationMethodModel>
            {
                new ExternalAuthenticationMethodModel
                {
                    FriendlyName = "ورود و ثبت‌نام با رمز یک‌بارمصرف پیامکی (OTP)",
                    SystemName = otpSystemName,
                    DisplayOrder = 1,
                    IsActive = isOtpActive,
                    ConfigurationUrl = "/Admin/OneTimePassword/Configure"
                }
            }.ToPagedList(searchModel);

            var model = new ExternalAuthenticationMethodListModel().PrepareToGrid(searchModel, methods, () => methods);
            return await Task.FromResult(model);
        }

        #endregion
    }
}
