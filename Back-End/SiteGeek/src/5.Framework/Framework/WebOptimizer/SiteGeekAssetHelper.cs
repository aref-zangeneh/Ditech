using Application.Extensions.Localization;
using Framework.WebOptimizer.Processors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using SharedKernel;
using SharedKernel.Configuration;
using SharedKernel.Settings;
using WebOptimizer;

namespace Framework.WebOptimizer;

/// <summary>
/// Represents a bundle helper 
/// </summary>
public partial class SiteGeekAssetHelper : ISiteGeekAssetHelper
{
    #region Fields

    private readonly IActionContextAccessor _actionContextAccessor;
    private readonly IAssetPipeline _assetPipeline;
    private readonly WebOptimizerConfig _webOptimizerConfig;

    #endregion

    #region Ctor


    public SiteGeekAssetHelper(AppSettings appSettings, IActionContextAccessor actionContextAccessor, IAssetPipeline assetPipeline)
    {
        _actionContextAccessor = actionContextAccessor;
        _assetPipeline = assetPipeline;
        _webOptimizerConfig = appSettings.Get<WebOptimizerConfig>();
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get or create a JavaScript bundle
    /// </summary>
    /// <param name="bundleKey">A unique route to bundle</param>
    /// <param name="sourceFiles">A list of relative file names of the sources to optimize</param>
    public IAsset GetOrCreateJavaScriptAsset(string bundleKey, params string[] sourceFiles)
    {
        ArgumentException.ThrowIfNullOrEmpty(bundleKey);

        if (sourceFiles.Length == 0)
            sourceFiles = [bundleKey];

        //remove the base path from the generated URL if exists
        var pathBase = _actionContextAccessor.ActionContext?.HttpContext.Request.PathBase ?? PathString.Empty;
        sourceFiles = sourceFiles.Select(src => src.RemoveApplicationPathFromRawUrl(pathBase)).ToArray();

        if (!_assetPipeline.TryGetAssetFromRoute(bundleKey, out var asset))
        {
            asset = _assetPipeline.AddBundle(bundleKey, $"{MimeTypes.TextJavascript}; charset=UTF-8", sourceFiles)
                .EnforceFileExtensions(".js", ".es5", ".es6")
                .AddResponseHeader(HeaderNames.XContentTypeOptions, "nosniff");

            //to more precisely log problem files we minify them before concatenating
            asset.Processors.Add(new SiteGeekJsMinifier());

            asset.Concatenate();
        }
        else if (asset.SourceFiles.Count != sourceFiles.Length || !asset.SourceFiles.SequenceEqual(sourceFiles))
        {
            asset.SourceFiles.Clear();
            foreach (var source in sourceFiles)
                asset.TryAddSourceFile(source);
        }

        return asset;
    }

    /// <summary>
    /// Get or create a CSS bundle
    /// </summary>
    /// <param name="bundleKey">A unique route to bundle</param>
    /// <param name="sourceFiles">A list of relative file names of the sources to optimize</param>
    public IAsset GetOrCreateCssAsset(string bundleKey, params string[] sourceFiles)
    {
        ArgumentException.ThrowIfNullOrEmpty(bundleKey);

        if (sourceFiles.Length == 0)
            sourceFiles = [bundleKey];

        //remove the base path from the generated URL if exists
        var pathBase = _actionContextAccessor.ActionContext?.HttpContext.Request.PathBase ?? PathString.Empty;
        sourceFiles = sourceFiles.Select(src => src.RemoveApplicationPathFromRawUrl(pathBase)).ToArray();

        if (!_assetPipeline.TryGetAssetFromRoute(bundleKey, out var asset))
        {
            asset = _assetPipeline.AddBundle(bundleKey, $"{MimeTypes.TextCss}; charset=UTF-8", sourceFiles)
                .EnforceFileExtensions(".css")
                .AdjustRelativePaths()
                .AddResponseHeader(HeaderNames.XContentTypeOptions, "nosniff");

            //to more precisely log problem files we minify them before concatenating
            asset.Processors.Add(new SiteGeekCssMinifier());

            asset.Concatenate();
        }
        else if (asset.SourceFiles.Count != sourceFiles.Length || !asset.SourceFiles.SequenceEqual(sourceFiles))
        {
            asset.SourceFiles.Clear();
            foreach (var source in sourceFiles)
                asset.TryAddSourceFile(source);
        }

        return asset;
    }

    /// <summary>
    /// Return a bundle route with cache busting
    /// </summary>
    /// <param name="asset">Bundle</param>
    public string CacheBusting(IAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        var httpContext = _actionContextAccessor.ActionContext.HttpContext;
        var hash = asset.GenerateCacheKey(httpContext, _webOptimizerConfig);

        var route = asset.Route;
        if (!route.StartsWith("/", StringComparison.Ordinal))
            route = "/" + route.TrimStart('/');

        return QueryHelpers.AddQueryString(route, "v", hash);
    }

    #endregion
}