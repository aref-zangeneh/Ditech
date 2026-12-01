using Application.Cms;
using Application.Customers.Interfaces;
using Domain;
using Domain.Interfaces.Infrastructure;
using Framework.Models.Cms;
using Framework.Themes;
using Microsoft.AspNetCore.Routing;
using SharedKernel.Defaults;

namespace Framework.Factories;

/// <summary>
/// Represents the widget model factory
/// </summary>
public partial class WidgetModelFactory : IWidgetModelFactory
{
    #region Fields

    protected readonly ICustomerService _customerService;
    protected readonly IShortTermCacheManager _shortTermCacheManager;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreContext _storeContext;
    protected readonly IThemeContext _themeContext;
    protected readonly IWidgetService _widgetService;
    protected readonly IWorkContext _workContext;

    #endregion

    #region Ctor

    public WidgetModelFactory(ICustomerService customerService,
        IShortTermCacheManager shortTermCacheManager,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        IThemeContext themeContext,
        IWidgetService widgetService,
        IWorkContext workContext)
    {
        _customerService = customerService;
        _shortTermCacheManager = shortTermCacheManager;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _themeContext = themeContext;
        _widgetService = widgetService;
        _workContext = workContext;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get the render widget models
    /// </summary>
    /// <param name="widgetZone">Name of widget zone</param>
    /// <param name="additionalData">Additional data object</param>
    /// <param name="useCache">Value indicating whether to get widget models from cache</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of the render widget models
    /// </returns>
    public virtual async Task<List<RenderWidgetModel>> PrepareRenderWidgetModelAsync(string widgetZone, object additionalData = null, bool useCache = true)
    {
        var theme = await _themeContext.GetWorkingThemeNameAsync();
        var customer = await _workContext.GetCurrentCustomerAsync();
        var customerRoleIds = await _customerService.GetCustomerRoleIdsAsync(customer);
        var store = await _storeContext.GetCurrentStoreAsync();

        if (!useCache)
            return (_widgetService.GetActiveWidgets(widgetZone))
                .Select(widget => new RenderWidgetModel
                {
                    WidgetViewComponent = widget.GetViewComponentName(widgetZone),
                    WidgetViewComponentArguments = new RouteValueDictionary { ["widgetZone"] = widgetZone, ["additionalData"] = additionalData }
                }).ToList();

        var widgetModels = await _shortTermCacheManager.GetAsync(async () =>
            (_widgetService.GetActiveWidgets(widgetZone))
            .Select(widget => new RenderWidgetModel
            {
                WidgetViewComponent = widget.GetViewComponentName(widgetZone),
                WidgetViewComponentArguments = new RouteValueDictionary { ["widgetZone"] = widgetZone }
            }), SiteGeekModelDefaults.WidgetModelKey, customerRoleIds, store, widgetZone, theme);

        //"WidgetViewComponentArguments" property of widget models depends on "additionalData".
        //We need to clone the cached model before modifications (the updated one should not be cached)
        var models = widgetModels.Select(renderModel => new RenderWidgetModel
        {
            WidgetViewComponent = renderModel.WidgetViewComponent,
            WidgetViewComponentArguments = new RouteValueDictionary { ["widgetZone"] = widgetZone, ["additionalData"] = additionalData }
        }).ToList();

        return models;
    }

    #endregion
}