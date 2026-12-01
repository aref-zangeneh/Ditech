using Application.Localization.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using SharedKernel.Infrastructure;
using System.Globalization;

namespace Framework.Globalization;

/// <summary>
/// Custom culture provider that determines the request culture from the Accept-Language header,
/// and matches it against the supported languages in the system.
/// </summary>
public class SiteGeekAcceptLanguageHeaderRequestCultureProvider : RequestCultureProvider
{
    /// <summary>
    /// Determines the culture result based on the Accept-Language header.
    /// </summary>
    /// <param name="httpContext">The current HTTP context</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the determined <see cref="ProviderCultureResult"/> or null if not applicable.
    /// </returns>
    public override Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var acceptLanguageHeader = httpContext.Request.GetTypedHeaders().AcceptLanguage;

        if (acceptLanguageHeader == null || acceptLanguageHeader.Count == 0)
            return NullProviderCultureResult;

        var languageHeader = acceptLanguageHeader.FirstOrDefault();

        if (string.IsNullOrEmpty(languageHeader.Value.Value))
            return NullProviderCultureResult;

        try
        {
            var requestedCulture = new CultureInfo(languageHeader.Value.Value);

            var languageService = EngineContext.Current.Resolve<ILanguageService>();
            var language = languageService
                .GetAllLanguages()
                .FirstOrDefault(urlLanguage =>
                {
                    var storeCulture = new CultureInfo(urlLanguage.LanguageCulture);
                    return storeCulture.Name == requestedCulture.Name || storeCulture.Parent?.Name == requestedCulture.Name;
                });

            if (language == null)
                return new AcceptLanguageHeaderRequestCultureProvider().DetermineProviderCultureResult(httpContext);

            return Task.FromResult(new ProviderCultureResult(language.LanguageCulture));
        }
        catch (CultureNotFoundException)
        {
            return NullProviderCultureResult;
        }
    }
}
