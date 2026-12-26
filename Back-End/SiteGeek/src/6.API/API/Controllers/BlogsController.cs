using API.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Stores;
using Domain.Entities.Topics;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Social;
using SharedKernel.Settings.Storefront;
using SharedKernel.Settings.Topics;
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

    private static readonly HashSet<string> InternalSystemTopics = new(StringComparer.OrdinalIgnoreCase)
    {
        "CheckoutAsGuestOrRegister",
        "ForumWelcomeMessage",
        "HomepageText",
        "LoginRegistrationInfo",
        "PageNotFound",
        "ApplyVendor",
        "VendorTermsOfService"
    };

    private static readonly Dictionary<string, string> TopicSystemNameAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["rules"] = "ConditionsOfUse",
        ["terms"] = "ConditionsOfUse",
        ["conditionsofuse"] = "ConditionsOfUse",
        ["aboutus"] = "AboutUs",
        ["about-us"] = "AboutUs",
        ["about"] = "AboutUs",
        ["contact"] = "ContactUs",
        ["contactus"] = "ContactUs",
        ["contact-us"] = "ContactUs",
        ["shipping"] = "ShippingInfo",
        ["shippinginfo"] = "ShippingInfo",
        ["shipping-info"] = "ShippingInfo",
        ["privacy"] = "PrivacyInfo",
        ["privacyinfo"] = "PrivacyInfo",
        ["privacy-info"] = "PrivacyInfo",
        ["faq"] = "Faq",
        ["corporate"] = "CorporateSales",
        ["corporatesales"] = "CorporateSales",
        ["corporate-sales"] = "CorporateSales",
        ["devicesetup"] = "DeviceSetup",
        ["device-setup"] = "DeviceSetup",
        ["warranty"] = "Warranty"
    };

    private readonly IRepository<Topic> _topicRepository;
    private readonly IRepository<Store> _storeRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public BlogsController(
        IRepository<Topic> topicRepository,
        IRepository<Store> storeRepository,
        IRepository<Setting> settingRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IConfiguration configuration)
    {
        _topicRepository = topicRepository;
        _storeRepository = storeRepository;
        _settingRepository = settingRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _configuration = configuration;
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

    [HttpGet("/api/topics")]
    public async Task<IActionResult> GetTopics([FromQuery] bool includeUnpublished = false)
    {
        var canIncludeUnpublished = includeUnpublished && await IsAdminRequestAsync();
        var allTopics = (await _topicRepository.GetAllAsync(
            q => canIncludeUnpublished
                ? q.Where(t => !t.IsPasswordProtected)
                : q.Where(t => t.Published && !t.IsPasswordProtected)))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) &&
                        !t.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase) &&
                        !t.SystemName.StartsWith(PartnerPrefix, StringComparison.OrdinalIgnoreCase) &&
                        !InternalSystemTopics.Contains(t.SystemName))
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Id)
            .ToList();

        var topicIds = allTopics.Select(t => t.Id).ToList();
        var templateAttrs = topicIds.Count > 0
            ? (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.KeyGroup == TopicTextTemplateConfig.TopicKeyGroup &&
                                  a.Key == TopicTextTemplateConfig.AttributeKey &&
                                  topicIds.Contains(a.EntityId))))
                .ToDictionary(a => a.EntityId, a => TopicTextTemplateConfig.Deserialize(a.Value))
            : new Dictionary<int, TopicTextTemplateConfig?>();

        var pages = allTopics.Select(topic =>
        {
            templateAttrs.TryGetValue(topic.Id, out var cfg);
            var dto = BuildTopicDto(topic, cfg);
            return dto;
        }).ToList();

        return Ok(new { pages });
    }

    [HttpGet("/api/topics/{systemName}")]
    public async Task<IActionResult> GetTopicBySystemName(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return BadRequest(new { message = "نام سیستمی صفحه نامعتبر است" });

        var decoded = Uri.UnescapeDataString(systemName).Trim();
        var canonicalName = TopicSystemNameAliases.TryGetValue(decoded, out var mappedAlias)
            ? mappedAlias
            : decoded;

        var topic = (await _topicRepository.GetAllAsync(
            query => query.Where(t => t.Published && !t.IsPasswordProtected)))
            .FirstOrDefault(t =>
                string.Equals(t.SystemName, canonicalName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(t.SystemName, decoded, StringComparison.OrdinalIgnoreCase));

        if (topic == null)
            return NotFound(new { message = "صفحه مورد نظر یافت نشد" });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.EntityId == topic.Id &&
                              a.KeyGroup == TopicTextTemplateConfig.TopicKeyGroup &&
                              a.Key == TopicTextTemplateConfig.AttributeKey)))
            .FirstOrDefault();

        var templateConfig = TopicTextTemplateConfig.Deserialize(attr?.Value);
        return Ok(BuildTopicDto(topic, templateConfig));
    }

    [HttpPost("/api/topics")]
    public async Task<IActionResult> UpsertTopic([FromBody] UpsertTopicRequest request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null || string.IsNullOrWhiteSpace(request.SystemName))
            return BadRequest(new { message = "نام سیستمی صفحه (systemName) الزامی است." });

        return await SaveTopicInternalAsync(request.SystemName.Trim(), request, isCreateOrUpsert: true);
    }

    [HttpPut("/api/topics/{systemName}")]
    public async Task<IActionResult> UpdateTopic(string systemName, [FromBody] UpsertTopicRequest request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات صفحه ارسال نشده است." });

        return await SaveTopicInternalAsync(systemName, request, isCreateOrUpsert: false);
    }

    [HttpDelete("/api/topics/{systemName}")]
    public async Task<IActionResult> DeleteTopic(string systemName)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var decoded = Uri.UnescapeDataString(systemName ?? string.Empty).Trim();
        var canonical = TopicSystemNameAliases.TryGetValue(decoded, out var mapped) ? mapped : decoded;

        var topic = (await _topicRepository.GetAllAsync(q => q))
            .FirstOrDefault(t => string.Equals(t.SystemName, canonical, StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(t.SystemName, decoded, StringComparison.OrdinalIgnoreCase));

        if (topic == null)
            return NotFound(new { message = "صفحه مورد نظر یافت نشد." });

        var attrs = await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.EntityId == topic.Id && a.KeyGroup == TopicTextTemplateConfig.TopicKeyGroup));
        foreach (var a in attrs)
            await _genericAttributeRepository.DeleteAsync(a, publishEvent: false);

        await _topicRepository.DeleteAsync(topic, publishEvent: false);
        return Ok(new { ok = true, systemName = topic.SystemName });
    }

    private async Task<IActionResult> SaveTopicInternalAsync(string rawSystemName, UpsertTopicRequest request, bool isCreateOrUpsert)
    {
        var decoded = Uri.UnescapeDataString(rawSystemName ?? string.Empty).Trim();
        var canonical = TopicSystemNameAliases.TryGetValue(decoded, out var mapped) ? mapped : decoded;
        var cleanSystemName = Regex.Replace(canonical, @"[^A-Za-z0-9_\-]", string.Empty);

        if (string.IsNullOrWhiteSpace(cleanSystemName))
            return BadRequest(new { message = "نام سیستمی صفحه نامعتبر است." });

        var existing = (await _topicRepository.GetAllAsync(q => q))
            .FirstOrDefault(t => string.Equals(t.SystemName, cleanSystemName, StringComparison.OrdinalIgnoreCase));

        if (existing == null && !isCreateOrUpsert)
            return NotFound(new { message = "صفحه مورد نظر یافت نشد." });

        var sections = (request.Sections ?? new List<TopicTextSection>())
            .Where(s => s != null && (!string.IsNullOrWhiteSpace(s.Title) || !string.IsNullOrWhiteSpace(s.Content)))
            .Select(s => new TopicTextSection
            {
                Title = (s.Title ?? string.Empty).Trim(),
                Content = (s.Content ?? string.Empty).Trim()
            })
            .ToList();

        var bodyHtml = !string.IsNullOrWhiteSpace(request.Body)
            ? SanitizeHtml(request.Body.Trim())
            : (sections.Count > 0 ? SanitizeHtml(TopicTextTemplateConfig.BuildHtmlFromSections(sections)) : existing?.Body ?? string.Empty);

        if (existing == null)
        {
            existing = new Topic
            {
                SystemName = cleanSystemName,
                Title = (request.Title ?? request.HeroTitle ?? cleanSystemName).Trim(),
                Body = bodyHtml,
                MetaTitle = (request.MetaTitle ?? request.Title ?? string.Empty).Trim(),
                MetaDescription = (request.MetaDescription ?? request.HeroSubtitle ?? string.Empty).Trim(),
                MetaKeywords = (request.MetaKeywords ?? string.Empty).Trim(),
                Published = request.Published ?? true,
                IncludeInSitemap = true,
                IncludeInFooterColumn1 = request.IncludeInFooterColumn1 ?? false,
                IncludeInFooterColumn2 = request.IncludeInFooterColumn2 ?? false,
                DisplayOrder = request.DisplayOrder ?? 10,
                TopicTemplateId = 1
            };
            await _topicRepository.InsertAsync(existing, publishEvent: false);
        }
        else
        {
            if (request.Title != null) existing.Title = request.Title.Trim();
            if (request.Body != null || sections.Count > 0) existing.Body = bodyHtml;
            if (request.MetaTitle != null) existing.MetaTitle = request.MetaTitle.Trim();
            if (request.MetaDescription != null) existing.MetaDescription = request.MetaDescription.Trim();
            else if (request.HeroSubtitle != null && string.IsNullOrWhiteSpace(existing.MetaDescription))
                existing.MetaDescription = request.HeroSubtitle.Trim();
            if (request.MetaKeywords != null) existing.MetaKeywords = request.MetaKeywords.Trim();
            if (request.Published.HasValue) existing.Published = request.Published.Value;
            if (request.IncludeInFooterColumn1.HasValue) existing.IncludeInFooterColumn1 = request.IncludeInFooterColumn1.Value;
            if (request.IncludeInFooterColumn2.HasValue) existing.IncludeInFooterColumn2 = request.IncludeInFooterColumn2.Value;
            if (request.DisplayOrder.HasValue) existing.DisplayOrder = request.DisplayOrder.Value;

            await _topicRepository.UpdateAsync(existing, publishEvent: false);
        }

        // Load existing config to preserve unspecified template fields
        var existingAttr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.EntityId == existing.Id &&
                              a.KeyGroup == TopicTextTemplateConfig.TopicKeyGroup &&
                              a.Key == TopicTextTemplateConfig.AttributeKey)))
            .FirstOrDefault();

        var existingCfg = TopicTextTemplateConfig.Deserialize(existingAttr?.Value) ?? new TopicTextTemplateConfig();
        var updatedCfg = new TopicTextTemplateConfig
        {
            HeroTitle = request.HeroTitle != null
                ? request.HeroTitle.Trim()
                : (!string.IsNullOrWhiteSpace(existingCfg.HeroTitle) ? existingCfg.HeroTitle : existing.Title),
            HeroSubtitle = request.HeroSubtitle != null
                ? request.HeroSubtitle.Trim()
                : (!string.IsNullOrWhiteSpace(existingCfg.HeroSubtitle) ? existingCfg.HeroSubtitle : existing.MetaDescription),
            TemplateStyle = !string.IsNullOrWhiteSpace(request.TemplateStyle)
                ? request.TemplateStyle.Trim()
                : TopicTextTemplateConfig.DefaultTemplateStyle,
            Sections = request.Sections != null
                ? sections
                : (existingCfg.Sections.Count > 0
                    ? existingCfg.Sections
                    : TopicTextTemplateConfig.ParseSectionsFromHtml(existing.Body, existing.Title))
        };

        var json = TopicTextTemplateConfig.Serialize(updatedCfg);
        if (existingAttr == null)
        {
            await _genericAttributeRepository.InsertAsync(new GenericAttribute
            {
                EntityId = existing.Id,
                KeyGroup = TopicTextTemplateConfig.TopicKeyGroup,
                Key = TopicTextTemplateConfig.AttributeKey,
                Value = json,
                StoreId = 0,
                CreatedOrUpdatedDateUtc = DateTime.UtcNow
            }, publishEvent: false);
        }
        else
        {
            existingAttr.Value = json;
            existingAttr.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
            await _genericAttributeRepository.UpdateAsync(existingAttr, publishEvent: false);
        }

        return Ok(BuildTopicDto(existing, updatedCfg));
    }

    private static object BuildTopicDto(Topic topic, TopicTextTemplateConfig? cfg)
    {
        var title = topic.Title?.Trim() ?? string.Empty;
        var heroTitle = !string.IsNullOrWhiteSpace(cfg?.HeroTitle) ? cfg.HeroTitle.Trim() : title;
        var heroSubtitle = !string.IsNullOrWhiteSpace(cfg?.HeroSubtitle)
            ? cfg.HeroSubtitle.Trim()
            : (topic.MetaDescription?.Trim() ?? string.Empty);

        var sections = cfg?.Sections != null && cfg.Sections.Count > 0
            ? cfg.Sections
            : TopicTextTemplateConfig.ParseSectionsFromHtml(topic.Body, title);

        var bodyHtml = !string.IsNullOrWhiteSpace(topic.Body)
            ? topic.Body
            : TopicTextTemplateConfig.BuildHtmlFromSections(sections);

        var href = topic.SystemName?.ToLowerInvariant() switch
        {
            "aboutus" => "/aboutUs",
            "conditionsofuse" => "/rules",
            "contactus" => "/contact",
            "corporatesales" => "/corporate-sales",
            _ => $"/page/{Uri.EscapeDataString(topic.SystemName ?? string.Empty)}"
        };

        return new
        {
            id = topic.Id,
            systemName = topic.SystemName,
            title,
            heroTitle,
            heroSubtitle,
            templateStyle = string.IsNullOrWhiteSpace(cfg?.TemplateStyle)
                ? TopicTextTemplateConfig.DefaultTemplateStyle
                : cfg.TemplateStyle,
            sections,
            sectionCount = sections.Count,
            body = bodyHtml,
            metaTitle = string.IsNullOrWhiteSpace(topic.MetaTitle) ? title : topic.MetaTitle.Trim(),
            metaDescription = string.IsNullOrWhiteSpace(topic.MetaDescription) ? heroSubtitle : topic.MetaDescription.Trim(),
            href,
            published = topic.Published,
            includeInFooterColumn1 = topic.IncludeInFooterColumn1,
            includeInFooterColumn2 = topic.IncludeInFooterColumn2,
            displayOrder = topic.DisplayOrder
        };
    }

    private async Task<(bool Ok, IActionResult? ErrorResult)> EnsureAdminAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return (false, Unauthorized(new { message = "برای مدیریت صفحات ابتدا با حساب مدیریت وارد شوید." }));

        if (!await IsCustomerAdminAsync(customerId.Value))
            return (false, StatusCode(403, new { message = "شما دسترسی مدیریت صفحات را ندارید." }));

        return (true, null);
    }

    private async Task<bool> IsAdminRequestAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        return customerId.HasValue && await IsCustomerAdminAsync(customerId.Value);
    }

    private async Task<bool> IsCustomerAdminAsync(int customerId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId, includeDeleted: false);
        if (customer == null || !customer.Active || customer.Deleted)
            return false;

        var adminRoles = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Administrators" && r.Active))).Select(r => r.Id).ToHashSet();

        if (adminRoles.Count == 0)
            return false;

        var mappings = await _customerRoleMappingRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customerId));

        return mappings.Any(m => adminRoles.Contains(m.CustomerRoleId));
    }

    public sealed class UpsertTopicRequest
    {
        public string? SystemName { get; set; }
        public string? Title { get; set; }
        public string? HeroTitle { get; set; }
        public string? HeroSubtitle { get; set; }
        public string? TemplateStyle { get; set; }
        public List<TopicTextSection>? Sections { get; set; }
        public string? Body { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public bool? Published { get; set; }
        public bool? IncludeInFooterColumn1 { get; set; }
        public bool? IncludeInFooterColumn2 { get; set; }
        public int? DisplayOrder { get; set; }
    }

    [HttpGet("/api/footer")]
    public async Task<IActionResult> GetFooter()
    {
        var store = (await _storeRepository.GetAllAsync(q => q)).OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id).FirstOrDefault();
        var allSettings = (await _settingRepository.GetAllAsync(q => q)).ToList();
        var settingsMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in allSettings)
        {
            if (!string.IsNullOrWhiteSpace(s.Name) && !settingsMap.ContainsKey(s.Name))
                settingsMap[s.Name] = s.Value ?? string.Empty;
        }

        string GetSetting(string key, string fallback = "") =>
            settingsMap.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val) ? val.Trim() : fallback;

        var rawFooterJson = settingsMap.TryGetValue(FooterConfig.SettingKey, out var fj) ? fj : null;
        var footerCfg = FooterConfig.DeserializeOrDefault(rawFooterJson);

        var rawPhone = !string.IsNullOrWhiteSpace(footerCfg.SupportPhone)
            ? footerCfg.SupportPhone.Trim()
            : (!string.IsNullOrWhiteSpace(store?.CompanyPhoneNumber) ? store.CompanyPhoneNumber.Trim() : "021-91314014");
        var telHref = "tel:" + Regex.Replace(rawPhone, @"[^0-9+]", "");
        var phoneDisplay = ToPersianDigitsString(rawPhone);

        var activeFeatures = footerCfg.Features
            .Where(f => f.IsActive)
            .OrderBy(f => f.DisplayOrder)
            .Select(f => new
            {
                id = f.Id,
                key = f.Key,
                title = f.Title,
                subtitle = f.Key == "support" && string.IsNullOrWhiteSpace(f.Subtitle) ? phoneDisplay : f.Subtitle,
                href = f.Key == "support" && string.IsNullOrWhiteSpace(f.Href) ? telHref : f.Href,
                hasChevron = f.HasChevron
            })
            .ToList();

        var activeSections = footerCfg.Sections
            .Where(sec => sec.IsActive)
            .OrderBy(sec => sec.DisplayOrder)
            .Select(sec => new
            {
                id = sec.Id,
                title = sec.Title,
                description = sec.Description ?? string.Empty,
                displayOrder = sec.DisplayOrder,
                links = sec.Links
                    .Where(l => l.IsActive)
                    .OrderBy(l => l.DisplayOrder)
                    .Select(l => new
                    {
                        id = l.Id,
                        title = l.Title,
                        href = l.Href,
                        openInNewTab = l.OpenInNewTab,
                        displayOrder = l.DisplayOrder
                    })
                    .ToList()
            })
            .ToList();

        var col1 = activeSections.ElementAtOrDefault(0);
        var col2 = activeSections.ElementAtOrDefault(1);

        var configuredSocials = settingsMap.TryGetValue(SocialLinkConfig.SettingKey, out var rawSocialJson) &&
                                !string.IsNullOrWhiteSpace(rawSocialJson)
            ? SocialLinkConfig.DeserializeOrDefault(rawSocialJson)
            : SocialLinkConfig.CreateDefaults();

        var footerSocialLinks = configuredSocials
            .Where(s => s.IsActive && s.ShowInFooter && !string.IsNullOrWhiteSpace(s.Url))
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Title)
            .Select(s => new
            {
                id = s.Id,
                platform = s.Platform,
                title = s.Title,
                url = s.Url,
                handle = s.Handle,
                displayOrder = s.DisplayOrder
            })
            .ToList();

        string ResolveSocialUrl(string platform, string legacyKey)
        {
            var matched = configuredSocials
                .Where(s => s.IsActive && s.ShowInFooter && !string.IsNullOrWhiteSpace(s.Url) &&
                            string.Equals(s.Platform, platform, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.DisplayOrder)
                .FirstOrDefault();
            if (matched != null) return matched.Url;

            var legacy = GetSetting(legacyKey);
            return SocialLinkConfig.IsBoilerplateUrl(legacy) ? string.Empty : legacy;
        }

        return Ok(new
        {
            store = new
            {
                name = footerCfg.StoreName,
                companyName = string.IsNullOrWhiteSpace(store?.CompanyName) ? "فروشگاه تخصصی ویدئو پروژکتور دای‌تک" : store.CompanyName.Trim(),
                phone = rawPhone,
                phoneDisplay,
                telHref,
                supportLabel = footerCfg.SupportLabel,
                socialHeading = footerCfg.SocialHeading,
                address = string.IsNullOrWhiteSpace(store?.CompanyAddress) ||
                          store.CompanyAddress.Contains("your company country", StringComparison.OrdinalIgnoreCase)
                    ? "تهران، میدان ولیعصر، خیابان فلسطین"
                    : store.CompanyAddress.Trim(),
                aboutDescription = footerCfg.AboutDescription,
                copyright = string.IsNullOrWhiteSpace(footerCfg.CopyrightLine2)
                    ? footerCfg.CopyrightLine1
                    : $"{footerCfg.CopyrightLine1} — {footerCfg.CopyrightLine2}",
                copyrightLine1 = footerCfg.CopyrightLine1,
                copyrightLine2 = footerCfg.CopyrightLine2,
                showEnamad = footerCfg.ShowEnamad,
                enamadHref = footerCfg.EnamadHref,
                showSamandehi = footerCfg.ShowSamandehi,
                samandehiHref = footerCfg.SamandehiHref
            },
            features = activeFeatures,
            sections = activeSections,
            column1 = col1 != null
                ? (object)new { title = col1.title, links = col1.links }
                : new { title = "دای‌تک", links = Array.Empty<object>() },
            column2 = col2 != null
                ? (object)new { title = col2.title, links = col2.links }
                : new { title = "دسترسی سریع", links = Array.Empty<object>() },
            socials = new
            {
                instagram = ResolveSocialUrl("instagram", "storeinformationsettings.instagramlink"),
                telegram = ResolveSocialUrl("telegram", "storeinformationsettings.telegramlink"),
                whatsapp = ResolveSocialUrl("whatsapp", "storeinformationsettings.whatsapplink"),
                twitter = ResolveSocialUrl("twitter", "storeinformationsettings.twitterlink"),
                youtube = ResolveSocialUrl("youtube", "storeinformationsettings.youtubelink"),
                linkedin = ResolveSocialUrl("linkedin", "storeinformationsettings.linkedinlink"),
                aparat = ResolveSocialUrl("aparat", "storeinformationsettings.aparatlink"),
                facebook = ResolveSocialUrl("facebook", "storeinformationsettings.facebooklink")
            },
            socialLinks = footerSocialLinks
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

    private static readonly Regex UnsafeHtmlBlockRegex = new(
        @"<(script|iframe|object|embed|style|link|meta|base|form)\b[^>]*>[\s\S]*?</\1\s*>|<(script|iframe|object|embed|link|meta|base)\b[^>]*/?>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex EventHandlerAttrRegex = new(
        @"\s+on[a-z]+\s*=\s*(?:""[^""]*""|'[^']*'|[^\s>]+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex UnsafeHrefAttrRegex = new(
        @"(href|src|action)\s*=\s*([""']?)\s*(?:javascript:|vbscript:|data\s*:\s*text/html)[^""'>\s]*\2",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static string SanitizeHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var clean = UnsafeHtmlBlockRegex.Replace(html, string.Empty);
        clean = EventHandlerAttrRegex.Replace(clean, string.Empty);
        clean = UnsafeHrefAttrRegex.Replace(clean, "$1=\"#\"");
        return clean.Trim();
    }

    private static string ToPersianDigits(int number) => ToPersianDigitsString(number.ToString());

    private static string ToPersianDigitsString(string str)
    {
        if (string.IsNullOrEmpty(str)) return string.Empty;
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
