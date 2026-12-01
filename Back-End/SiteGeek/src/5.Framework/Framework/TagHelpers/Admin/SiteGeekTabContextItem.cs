namespace Framework.TagHelpers.Admin;

/// <summary>
/// Tab context item
/// </summary>
public partial class SiteGeekTabContextItem
{
    /// <summary>
    /// Title
    /// </summary>
    public string Title { set; get; } = string.Empty;

    /// <summary>
    /// Content
    /// </summary>
    public string Content { set; get; } = string.Empty;

    /// <summary>
    /// Is default tab
    /// </summary>
    public bool IsDefault { set; get; }
}