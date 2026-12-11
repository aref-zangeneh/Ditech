using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Topics;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Models.Blogs;
using System.Text.RegularExpressions;

namespace Presentation.Areas.Admin.Controllers;

public partial class BlogController : BaseAdminController
{
    private const string BlogPrefix = "Blog-";
    private static readonly Regex ImgSrcRegex = new(@"<img[^>]+src=[""']([^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex LeadingImgBlockRegex = new(@"^\s*<p>\s*<img[^>]*>\s*</p>\s*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IRepository<Topic> _topicRepository;
    private readonly IPermissionService _permissionService;
    private readonly INotificationService _notificationService;

    public BlogController(
        IRepository<Topic> topicRepository,
        IPermissionService permissionService,
        INotificationService notificationService)
    {
        _topicRepository = topicRepository;
        _permissionService = permissionService;
        _notificationService = notificationService;
    }

    public IActionResult Index() => RedirectToAction(nameof(List));

    public IActionResult BlogPosts() => RedirectToAction(nameof(List));

    public async Task<IActionResult> List(string q = null)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        var allTopics = await _topicRepository.GetAllAsync(query => query);
        var blogTopics = allTopics
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) &&
                        t.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.DisplayOrder)
            .ThenByDescending(t => t.Id)
            .ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            blogTopics = blogTopics.Where(t =>
                (t.Title?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.SystemName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.MetaKeywords?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.MetaDescription?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        var model = new BlogPostAdminListModel
        {
            SearchQuery = q ?? string.Empty,
            Posts = blogTopics.Select(MapToModel).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        return View(new BlogPostAdminModel
        {
            CoverImageUrl = "/images/blog1.png",
            DisplayOrder = 1,
            FeaturedOnHomepage = true,
            Published = true
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(BlogPostAdminModel model, bool continueEditing = false)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(nameof(model.Title), "عنوان مقاله الزامی است.");
            return View(model);
        }

        var cleanSlug = NormalizeSlug(model.Slug, model.Title);
        var systemName = $"{BlogPrefix}{cleanSlug}";

        var existing = (await _topicRepository.GetAllAsync(
            q => q.Where(t => t.SystemName == systemName))).FirstOrDefault();
        if (existing != null)
        {
            systemName = $"{systemName}-{DateTime.UtcNow:HHmmss}";
        }

        var topic = new Topic
        {
            SystemName = systemName,
            Title = model.Title.Trim(),
            Body = CombineCoverAndBody(model.CoverImageUrl, model.Body, model.Title),
            MetaDescription = (model.Excerpt ?? string.Empty).Trim(),
            MetaKeywords = (model.Tags ?? string.Empty).Trim(),
            MetaTitle = string.IsNullOrWhiteSpace(model.MetaTitle) ? model.Title.Trim() : model.MetaTitle.Trim(),
            DisplayOrder = model.DisplayOrder,
            IncludeInSitemap = model.FeaturedOnHomepage,
            Published = model.Published,
            AccessibleWhenStoreClosed = true,
            TopicTemplateId = 1,
            Password = string.Empty
        };

        await _topicRepository.InsertAsync(topic, publishEvent: false);
        _notificationService.SuccessNotification("مطلب بلاگ جدید با موفقیت ثبت شد.");

        return continueEditing
            ? RedirectToAction(nameof(Edit), new { id = topic.Id })
            : RedirectToAction(nameof(List));
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        var topic = await _topicRepository.GetByIdAsync(id);
        if (topic == null || !topic.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            return RedirectToAction(nameof(List));

        return View(MapToModel(topic));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(BlogPostAdminModel model, bool continueEditing = false)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        var topic = await _topicRepository.GetByIdAsync(model.Id);
        if (topic == null || !topic.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            return RedirectToAction(nameof(List));

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(nameof(model.Title), "عنوان مقاله الزامی است.");
            return View(model);
        }

        var cleanSlug = NormalizeSlug(model.Slug, model.Title);
        topic.SystemName = $"{BlogPrefix}{cleanSlug}";
        topic.Title = model.Title.Trim();
        topic.Body = CombineCoverAndBody(model.CoverImageUrl, model.Body, model.Title);
        topic.MetaDescription = (model.Excerpt ?? string.Empty).Trim();
        topic.MetaKeywords = (model.Tags ?? string.Empty).Trim();
        topic.MetaTitle = string.IsNullOrWhiteSpace(model.MetaTitle) ? model.Title.Trim() : model.MetaTitle.Trim();
        topic.DisplayOrder = model.DisplayOrder;
        topic.IncludeInSitemap = model.FeaturedOnHomepage;
        topic.Published = model.Published;

        await _topicRepository.UpdateAsync(topic, publishEvent: false);
        _notificationService.SuccessNotification("تغییرات مطلب بلاگ با موفقیت ذخیره شد.");

        return continueEditing
            ? RedirectToAction(nameof(Edit), new { id = topic.Id })
            : RedirectToAction(nameof(List));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
            return AccessDeniedView();

        var topic = await _topicRepository.GetByIdAsync(id);
        if (topic == null || !topic.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            return RedirectToAction(nameof(List));

        await _topicRepository.DeleteAsync(topic, publishEvent: false);
        _notificationService.SuccessNotification("مطلب بلاگ با موفقیت حذف شد.");

        return RedirectToAction(nameof(List));
    }

    private static BlogPostAdminModel MapToModel(Topic topic)
    {
        var rawBody = topic.Body ?? string.Empty;
        var imgMatch = ImgSrcRegex.Match(rawBody);
        var cover = imgMatch.Success ? imgMatch.Groups[1].Value.Trim() : "/images/blog1.png";
        var cleanBody = LeadingImgBlockRegex.Replace(rawBody, string.Empty).Trim();
        var slug = topic.SystemName.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase)
            ? topic.SystemName[BlogPrefix.Length..]
            : topic.SystemName;

        return new BlogPostAdminModel
        {
            Id = topic.Id,
            Slug = slug,
            SystemName = topic.SystemName,
            Title = topic.Title ?? string.Empty,
            CoverImageUrl = cover,
            Excerpt = topic.MetaDescription ?? string.Empty,
            Tags = topic.MetaKeywords ?? string.Empty,
            Body = cleanBody,
            MetaTitle = topic.MetaTitle ?? string.Empty,
            DisplayOrder = topic.DisplayOrder,
            FeaturedOnHomepage = topic.IncludeInSitemap,
            Published = topic.Published
        };
    }

    private static string NormalizeSlug(string slug, string fallbackTitle)
    {
        var raw = string.IsNullOrWhiteSpace(slug) ? fallbackTitle : slug;
        if (raw.StartsWith(BlogPrefix, StringComparison.OrdinalIgnoreCase))
            raw = raw[BlogPrefix.Length..];

        var cleaned = Regex.Replace(raw.Trim(), @"\s+", "-");
        cleaned = Regex.Replace(cleaned, @"[^a-zA-Z0-9\u0600-\u06FF\-_]", "");
        return string.IsNullOrWhiteSpace(cleaned) ? $"post-{DateTime.UtcNow:yyyyMMddHHmmss}" : cleaned;
    }

    private static string CombineCoverAndBody(string coverImageUrl, string body, string title)
    {
        var cleanBody = LeadingImgBlockRegex.Replace(body ?? string.Empty, string.Empty).Trim();
        var cover = string.IsNullOrWhiteSpace(coverImageUrl) ? "/images/blog1.png" : coverImageUrl.Trim();
        var safeAlt = (title ?? "مقاله دای‌تک").Replace("\"", "");
        return $"<p><img src=\"{cover}\" alt=\"{safeAlt}\" /></p>{cleanBody}";
    }
}
