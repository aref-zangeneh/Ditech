using Application.Configuration;
using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Social;
using System.Text.RegularExpressions;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class SocialLinksController : BaseAdminController
    {
        private static readonly Dictionary<string, string> LegacySettingKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            ["instagram"] = "storeinformationsettings.instagramlink",
            ["telegram"] = "storeinformationsettings.telegramlink",
            ["whatsapp"] = "storeinformationsettings.whatsapplink",
            ["twitter"] = "storeinformationsettings.twitterlink",
            ["youtube"] = "storeinformationsettings.youtubelink",
            ["linkedin"] = "storeinformationsettings.linkedinlink",
            ["aparat"] = "storeinformationsettings.aparatlink",
            ["facebook"] = "storeinformationsettings.facebooklink"
        };

        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<Setting> _settingRepository;

        public SocialLinksController(
            IPermissionService permissionService,
            INotificationService notificationService,
            IRepository<Setting> settingRepository)
        {
            _permissionService = permissionService;
            _notificationService = notificationService;
            _settingRepository = settingRepository;
        }

        private async Task<List<SocialLinkConfig>> LoadSocialLinksAsync()
        {
            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == SocialLinkConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null || string.IsNullOrWhiteSpace(existing.Value))
            {
                var defaults = SocialLinkConfig.CreateDefaults();
                await SaveSocialLinksAsync(defaults);
                return defaults;
            }

            return SocialLinkConfig.DeserializeOrDefault(existing.Value)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .ToList();
        }

        private async Task SaveSocialLinksAsync(List<SocialLinkConfig> items)
        {
            var ordered = items
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .ToList();
            var json = SocialLinkConfig.Serialize(ordered);

            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == SocialLinkConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = SocialLinkConfig.SettingKey,
                    Value = json,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }

            await SyncLegacySettingsAsync(ordered);
        }

        private async Task SyncLegacySettingsAsync(List<SocialLinkConfig> items)
        {
            var activeByPlatform = items
                .Where(x => x.IsActive && !string.IsNullOrWhiteSpace(x.Url))
                .GroupBy(x => x.Platform.ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.DisplayOrder).First().Url, StringComparer.OrdinalIgnoreCase);

            var allSettings = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.StoreId == 0),
                includeDeleted: false)).ToList();

            foreach (var (platform, settingKey) in LegacySettingKeys)
            {
                var value = activeByPlatform.TryGetValue(platform, out var url) ? url : string.Empty;
                var existing = allSettings.FirstOrDefault(s =>
                    string.Equals(s.Name, settingKey, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    if (!string.Equals(existing.Value, value, StringComparison.Ordinal))
                    {
                        existing.Value = value;
                        await _settingRepository.UpdateAsync(existing, publishEvent: false);
                    }
                }
                else if (!string.IsNullOrWhiteSpace(value))
                {
                    await _settingRepository.InsertAsync(new Setting
                    {
                        Name = settingKey,
                        Value = value,
                        StoreId = 0
                    }, publishEvent: false);
                }
            }
        }

        private static string NormalizeId(string raw, string fallback)
        {
            var cleaned = Regex.Replace((raw ?? string.Empty).Trim().ToLowerInvariant(), @"[^a-z0-9_\-]+", "-").Trim('-');
            return string.IsNullOrWhiteSpace(cleaned) ? fallback : cleaned;
        }

        public virtual async Task<IActionResult> Index()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var links = await LoadSocialLinksAsync();
            return View(links);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var existing = await LoadSocialLinksAsync();
            var model = new SocialLinkConfig
            {
                Platform = "instagram",
                IsActive = true,
                ShowInFooter = true,
                ShowInLogin = true,
                DisplayOrder = existing.Count > 0 ? existing.Max(x => x.DisplayOrder) + 1 : 1
            };
            ViewBag.IsEdit = false;
            return View("CreateOrEdit", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create(SocialLinkConfig model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            if (string.IsNullOrWhiteSpace(model.Url) ||
                !(model.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)))
            {
                _notificationService.ErrorNotification("لینک شبکه اجتماعی معتبر نیست (باید با https:// یا http:// شروع شود).");
                ViewBag.IsEdit = false;
                return View("CreateOrEdit", model);
            }

            var list = await LoadSocialLinksAsync();
            model.Platform = (model.Platform ?? "custom").Trim().ToLowerInvariant();
            model.Id = NormalizeId(string.IsNullOrWhiteSpace(model.Id) ? model.Platform : model.Id, $"social-{list.Count + 1}");
            model.Title = string.IsNullOrWhiteSpace(model.Title) ? model.Platform : model.Title.Trim();
            model.Url = model.Url.Trim();
            model.Handle = (model.Handle ?? string.Empty).Trim();

            if (list.Any(x => string.Equals(x.Id, model.Id, StringComparison.OrdinalIgnoreCase)))
                model.Id = $"{model.Id}-{list.Count + 1}";

            list.Add(model);
            await SaveSocialLinksAsync(list);
            _notificationService.SuccessNotification("شبکه اجتماعی جدید با موفقیت اضافه شد.");
            return RedirectToAction(nameof(Index));
        }

        public virtual async Task<IActionResult> Edit(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var list = await LoadSocialLinksAsync();
            var item = list.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            if (item == null)
                return RedirectToAction(nameof(Index));

            ViewBag.IsEdit = true;
            return View("CreateOrEdit", item);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Edit(SocialLinkConfig model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            if (string.IsNullOrWhiteSpace(model.Url) ||
                !(model.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) ||
                  model.Url.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)))
            {
                _notificationService.ErrorNotification("لینک شبکه اجتماعی معتبر نیست.");
                ViewBag.IsEdit = true;
                return View("CreateOrEdit", model);
            }

            var list = await LoadSocialLinksAsync();
            var idx = list.FindIndex(x => string.Equals(x.Id, model.Id, StringComparison.OrdinalIgnoreCase));
            if (idx < 0)
                return RedirectToAction(nameof(Index));

            model.Platform = (model.Platform ?? "custom").Trim().ToLowerInvariant();
            model.Title = string.IsNullOrWhiteSpace(model.Title) ? model.Platform : model.Title.Trim();
            model.Url = model.Url.Trim();
            model.Handle = (model.Handle ?? string.Empty).Trim();

            list[idx] = model;
            await SaveSocialLinksAsync(list);
            _notificationService.SuccessNotification("تغییرات شبکه اجتماعی با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> Toggle(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var list = await LoadSocialLinksAsync();
            var item = list.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                await SaveSocialLinksAsync(list);
                _notificationService.SuccessNotification(item.IsActive ? "شبکه اجتماعی فعال شد." : "شبکه اجتماعی غیرفعال شد.");
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(string id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var list = await LoadSocialLinksAsync();
            list.RemoveAll(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            await SaveSocialLinksAsync(list);
            _notificationService.SuccessNotification("شبکه اجتماعی با موفقیت حذف شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> ResetDefaults()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            await SaveSocialLinksAsync(SocialLinkConfig.CreateDefaults());
            _notificationService.SuccessNotification("شبکه‌های اجتماعی به مقادیر پیش‌فرض دای‌تک بازنشانی شدند.");
            return RedirectToAction(nameof(Index));
        }
    }
}
