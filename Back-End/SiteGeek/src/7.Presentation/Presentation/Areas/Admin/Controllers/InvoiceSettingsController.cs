using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Orders;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class InvoiceSettingsController : BaseAdminController
    {
        private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/png", "image/jpeg", "image/jpg", "image/webp"
        };
        private const long MaxStampBytes = 2 * 1024 * 1024;

        private readonly IRepository<Setting> _settingRepository;
        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<PictureBinary> _pictureBinaryRepository;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;

        public InvoiceSettingsController(
            IRepository<Setting> settingRepository,
            IRepository<Picture> pictureRepository,
            IRepository<PictureBinary> pictureBinaryRepository,
            IPermissionService permissionService,
            INotificationService notificationService)
        {
            _settingRepository = settingRepository;
            _pictureRepository = pictureRepository;
            _pictureBinaryRepository = pictureBinaryRepository;
            _permissionService = permissionService;
            _notificationService = notificationService;
        }

        private async Task<InvoiceSellerConfig> LoadConfigAsync()
        {
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == InvoiceSellerConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            return InvoiceSellerConfig.DeserializeOrDefault(existing?.Value);
        }

        private async Task SaveConfigAsync(InvoiceSellerConfig cfg)
        {
            var json = cfg.Serialize();
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == InvoiceSellerConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = InvoiceSellerConfig.SettingKey,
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

        [HttpGet]
        public virtual async Task<IActionResult> Index()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var cfg = await LoadConfigAsync();
            return View(cfg);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Index(InvoiceSellerConfig model, IFormFile? stampFile, bool removeStamp = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var current = await LoadConfigAsync();
            model.StampPictureId = current.StampPictureId;
            model.StampImageUrl = current.StampImageUrl;

            if (stampFile != null && stampFile.Length > 0)
            {
                if (stampFile.Length > MaxStampBytes)
                {
                    _notificationService.ErrorNotification("حجم تصویر مهر و امضا نباید بیشتر از ۲ مگابایت باشد.");
                    return View(model);
                }

                var mimeType = (stampFile.ContentType ?? string.Empty).Trim().ToLowerInvariant();
                if (!AllowedMimeTypes.Contains(mimeType))
                {
                    _notificationService.ErrorNotification("فرمت تصویر مهر مجاز نیست. فرمت‌های مجاز: PNG، JPG، WEBP.");
                    return View(model);
                }

                if (mimeType == "image/jpg") mimeType = "image/jpeg";

                byte[] bytes;
                using (var ms = new MemoryStream())
                {
                    await stampFile.CopyToAsync(ms);
                    bytes = ms.ToArray();
                }

                var pic = new Picture
                {
                    MimeType = mimeType,
                    SeoFilename = $"daitech-invoice-stamp-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    AltAttribute = "مهر و امضای فروشنده دای‌تک",
                    TitleAttribute = "مهر و امضای فروشنده دای‌تک",
                    IsNew = false,
                    VirtualPath = string.Empty
                };
                await _pictureRepository.InsertAsync(pic, publishEvent: false);
                await _pictureBinaryRepository.InsertAsync(new PictureBinary
                {
                    PictureId = pic.Id,
                    BinaryData = bytes
                }, publishEvent: false);

                model.StampPictureId = pic.Id;
                model.StampImageUrl = $"/api/pictures/{pic.Id}";
            }
            else if (removeStamp)
            {
                model.StampPictureId = null;
                model.StampImageUrl = string.Empty;
            }

            await SaveConfigAsync(InvoiceSellerConfig.Sanitize(model));
            _notificationService.SuccessNotification("اطلاعات فروشنده فاکتور رسمی با موفقیت ذخیره شد و بلافاصله روی تمامی فاکتورهای مشتریان و پنل ادمین اعمال می‌گردد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public virtual async Task<IActionResult> StampImage(int id)
        {
            if (id <= 0) return NotFound();
            var pic = await _pictureRepository.GetByIdAsync(id);
            if (pic == null) return NotFound();
            var bin = (await _pictureBinaryRepository.GetAllAsync(q => q.Where(b => b.PictureId == id))).FirstOrDefault();
            if (bin?.BinaryData == null || bin.BinaryData.Length == 0) return NotFound();
            return File(bin.BinaryData, string.IsNullOrWhiteSpace(pic.MimeType) ? "image/png" : pic.MimeType);
        }
    }
}
