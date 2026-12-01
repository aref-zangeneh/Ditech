namespace Presentation.Factories
{
    /// <summary>
    /// Represents the external authentication model factory
    /// </summary>
    public partial class ExternalAuthenticationModelFactory : IExternalAuthenticationModelFactory
    {
        //#region Fields

        //private readonly IAuthenticationMet _authenticationPluginManager;
        //private readonly IStoreContext _storeContext;
        //private readonly IWorkContext _workContext;

        //#endregion

        //#region Ctor

        //public ExternalAuthenticationModelFactory(IAuthenticationPluginManager authenticationPluginManager,
        //    IStoreContext storeContext,
        //    IWorkContext workContext)
        //{
        //    _authenticationPluginManager = authenticationPluginManager;
        //    _storeContext = storeContext;
        //    _workContext = workContext;
        //}

        //#endregion

        //#region Methods

        ///// <summary>
        ///// Prepare the external authentication method model
        ///// </summary>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the list of the external authentication method model
        ///// </returns>
        //public virtual async Task<List<ExternalAuthenticationMethodModel>> PrepareExternalMethodsModelAsync()
        //{
        //    return (await _authenticationPluginManager
        //        .LoadActivePluginsAsync(await _workContext.GetCurrentCustomerAsync(), (await _storeContext.GetCurrentStoreAsync()).Id))
        //        .Select(authenticationMethod => new ExternalAuthenticationMethodModel
        //        {
        //            ViewComponentName = authenticationMethod.GetPublicViewComponentName()
        //        })
        //        .ToList();
        //}

        //#endregion
    }
}