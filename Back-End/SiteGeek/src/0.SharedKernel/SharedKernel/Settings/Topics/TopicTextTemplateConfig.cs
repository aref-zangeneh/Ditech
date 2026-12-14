using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace SharedKernel.Settings.Topics;

public sealed class TopicTextSection
{
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Structured text-page template configuration matching DaiTech Figma node 777:5351:
/// Orange rounded hero banner (HeroTitle + HeroSubtitle) followed by stacked clean text sections.
/// Persisted in GenericAttribute (KeyGroup = "Topic", Key = "DaitechTextPageTemplateJson").
/// </summary>
public sealed class TopicTextTemplateConfig
{
    public const string TopicKeyGroup = "Topic";
    public const string AttributeKey = "DaitechTextPageTemplateJson";
    public const string DefaultTemplateStyle = "text-template";

    private static readonly Regex HeadingSplitRegex = new(
        @"<h[2-4][^>]*>(.*?)</h[2-4]>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex BlockBreakRegex = new(
        @"</?(?:p|div|br|li|ul|ol)[^>]*>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AnyHtmlTagRegex = new(
        @"<[^>]+>",
        RegexOptions.Compiled);

    [JsonProperty("heroTitle")]
    public string HeroTitle { get; set; } = string.Empty;

    [JsonProperty("heroSubtitle")]
    public string HeroSubtitle { get; set; } = string.Empty;

    [JsonProperty("templateStyle")]
    public string TemplateStyle { get; set; } = DefaultTemplateStyle;

    [JsonProperty("sections")]
    public List<TopicTextSection> Sections { get; set; } = new();

    public static string Serialize(TopicTextTemplateConfig config)
    {
        return JsonConvert.SerializeObject(config ?? new TopicTextTemplateConfig(), Formatting.None);
    }

    public static TopicTextTemplateConfig? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var cfg = JsonConvert.DeserializeObject<TopicTextTemplateConfig>(json);
            if (cfg == null)
                return null;

            cfg.TemplateStyle = string.IsNullOrWhiteSpace(cfg.TemplateStyle)
                ? DefaultTemplateStyle
                : cfg.TemplateStyle.Trim();

            cfg.Sections = (cfg.Sections ?? new List<TopicTextSection>())
                .Where(s => s != null && (!string.IsNullOrWhiteSpace(s.Title) || !string.IsNullOrWhiteSpace(s.Content)))
                .Select(s => new TopicTextSection
                {
                    Title = (s.Title ?? string.Empty).Trim(),
                    Content = (s.Content ?? string.Empty).Trim()
                })
                .ToList();

            return cfg;
        }
        catch
        {
            return null;
        }
    }

    public static List<TopicTextSection> ParseSectionsFromHtml(string? html, string? fallbackTitle = null)
    {
        var result = new List<TopicTextSection>();
        if (string.IsNullOrWhiteSpace(html))
            return result;

        var matches = HeadingSplitRegex.Matches(html);
        if (matches.Count == 0)
        {
            var plain = HtmlToCleanParagraphs(html);
            if (!string.IsNullOrWhiteSpace(plain))
            {
                result.Add(new TopicTextSection
                {
                    Title = (fallbackTitle ?? string.Empty).Trim(),
                    Content = plain
                });
            }
            return result;
        }

        // Intro text before first heading (if any)
        var leadingHtml = html[..matches[0].Index];
        var leadingText = HtmlToCleanParagraphs(leadingHtml);
        if (!string.IsNullOrWhiteSpace(leadingText))
        {
            result.Add(new TopicTextSection
            {
                Title = (fallbackTitle ?? string.Empty).Trim(),
                Content = leadingText
            });
        }

        for (var i = 0; i < matches.Count; i++)
        {
            var heading = WebUtility.HtmlDecode(AnyHtmlTagRegex.Replace(matches[i].Groups[1].Value, " ")).Trim();
            var contentStart = matches[i].Index + matches[i].Length;
            var contentEnd = i + 1 < matches.Count ? matches[i + 1].Index : html.Length;
            var sectionHtml = html[contentStart..contentEnd];
            var sectionContent = HtmlToCleanParagraphs(sectionHtml);

            if (!string.IsNullOrWhiteSpace(heading) || !string.IsNullOrWhiteSpace(sectionContent))
            {
                result.Add(new TopicTextSection
                {
                    Title = heading,
                    Content = sectionContent
                });
            }
        }

        return result;
    }

    public static string BuildHtmlFromSections(IEnumerable<TopicTextSection>? sections)
    {
        if (sections == null)
            return string.Empty;

        var sb = new StringBuilder();
        foreach (var sec in sections)
        {
            if (sec == null)
                continue;

            var title = (sec.Title ?? string.Empty).Trim();
            var content = (sec.Content ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
                continue;

            if (!string.IsNullOrWhiteSpace(title))
                sb.Append("<h2>").Append(WebUtility.HtmlEncode(title)).Append("</h2>");

            if (!string.IsNullOrWhiteSpace(content))
            {
                var paragraphs = content
                    .Replace("\r\n", "\n")
                    .Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var p in paragraphs)
                {
                    var encoded = WebUtility.HtmlEncode(p.Trim()).Replace("\n", "<br />");
                    if (!string.IsNullOrWhiteSpace(encoded))
                        sb.Append("<p>").Append(encoded).Append("</p>");
                }
            }
        }

        return sb.ToString();
    }

    public static bool IsBoilerplateContent(string? title, string? body)
    {
        var t = (title ?? string.Empty).Trim().ToLowerInvariant();
        var b = (body ?? string.Empty).Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(b))
            return true;

        if (b.Contains("put your ") && b.Contains("edit this in the admin site"))
            return true;

        if (t is "about us" or "conditions of use" or "privacy notice" or "shipping & returns")
            return true;

        return false;
    }

    private static string HtmlToCleanParagraphs(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var withBreaks = BlockBreakRegex.Replace(html, "\n");
        var stripped = AnyHtmlTagRegex.Replace(withBreaks, string.Empty);
        var decoded = WebUtility.HtmlDecode(stripped).Replace("\r\n", "\n");

        var lines = decoded
            .Split('\n')
            .Select(l => Regex.Replace(l, @"[ \t]+", " ").Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l));

        return string.Join("\n", lines);
    }
}
