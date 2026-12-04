using Domain.Entities.Topics;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogsController : ControllerBase
{
    private const string BlogPrefix = "Blog-";
    private const string PartnerPrefix = "Partner-";
    private static readonly Regex ImgSrcRegex = new(@"<img[^>]+src=[""']([^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlTagRegex = new(@"<[^>]+>", RegexOptions.Compiled);
    private static readonly Regex LeadingImgBlockRegex = new(@"^\s*<p>\s*<img[^>]*>\s*</p>\s*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IRepository<Topic> _topicRepository;

    public BlogsController(IRepository<Topic> topicRepository)
    {
        _topicRepository = topicRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetBlogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] string q = null,
        [FromQuery] string tag = null,
        [FromQuery] bool featuredOnly = false)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var allTopics = (await _topicRepository.GetAllAsync(
            query => query.Where(t => t.Published && !t.IsPasswordProtected)))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) &&
                        t.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.DisplayOrder)
            .ThenByDescending(t => t.Id)
            .ToList();

        if (featuredOnly)
        {
            var featured = allTopics.Where(t => t.IncludeInSitemap).ToList();
            if (featured.Count > 0)
                allTopics = featured;
        }

        var mapped = allTopics.Select((t, idx) => MapToSummary(t, idx)).ToList();

        var allTags = mapped
            .SelectMany(p => p.Tags)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t)
            .ToList();

        IEnumerable<BlogPostSummaryDto> filtered = mapped;

        if (!string.IsNullOrWhiteSpace(q))
        {
            var normQ = Normalize(q);
            var tokens = normQ.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length > 0)
            {
                filtered = filtered.Where(p =>
                {
                    var haystack = Normalize($"{p.Title} {p.Excerpt} {string.Join(' ', p.Tags)}");
                    return tokens.All(tok => haystack.Contains(tok, StringComparison.OrdinalIgnoreCase));
                });
            }
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var normTag = Normalize(tag);
            filtered = filtered.Where(p => p.Tags.Any(t => Normalize(t) == normTag));
        }

        var list = filtered.ToList();
        var totalItems = list.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new
        {
            posts = paged,
            tags = allTags,
            pagination = new
            {
                page,
                pageSize,
                totalItems,
                totalPages
            }
        });
    }

    [HttpGet("{slugOrId}")]
    public async Task<IActionResult> GetBlogBySlugOrId(string slugOrId)
    {
        if (string.IsNullOrWhiteSpace(slugOrId))
            return BadRequest(new { message = "شناسه مقاله نامعتبر است" });

        var decoded = Uri.UnescapeDataString(slugOrId).Trim();

        var allBlogs = (await _topicRepository.GetAllAsync(
            query => query.Where(t => t.Published && !t.IsPasswordProtected)))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) &&
                        t.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.DisplayOrder)
            .ThenByDescending(t => t.Id)
            .ToList();

        Topic matched = null;
        var matchedIndex = 0;

        if (int.TryParse(decoded, out var numericId))
        {
            matchedIndex = allBlogs.FindIndex(t => t.Id == numericId);
            if (matchedIndex >= 0) matched = allBlogs[matchedIndex];
        }

        if (matched == null)
        {
            matchedIndex = allBlogs.FindIndex(t =>
                string.Equals(t.SystemName, decoded, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(BuildSlug(t.SystemName), decoded, StringComparison.OrdinalIgnoreCase));
            if (matchedIndex >= 0) matched = allBlogs[matchedIndex];
        }

        if (matched == null)
            return NotFound(new { message = "مقاله مورد نظر یافت نشد" });

        var summary = MapToSummary(matched, matchedIndex);
        var cleanBody = LeadingImgBlockRegex.Replace(matched.Body ?? string.Empty, string.Empty).Trim();

        var related = allBlogs
            .Select((t, idx) => (Topic: t, Index: idx))
            .Where(x => x.Topic.Id != matched.Id)
            .Take(3)
            .Select(x => MapToSummary(x.Topic, x.Index))
            .ToList();

        return Ok(new
        {
            id = summary.Id,
            slug = summary.Slug,
            systemName = summary.SystemName,
            title = summary.Title,
            excerpt = summary.Excerpt,
            body = cleanBody,
            image = summary.Image,
            tags = summary.Tags,
            readingTimeMinutes = summary.ReadingTimeMinutes,
            publishedLabel = summary.PublishedLabel,
            metaTitle = string.IsNullOrWhiteSpace(matched.MetaTitle) ? summary.Title : matched.MetaTitle,
            metaDescription = summary.Excerpt,
            relatedPosts = related
        });
    }

    [HttpGet("/api/partners")]
    public async Task<IActionResult> GetPartners()
    {
        var partnerTopics = (await _topicRepository.GetAllAsync(
            query => query.Where(t => t.Published && !t.IsPasswordProtected)))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) &&
                        t.SystemName.StartsWith(PartnerPrefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Id)
            .ToList();

        var items = partnerTopics.Select(t =>
        {
            var imgMatch = ImgSrcRegex.Match(t.Body ?? string.Empty);
            var image = imgMatch.Success ? imgMatch.Groups[1].Value.Trim() : string.Empty;
            var url = !string.IsNullOrWhiteSpace(t.MetaKeywords) &&
                      (t.MetaKeywords.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                       t.MetaKeywords.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                       t.MetaKeywords.StartsWith("/"))
                ? t.MetaKeywords.Trim()
                : string.Empty;

            return new
            {
                id = t.Id,
                name = string.IsNullOrWhiteSpace(t.Title) ? t.SystemName : t.Title.Trim(),
                image,
                description = t.MetaDescription?.Trim() ?? string.Empty,
                url,
                displayOrder = t.DisplayOrder
            };
        }).ToList();

        return Ok(items);
    }

    [HttpGet("/api/topics/{systemName}")]
    public async Task<IActionResult> GetTopicBySystemName(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return BadRequest(new { message = "نام سیستمی صفحه نامعتبر است" });

        var decoded = Uri.UnescapeDataString(systemName).Trim();
        var topic = (await _topicRepository.GetAllAsync(
            query => query.Where(t => t.Published && !t.IsPasswordProtected)))
            .FirstOrDefault(t => string.Equals(t.SystemName, decoded, StringComparison.OrdinalIgnoreCase));

        if (topic == null)
            return NotFound(new { message = "صفحه مورد نظر یافت نشد" });

        return Ok(new
        {
            id = topic.Id,
            systemName = topic.SystemName,
            title = topic.Title?.Trim() ?? string.Empty,
            body = topic.Body ?? string.Empty,
            metaTitle = topic.MetaTitle?.Trim() ?? string.Empty,
            metaDescription = topic.MetaDescription?.Trim() ?? string.Empty
        });
    }

    private static BlogPostSummaryDto MapToSummary(Topic topic, int index)
    {
        var body = topic.Body ?? string.Empty;
        var imgMatch = ImgSrcRegex.Match(body);
        var image = imgMatch.Success && !string.IsNullOrWhiteSpace(imgMatch.Groups[1].Value)
            ? imgMatch.Groups[1].Value.Trim()
            : $"/images/blog{((Math.Max(0, index)) % 4) + 1}.png";

        var plainText = Regex.Replace(HtmlTagRegex.Replace(body, " "), @"\s+", " ").Trim();
        var excerpt = !string.IsNullOrWhiteSpace(topic.MetaDescription)
            ? topic.MetaDescription.Trim()
            : (plainText.Length > 165 ? plainText[..165].TrimEnd() + "..." : plainText);

        var wordCount = plainText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        var readingMinutes = Math.Max(2, (int)Math.Ceiling(wordCount / 160.0));

        var tags = string.IsNullOrWhiteSpace(topic.MetaKeywords)
            ? new List<string>()
            : topic.MetaKeywords
                .Split(new[] { ',', '،' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

        var daysAgo = Math.Max(1, (index + 1) * 3);
        var publishedLabel = daysAgo < 7
            ? $"{ToPersianDigits(daysAgo)} روز پیش"
            : daysAgo < 30
                ? $"{ToPersianDigits(daysAgo / 7)} هفته پیش"
                : $"{ToPersianDigits(daysAgo / 30)} ماه پیش";

        return new BlogPostSummaryDto
        {
            Id = topic.Id,
            Slug = BuildSlug(topic.SystemName),
            SystemName = topic.SystemName,
            Title = string.IsNullOrWhiteSpace(topic.Title) ? topic.SystemName : topic.Title.Trim(),
            Excerpt = excerpt,
            Image = image,
            Tags = tags,
            ReadingTimeMinutes = readingMinutes,
            PublishedLabel = publishedLabel,
            DisplayOrder = topic.DisplayOrder
        };
    }

    private static string BuildSlug(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName)) return string.Empty;
        var trimmed = systemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase)
            ? systemName[BlogPrefix.Length..]
            : systemName;
        return trimmed.Trim().ToLowerInvariant().Replace(' ', '-');
    }

    private static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return input
            .Replace('ي', 'ی')
            .Replace('ك', 'ک')
            .Replace('\u200c', ' ')
            .Trim()
            .ToLowerInvariant();
    }

    private static string ToPersianDigits(int number)
    {
        var str = number.ToString();
        return str
            .Replace('0', '۰').Replace('1', '۱').Replace('2', '۲')
            .Replace('3', '۳').Replace('4', '۴').Replace('5', '۵')
            .Replace('6', '۶').Replace('7', '۷').Replace('8', '۸').Replace('9', '۹');
    }

    private sealed class BlogPostSummaryDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("slug")]
        public string Slug { get; set; } = string.Empty;
        [JsonProperty("systemName")]
        public string SystemName { get; set; } = string.Empty;
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("excerpt")]
        public string Excerpt { get; set; } = string.Empty;
        [JsonProperty("image")]
        public string Image { get; set; } = string.Empty;
        [JsonProperty("tags")]
        public List<string> Tags { get; set; } = new();
        [JsonProperty("readingTimeMinutes")]
        public int ReadingTimeMinutes { get; set; }
        [JsonProperty("publishedLabel")]
        public string PublishedLabel { get; set; } = string.Empty;
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
    }
}
