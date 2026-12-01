using Application.Authentication.Interfaces;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Models.MultiFactorAuthentication;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the multi-factor authentication method model factory implementation
    /// </summary>
    public partial class MultiFactorAuthenticationMethodModelFactory : IMultiFactorAuthenticationMethodModelFactory
    {
        #region Fields

        private readonly IMultiFactorAuthenticationService _multiFactorAuthenticationService;

        #endregion

        #region Ctor

        public MultiFactorAuthenticationMethodModelFactory(IMultiFactorAuthenticationService multiFactorAuthenticationService)
        {
            _multiFactorAuthenticationService = multiFactorAuthenticationService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare multi-factor authentication method search model
        /// </summary>
        /// <param name="searchModel">Multi-factor authentication method search model</param>
        /// <returns>Multi-factor authentication method search model</returns>
        public virtual MultiFactorAuthenticationMethodSearchModel PrepareMultiFactorAuthenticationMethodSearchModel(
            MultiFactorAuthenticationMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.SetGridPageSize();
            return searchModel;
        }

        /// <summary>
        /// Prepare paged multi-factor authentication method list model
        /// </summary>
        /// <param name="searchModel">Multi-factor authentication method search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the multi-factor authentication method list model
        /// </returns>
        public virtual async Task<MultiFactorAuthenticationMethodListModel>
            PrepareMultiFactorAuthenticationMethodListModelAsync(MultiFactorAuthenticationMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var methods = _multiFactorAuthenticationService.GetActiveMethods().ToList().ToPagedList(searchModel);

            var model = new MultiFactorAuthenticationMethodListModel().PrepareToGrid(searchModel, methods, () =>
            {
                return methods.Select(method =>
                {
                    var configUrl = method.GetType().GetMethod("GetConfigurationPageUrl") != null
                        ? (string)method.GetType().GetMethod("GetConfigurationPageUrl").Invoke(method, null)
                        : null;

                    return new MultiFactorAuthenticationMethodModel
                    {
                        FriendlyName = method.GetType().Name, // Replace with a real property if available
                        SystemName = method.GetType().Name,
                        DisplayOrder = 0, // Set appropriately if you have this info
                        IsActive = _multiFactorAuthenticationService.IsActive(method.GetType().Name),
                        ConfigurationUrl = configUrl,
                        LogoUrl = null // Set if available
                    };
                });
            });

            return model;
        }

        #endregion
    }
}
