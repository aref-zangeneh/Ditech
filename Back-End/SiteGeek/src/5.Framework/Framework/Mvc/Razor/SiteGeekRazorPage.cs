using Application.Localization.Interfaces;
using Application.Themes;
using Domain;
using Framework.Localization;
using Framework.Themes;
using SharedKernel.Infrastructure;

namespace Framework.Mvc.Razor;

/// <summary>
/// Web view page
/// </summary>
/// <typeparam name="TModel">Model</typeparam>
public abstract partial class SiteGeekRazorPage<TModel> : Microsoft.AspNetCore.Mvc.Razor.RazorPage<TModel>
{
    protected ILocalizationService _localizationService;
    protected Localizer _localizer;
    protected int? _cachedLocalizerLanguageId;

    /// <summary>
    /// Get a localized resources
    /// </summary>
    public Localizer T
    {
        get
        {
            _localizationService ??= EngineContext.Current.Resolve<ILocalizationService>();

            // Check if language changed and rebuild localizer if needed
            var workContext = EngineContext.Current.Resolve<IWorkContext>();
            var currentLanguageId = workContext.GetWorkingLanguageAsync().Result?.Id;
            
            if (_localizer == null || _cachedLocalizerLanguageId != currentLanguageId)
            {
                _cachedLocalizerLanguageId = currentLanguageId;
                _localizer = (format, args) =>
                {
                    var resFormat = _localizationService.GetResourceAsync(format).Result;
                    if (string.IsNullOrEmpty(resFormat))
                    {
                        return new LocalizedString(format);
                    }
                    return new LocalizedString((args == null || args.Length == 0)
                        ? resFormat
                        : string.Format(resFormat, args));
                };
            }
            
            return _localizer;
        }
    }

    /// <summary>
    /// Return a value indicating whether the working language and theme support RTL (right-to-left)
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the 
    /// </returns>
    public async Task<bool> ShouldUseRtlThemeAsync()
    {
        var workContext = EngineContext.Current.Resolve<IWorkContext>();
        var supportRtl = (await workContext.GetWorkingLanguageAsync()).Rtl;
        if (supportRtl)
        {
            //ensure that the active theme also supports it
            var themeProvider = EngineContext.Current.Resolve<IThemeProvider>();
            var themeContext = EngineContext.Current.Resolve<IThemeContext>();
            supportRtl = (await themeProvider.GetThemeBySystemNameAsync(await themeContext.GetWorkingThemeNameAsync()))?.SupportRtl ?? false;
        }

        return supportRtl;
    }
}

/// <summary>
/// Web view page
/// </summary>
/// TODO: Doesn't seem to be used anywhere
public abstract partial class SiteGeekRazorPage : SiteGeekRazorPage<dynamic>
{
}