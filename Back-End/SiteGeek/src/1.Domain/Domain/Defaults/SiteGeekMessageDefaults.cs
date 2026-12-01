using Domain.Entities.Messages;
using SharedKernel.Caching;

namespace Domain.Defaults;
public class SiteGeekMessageDefaults
{
    /// <summary>
    /// Gets a key for notifications list from TempDataDictionary
    /// </summary>
    public static string NotificationListKey => "NotificationList";

    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : is active?
    /// </remarks>
    public static CacheKey MessageTemplatesAllCacheKey => new("SiteGeek.messagetemplate.all.{0}-{1}", SiteGeekEntityCacheDefaults<MessageTemplate>.AllPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : template name
    /// {1} : store ID
    /// </remarks>
    public static CacheKey MessageTemplatesByNameCacheKey => new("SiteGeek.messagetemplate.byname.{0}-{1}", MessageTemplatesByNamePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : template name
    /// </remarks>
    public static string MessageTemplatesByNamePrefix => "SiteGeek.messagetemplate.byname.{0}";

    #endregion
}
