using Domain.Entities.Messages;
using SharedKernel.Caching;

namespace Domain.Defaults;

/// <summary>
/// Represents default values related to messages services
/// </summary>
public static partial class SiteGeekSMSDefaults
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
    /// </remarks>
    public static CacheKey SMSTemplatesAllCacheKey => new CacheKey("SiteGeek.smstemplate.all.{0}", SiteGeekEntityCacheDefaults<SMSTemplate>.AllPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : template name
    /// {1} : store ID
    /// </remarks>
    public static CacheKey SMSTemplatesByNameCacheKey => new CacheKey("SiteGeek.smstemplate.byname.{0}-{1}", SMSTemplatesByNamePrefix);

    /// <summary>
    ///
    /// </summary>
    public static CacheKey SMSTemplatesBySMSAccountIdCacheKey => new CacheKey("SiteGeek.smstemplate.bySMSAccountId.{0}-{1}");

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : template name
    /// </remarks>
    public static string SMSTemplatesByNamePrefix => "SiteGeek.smstemplate.byname.{0}";

    #endregion
}
