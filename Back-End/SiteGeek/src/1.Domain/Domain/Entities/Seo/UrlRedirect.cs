using Domain.Primitives;

namespace Domain.Entities.Seo;

/// <summary>
/// Represents a URL redirect entry for handling old URLs and redirecting to new ones
/// </summary>
public partial class UrlRedirect : BaseEntity
{
    /// <summary>
    /// Gets or sets the old URL that should be redirected.
    /// </summary>
    public string OldUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the new URL to which the old URL should be redirected.
    /// </summary>
    public string NewUrl { get; set; } = string.Empty;
}