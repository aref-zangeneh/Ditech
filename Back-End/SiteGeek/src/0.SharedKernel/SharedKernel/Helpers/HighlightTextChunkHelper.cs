using System.Net;

namespace SharedKernel.Helpers;

/// <summary>
/// Provides helper methods for retrieving and formatting highlighted text chunks,
/// especially for use in search result previews or UI display
/// </summary>
public class HighlightTextChunkHelper : IHighlightTextChunkHelper
{
    /// <summary>
    /// Returns a highlighted value for non-HTML fields if available; otherwise,
    /// returns a plain-text chunk from the original value
    /// </summary>
    /// <param name="originalValue">The original, unmodified field value</param>
    /// <param name="highlightedTexts">A dictionary containing highlighted text entries by field</param>
    /// <param name="field">The name of the field to highlight</param>
    /// <param name="chunkLength">The maximum length of the returned chunk</param>
    /// <returns>A highlighted or plain text chunk from the original value</returns>
    public string GetHighlightedValueIfExistsForNonHtmlFields(string originalValue,
        Dictionary<string, string> highlightedTexts, string field, int chunkLength)
    {
        var text = string.Empty;
        if (highlightedTexts.TryGetValue(field, out var highlightedText)) text = highlightedText;
        if (string.IsNullOrEmpty(text))
        {
            text = WebUtility.HtmlEncode(originalValue);
            text = text[..Math.Min(text.Length, chunkLength)];
        }

        return text;
    }

    /// <summary>
    /// Returns a highlighted value for HTML fields if available; otherwise,
    /// returns a substring chunk of the original value
    /// </summary>
    /// <param name="originalValue">The original HTML content</param>
    /// <param name="highlightedTexts">A dictionary containing highlighted text entries by field</param>
    /// <param name="field">The name of the field to highlight</param>
    /// <param name="chunkLength">The maximum length of the fallback chunk</param>
    /// <param name="textChunkWrapper">The wrapper format string for inserting the highlighted value (e.g., &lt;mark&gt;{0}&lt;/mark&gt;)</param>
    /// <returns>A formatted highlighted string or a substring of the original HTML</returns>
    public string GetHighlightedValueIfExistsForHtmlFields(string originalValue,
        Dictionary<string, string> highlightedTexts, string field, int chunkLength, string textChunkWrapper)
    {
        var text = string.Empty;
        if (highlightedTexts.ContainsKey(field) && !string.IsNullOrEmpty(highlightedTexts[field]))
            text = string.Format(textChunkWrapper, highlightedTexts[field]);
        if (string.IsNullOrEmpty(text))
            text = originalValue[..Math.Min(originalValue.Length, chunkLength)];
        return text;
    }
}
