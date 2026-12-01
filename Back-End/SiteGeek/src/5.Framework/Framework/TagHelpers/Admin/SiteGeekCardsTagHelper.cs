using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Framework.TagHelpers.Admin;

/// <summary>
/// "sitegeek-cards" tag helper
/// </summary>
[HtmlTargetElement("sitegeek-cards", Attributes = ID_ATTRIBUTE_NAME)]
public partial class SiteGeekCardsTagHelper : TagHelper
{
    #region Constants

    protected const string ID_ATTRIBUTE_NAME = "id";

    #endregion

    #region Properties

    /// <summary>
    /// ViewContext
    /// </summary>
    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; }

    #endregion
}