using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.ProductRequests;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class ProductRequestsController : BaseAdminController
    {
        private const long MaxHeroImageBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly HashSet<string> AllowedImageMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif", "image/avif"
        };

        private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "new", "sourcing", "available", "unavailable", "archived"
        };

        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly IRepository<Setting> _settingRepository;
        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<PictureBinary> _pictureBinaryRepository;

        public ProductRequestsController(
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

        private async Task<ProductRequestPageConfig> LoadContentAsync()
        {
            var setting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == ProductRequestPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            return ProductRequestPageConfig.DeserializeOrDefault(setting?.Value);
        }

        private async Task SaveContentSettingAsync(ProductRequestPageConfig config)
        {
            var json = ProductRequestPageConfig.Serialize(config);
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == ProductRequestPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = ProductRequestPageConfig.SettingKey,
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
                query => query.Where(a => a.KeyGroup == ProductRequestRecord.KeyGroup &&
                                          a.Key == ProductRequestRecord.AttributeKey)))
                .OrderByDescending(a => a.Id)
                .ToList();

            var all = attrs
                .Select(a => ProductRequestRecord.Deserialize(a.Value, a.Id))
                .Where(r => r != null)
                .Cast<ProductRequestRecord>()
                .ToList();

            ViewBag.TotalCount = all.Count;
            ViewBag.UnreadCount = all.Count(x => !x.IsRead);
            ViewBag.SelectedStatus = string.IsNullOrWhiteSpace(status) ? "all" : status.Trim().ToLowerInvariant();
            ViewBag.SearchQuery = q ?? string.Empty;
            ViewBag.PageContent = await LoadContentAsync();

            IEnumerable<ProductRequestRecord> filtered = all;
            if (ViewBag.SelectedStatus == "unread")
                filtered = filtered.Where(x => !x.IsRead);
            else if (ViewBag.SelectedStatus != "all")
                filtered = filtered.Where(x => string.Equals(x.Status, (string)ViewBag.SelectedStatus, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(q))
            {
                var needle = q.Trim().ToLowerInvariant();
                filtered = filtered.Where(x =>
                    $"{x.TrackingCode} {x.ProductName} {x.ProductUrl} {x.Phone} {x.Email} {x.Description} {x.AdminNote}"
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
                                  a.KeyGroup == ProductRequestRecord.KeyGroup &&
                                  a.Key == ProductRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
            {
                _notificationService.ErrorNotification("درخواست محصول مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            var record = ProductRequestRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            if (!record.IsRead)
            {
                record.IsRead = true;
                record.UpdatedOnUtc = DateTime.UtcNow;
                attr.Value = ProductRequestRecord.Serialize(record);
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
                                  a.KeyGroup == ProductRequestRecord.KeyGroup &&
                                  a.Key == ProductRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
            {
                _notificationService.ErrorNotification("درخواست مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            var record = ProductRequestRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            var normalizedStatus = (status ?? "new").Trim().ToLowerInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
                normalizedStatus = "new";

            record.Status = normalizedStatus;
            record.IsRead = isRead;
            record.AdminNote = (adminNote ?? string.Empty).Trim();
            record.UpdatedOnUtc = DateTime.UtcNow;

            attr.Value = ProductRequestRecord.Serialize(record);
            attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
            await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

            _notificationService.SuccessNotification("وضعیت و یادداشت درخواست محصول با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == ProductRequestRecord.KeyGroup &&
                                  a.Key == ProductRequestRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr != null)
            {
                await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
                _notificationService.SuccessNotification("درخواست محصول با موفقیت حذف شد.");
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
                targetImageUrl = ProductRequestPageConfig.DefaultHeroImageUrl;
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
                    SeoFilename = $"product-request-hero-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    AltAttribute = string.IsNullOrWhiteSpace(heroImageAlt) ? "درخواست محصول ناموجود دای‌تک" : heroImageAlt.Trim(),
                    TitleAttribute = "تصویر صفحه درخواست محصول دای‌تک",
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
                targetPictureId = null;
            }

            var updated = new ProductRequestPageConfig
            {
                HeroImagePictureId = targetPictureId,
                HeroImageUrl = targetImageUrl,
                HeroImageAlt = heroImageAlt ?? string.Empty,
                HeroTitle = heroTitle ?? string.Empty,
                HeroDescription = heroDescription ?? string.Empty,
                ConsultationLabel = consultationLabel ?? string.Empty,
                ConsultationPhone = consultationPhone ?? string.Empty,
                FormTitle = formTitle ?? string.Empty
            };

            await SaveContentSettingAsync(updated);
            _notificationService.SuccessNotification("محتوای متنی، توضیحی و تصویری صفحه «درخواست محصول» با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
