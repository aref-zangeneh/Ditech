namespace SharedKernel.Defaults;
/// <summary>
/// Represents default values related to affiliate services
/// </summary>
public static partial class SiteGeekAffiliateDefaults
{
    /// <summary>
    /// Retrieves the query parameter name used to append the affiliate's friendly name to a URL.
    /// </summary>
    public static string AffiliateQueryParameter => "affiliate";

    /// <summary>
    /// Retrieves the query parameter name used to append the affiliate identifier to a URL.
    /// </summary>
    public static string AffiliateIdQueryParameter => "affiliateId";

    /// <summary>
    /// Retrieves the maximum allowed length for an affiliate's friendly name.
    /// </summary>
    /// <remarks>
    /// This limit is set to prevent errors related to excessively long URLs, such as:
    /// "The specified path, file name, or both are too long. The fully qualified file name must be less than 260 characters, and the directory name must be less than 248 characters."
    /// The friendly name is limited to 200 characters to avoid these issues.
    /// </remarks>
    public static int FriendlyUrlNameLength => 200;
}
