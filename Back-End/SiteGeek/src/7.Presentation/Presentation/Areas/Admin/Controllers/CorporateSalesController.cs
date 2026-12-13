using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.CorporateSales;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class CorporateSalesController : BaseAdminController
    {
        private const long MaxHeroImageBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly HashSet<string> AllowedImageMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif", "image/avif"
        };

        private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "new", "in_progress", "quoted", "completed", "archived"
        };

        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly IRepository<Setting> _settingRepository;
        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<PictureBinary> _pictureBinaryRepository;

        public CorporateSalesController(
            IPermissionService permissionService,
            INotificationService notificationService,
            IRepository<GenericAttribute> genericAttributeRepository,
            IRepository<Setting> settingRepository,
            IRepository<Picture> pictureRepository,
            IRepository<PictureBinary> pictureBinaryRepository)
        {
            _permissionService = permissionService;
            _notificationService = notificationService;
            _genericAttributeRepository = genericAttributeRepository;
            _settingRepository = settingRepository;
            _pictureRepository = pictureRepository;
            _pictureBinaryRepository = pictureBinaryRepository;
        }

        private async Task<CorporateSalesPageConfig> LoadContentAsync()
        {
            var setting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == CorporateSalesPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            return CorporateSalesPageConfig.DeserializeOrDefault(setting?.Value);
        }

        private async Task SaveContentSettingAsync(CorporateSalesPageConfig config)
        {
            var json = CorporateSalesPageConfig.Serialize(config);
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == CorporateSalesPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = CorporateSalesPageConfig.SettingKey,
                    Value = json,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }
        }

        public virtual async Task<IActionResult> Index(string status = "all", string q = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attrs = (await _genericAttributeRepository.GetAllAsync(
                query => query.Where(a => a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                                          a.Key == CorporateSalesRequestRecord.AttributeKey)))
                .OrderByDescending(a => a.Id)
                .ToList();

            var all = attrs
                .Select(a => CorporateSalesRequestRecord.Deserialize(a.Value, a.Id))
                .Where(r => r != null)
                .Cast<CorporateSalesRequestRecord>()
                .ToList();

            ViewBag.TotalCount = all.Count;
            ViewBag.UnreadCount = all.Count(x => !x.IsRead);
            ViewBag.SelectedStatus = string.IsNullOrWhiteSpace(status) ? "all" : status.Trim().ToLowerInvariant();
            ViewBag.SearchQuery = q ?? string.Empty;
            ViewBag.PageContent = await LoadContentAsync();

            IEnumerable<CorporateSalesRequestRecord> filtered = all;
            if (ViewBag.SelectedStatus == "unread")
                filtered = filtered.Where(x => !x.IsRead);
            else if (ViewBag.SelectedStatus != "all")
                filtered = filtered.Where(x => string.Equals(x.Status, (string)ViewBag.SelectedStatus, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(q))
            {
                var needle = q.Trim().ToLowerInvariant();
                filtered = filtered.Where(x =>
                    $"{x.TrackingCode} {x.OrganizationName} {x.Phone} {x.ActivityType} {x.Message} {x.AdminNote}"
                        .ToLowerInvariant()
                        .Contains(needle));
            }

            return View(filtered.ToList());
        }

        public virtual async Task<IActionResult> Details(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                                  a.Key == CorporateSalesRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
            {
                _notificationService.ErrorNotification("درخواست خرید سازمانی مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            var record = CorporateSalesRequestRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            if (!record.IsRead)
            {
                record.IsRead = true;
                record.UpdatedOnUtc = DateTime.UtcNow;
                attr.Value = CorporateSalesRequestRecord.Serialize(record);
                attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
                await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);
            }

            return View(record);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UpdateStatus(int id, string status, bool isRead, string adminNote)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                                  a.Key == CorporateSalesRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
            {
                _notificationService.ErrorNotification("درخواست مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            var record = CorporateSalesRequestRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            var normalizedStatus = (status ?? "new").Trim().ToLowerInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
                normalizedStatus = "new";

            record.Status = normalizedStatus;
            record.IsRead = isRead;
            record.AdminNote = (adminNote ?? string.Empty).Trim();
            record.UpdatedOnUtc = DateTime.UtcNow;

            attr.Value = CorporateSalesRequestRecord.Serialize(record);
            attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
            await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

            _notificationService.SuccessNotification("وضعیت و یادداشت درخواست خرید سازمانی با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                                  a.Key == CorporateSalesRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr != null)
            {
                await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
                _notificationService.SuccessNotification("درخواست خرید سازمانی با موفقیت حذف شد.");
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public virtual async Task<IActionResult> HeroImage(int pictureId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return Forbid();

            var picture = await _pictureRepository.GetByIdAsync(pictureId);
            if (picture == null)
                return NotFound();

            var binary = (await _pictureBinaryRepository.GetAllAsync(
                q => q.Where(b => b.PictureId == pictureId))).FirstOrDefault();

            if (binary == null || binary.BinaryData == null || binary.BinaryData.Length == 0)
                return NotFound();

            return File(binary.BinaryData, string.IsNullOrWhiteSpace(picture.MimeType) ? "image/jpeg" : picture.MimeType);
        }

        [HttpPost]
        [RequestSizeLimit(MaxHeroImageBytes)]
        public virtual async Task<IActionResult> SaveContent(
            string heroTitle,
            string heroDescription,
            string heroImageUrl,
            string heroImageAlt,
            bool resetHeroImage,
            IFormFile heroImageFile,
            string consultationLabel,
            string consultationPhone,
            string benefitsTitle,
            string[] benefitIcons,
            string[] benefitTitles,
            string[] benefitSubtitles,
            string introParagraph,
            string formTitle)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var current = await LoadContentAsync();

            int? targetPictureId = current.HeroImagePictureId;
            var targetImageUrl = (heroImageUrl ?? string.Empty).Trim();

            if (resetHeroImage)
            {
                targetPictureId = null;
                targetImageUrl = CorporateSalesPageConfig.DefaultHeroImageUrl;
            }
            else if (heroImageFile != null && heroImageFile.Length > 0)
            {
                if (heroImageFile.Length > MaxHeroImageBytes)
                {
                    _notificationService.ErrorNotification("حجم تصویر انتخابی نباید بیشتر از ۵ مگابایت باشد.");
                    return RedirectToAction(nameof(Index));
                }

                var mimeType = (heroImageFile.ContentType ?? string.Empty).Trim().ToLowerInvariant();
                if (!AllowedImageMimeTypes.Contains(mimeType))
                {
                    _notificationService.ErrorNotification("فرمت تصویر مجاز نیست. فرمت‌های مجاز: JPG، PNG، WEBP، GIF، AVIF.");
                    return RedirectToAction(nameof(Index));
                }

                if (mimeType == "image/jpg")
                    mimeType = "image/jpeg";

                byte[] bytes;
                using (var ms = new MemoryStream())
                {
                    await heroImageFile.CopyToAsync(ms);
                    bytes = ms.ToArray();
                }

                var picture = new Picture
                {
                    MimeType = mimeType,
                    SeoFilename = $"corporate-sales-hero-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    AltAttribute = string.IsNullOrWhiteSpace(heroImageAlt) ? "خرید سازمانی دای‌تک" : heroImageAlt.Trim(),
                    TitleAttribute = "تصویر صفحه خرید سازمانی دای‌تک",
                    IsNew = false,
                    VirtualPath = string.Empty
                };

                await _pictureRepository.InsertAsync(picture, publishEvent: false);
                await _pictureBinaryRepository.InsertAsync(new PictureBinary
                {
                    PictureId = picture.Id,
                    BinaryData = bytes
                }, publishEvent: false);

                targetPictureId = picture.Id;
                targetImageUrl = $"/api/pictures/{picture.Id}";
            }
            else if (!string.IsNullOrWhiteSpace(targetImageUrl) &&
                     !string.Equals(targetImageUrl, current.HeroImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                // Admin manually changed URL to an external or static asset URL
                targetPictureId = null;
            }

            var benefits = new List<CorporateSalesBenefitItem>();
            var count = Math.Max(benefitTitles?.Length ?? 0, benefitSubtitles?.Length ?? 0);
            for (var i = 0; i < count; i++)
            {
                var title = i < (benefitTitles?.Length ?? 0) ? (benefitTitles[i] ?? string.Empty).Trim() : string.Empty;
                var subtitle = i < (benefitSubtitles?.Length ?? 0) ? (benefitSubtitles[i] ?? string.Empty).Trim() : string.Empty;
                var icon = i < (benefitIcons?.Length ?? 0) ? (benefitIcons[i] ?? "repair").Trim() : "repair";
                if (!string.IsNullOrWhiteSpace(title) || !string.IsNullOrWhiteSpace(subtitle))
                {
                    benefits.Add(new CorporateSalesBenefitItem
                    {
                        Icon = icon,
                        Title = title,
                        Subtitle = subtitle
                    });
                }
            }

            var updated = new CorporateSalesPageConfig
            {
                HeroTitle = heroTitle ?? string.Empty,
                HeroDescription = heroDescription ?? string.Empty,
                HeroImagePictureId = targetPictureId,
                HeroImageUrl = targetImageUrl,
                HeroImageAlt = heroImageAlt ?? string.Empty,
                ConsultationLabel = consultationLabel ?? string.Empty,
                ConsultationPhone = consultationPhone ?? string.Empty,
                BenefitsTitle = benefitsTitle ?? string.Empty,
                Benefits = benefits,
                IntroParagraph = introParagraph ?? string.Empty,
                FormTitle = formTitle ?? string.Empty
            };

            await SaveContentSettingAsync(updated);
            _notificationService.SuccessNotification("محتوای متنی، توضیحی و تصویری صفحه «خرید سازمانی» با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
