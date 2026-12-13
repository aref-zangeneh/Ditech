using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Storefront;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class SearchOffersSettingsController : BaseAdminController
    {
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<Setting> _settingRepository;

        public SearchOffersSettingsController(
            IPermissionService permissionService,
            INotificationService notificationService,
            IRepository<Setting> settingRepository)
        {
            _permissionService = permissionService;
            _notificationService = notificationService;
            _settingRepository = settingRepository;
        }

        private async Task<SearchAndOffersConfig> LoadConfigAsync()
        {
            var setting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == SearchAndOffersConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            return SearchAndOffersConfig.DeserializeOrDefault(setting?.Value);
        }

        public virtual async Task<IActionResult> Index()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var cfg = await LoadConfigAsync();
            return View(cfg);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Save(
            string popularSearchesText,
            string offersBannerTitle,
            string offersBannerSubtitle,
            string offersBannerEndDateUtc)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var parsedTerms = (popularSearchesText ?? string.Empty)
                .Split(new[] { '\r', '\n', ',', '،' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(16)
                .ToList();

            DateTime? parsedEndUtc = null;
            if (!string.IsNullOrWhiteSpace(offersBannerEndDateUtc) &&
                DateTime.TryParse(offersBannerEndDateUtc.Trim(), out var dt))
            {
                parsedEndUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            }

            var cfg = new SearchAndOffersConfig
            {
                PopularSearches = parsedTerms.Count > 0 ? parsedTerms : SearchAndOffersConfig.DefaultPopularSearches(),
                OffersBannerTitle = (offersBannerTitle ?? string.Empty).Trim(),
                OffersBannerSubtitle = (offersBannerSubtitle ?? string.Empty).Trim(),
                OffersBannerEndDateUtc = parsedEndUtc
            };

            var sanitized = SearchAndOffersConfig.DeserializeOrDefault(SearchAndOffersConfig.Serialize(cfg));
            var json = SearchAndOffersConfig.Serialize(sanitized);

            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == SearchAndOffersConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = SearchAndOffersConfig.SettingKey,
                    Value = json,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }

            _notificationService.SuccessNotification("تنظیمات جست‌وجوهای پرطرفدار و بنر تخفیف‌های شگفت‌انگیز ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
