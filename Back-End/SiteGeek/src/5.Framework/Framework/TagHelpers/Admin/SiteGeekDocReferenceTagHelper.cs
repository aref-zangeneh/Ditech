using Microsoft.AspNetCore.Razor.TagHelpers;
using SharedKernel.Settings.Common;

namespace Framework.TagHelpers.Admin;

/// <summary>
/// "sitegeek-doc-reference" tag helper
/// </summary>
[HtmlTargetElement("sitegeek-doc-reference", Attributes = STRING_RESOURCE_ATTRIBUTE_NAME, TagStructure = TagStructure.WithoutEndTag)]
public partial class SiteGeekDocReferenceTagHelper : TagHelper
{
    #region Constants

    protected const string STRING_RESOURCE_ATTRIBUTE_NAME = "asp-string-resource";
    protected const string ADD_WRAPPER_ATTRIBUTE_NAME = "asp-add-wrapper";

    #endregion

    #region Fields

    protected readonly AdminAreaSettings _adminAreaSettings;

    #endregion

    #region Ctor

    public SiteGeekDocReferenceTagHelper(AdminAreaSettings adminAreaSettings)
    {
        _adminAreaSettings = adminAreaSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Asynchronously executes the tag helper with the given context and output
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(context);

        ArgumentNullException.ThrowIfNull(output);

        //clear the output
        output.SuppressOutput();

        if (_adminAreaSettings.ShowDocumentationReferenceLinks && !string.IsNullOrWhiteSpace(StringResource))
        {
            // Strip broken relative / escaped / nopCommerce placeholder anchors (e.g. href=\"TaxProvidersOnAdmin/\" or href=\"{0}\")
            var sanitized = System.Text.RegularExpressions.Regex.Replace(
                StringResource,
                @"<a\b[^>]*href\s*=\s*\\?[""'](?!https?://|/Admin/)[^""']*\\?[""'][^>]*>(.*?)</a>",
                "$1",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);

            //add wrapper
            if (AddWrapper)
            {
                output.TagName = "div";
                output.TagMode = TagMode.StartTagAndEndTag;
                output.Attributes.SetAttribute("class", "documentation-reference");
            }

            var hintHtml = $"<span>{sanitized}</span>";
            output.Content.AppendHtml(hintHtml);
        }

        return Task.CompletedTask;
    }

    #endregion

    #region Properties

    /// <summary>
    /// String resource value
    /// </summary>
    [HtmlAttributeName(STRING_RESOURCE_ATTRIBUTE_NAME)]
    public string StringResource { get; set; }

    /// <summary>
    /// Indicates whether the wrapper tag should be added
    /// </summary>
    [HtmlAttributeName(ADD_WRAPPER_ATTRIBUTE_NAME)]
    public bool AddWrapper { get; set; } = true;

    #endregion
}