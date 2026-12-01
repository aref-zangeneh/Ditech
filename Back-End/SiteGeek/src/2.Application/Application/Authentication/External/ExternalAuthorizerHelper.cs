using Microsoft.AspNetCore.Http;
using SharedKernel.Defaults;
using SharedKernel.Http.Extensions;
using SharedKernel.Infrastructure;


namespace Application.Authentication.External;

/// <summary>
/// External authorizer helper
/// </summary>
public static partial class ExternalAuthorizerHelper
{
    #region Methods

    /// <summary>
    /// Add error
    /// </summary>
    /// <param name="error">Error</param>
    public static void AddErrorsToDisplay(string error)
    {
        var session = EngineContext.Current.Resolve<IHttpContextAccessor>().HttpContext.Session;
        var errors = session.Get<IList<string>>(SiteGeekAuthenticationDefaults.ExternalAuthenticationErrorsSessionKey) ?? new List<string>();
        errors.Add(error);
        session.SetAsync(SiteGeekAuthenticationDefaults.ExternalAuthenticationErrorsSessionKey, errors);
    }

    /// <summary>
    /// Retrieve errors to display
    /// </summary>
    /// <returns>Errors</returns>
    public static IList<string> RetrieveErrorsToDisplay()
    {
        var session = EngineContext.Current.Resolve<IHttpContextAccessor>().HttpContext.Session;
        var errors = session.Get<IList<string>>(SiteGeekAuthenticationDefaults.ExternalAuthenticationErrorsSessionKey);

        if (errors != null)
            session.Remove(SiteGeekAuthenticationDefaults.ExternalAuthenticationErrorsSessionKey);

        return errors;
    }

    #endregion
}
