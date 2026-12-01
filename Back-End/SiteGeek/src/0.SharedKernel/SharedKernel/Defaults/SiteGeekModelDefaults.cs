using SharedKernel.Caching;

namespace SharedKernel.Defaults;

public static partial class SiteGeekModelDefaults
{
    /// <summary>
    /// Key for widget info
    /// </summary>
    /// <remarks>
    /// {0} : current customer role IDs hash
    /// {1} : current store ID
    /// {2} : widget zone
    /// {3} : current theme name
    /// </remarks>
    public static CacheKey WidgetModelKey => new("SiteGeek.pres.widget-{0}-{1}-{2}-{3}", WidgetPrefixCacheKey);
    public static string WidgetPrefixCacheKey => "SiteGeek.pres.widget";
}