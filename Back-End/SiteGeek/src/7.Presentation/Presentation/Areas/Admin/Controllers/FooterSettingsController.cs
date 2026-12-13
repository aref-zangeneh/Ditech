#nullable enable
using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Storefront;

namespace Presentation.Areas.Admin.Controllers;

/// <summary>
/// Admin Panel UI for managing DaiTech dynamic Footer sections (columns), texts, links,
/// service highlights, support phone, badges, and copyright lines.
/// Route: /Admin/FooterSettings
/// </summary>
public class FooterSettingsController : BaseAdminController
{
    private readonly IRepository<Setting> _settingRepository;
    private readonly IPermissionService _permissionService;
    private readonly INotificationService _notificationService;

    public FooterSettingsController(
        IRepository<Setting> settingRepository,
        IPermissionService permissionService,
        INotificationService notificationService)
    {
        _settingRepository = settingRepository;
        _permissionService = permissionService;
        _notificationService = notificationService;
    }

    private async Task<FooterConfig> LoadAsync()
    {
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == FooterConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return FooterConfig.DeserializeOrDefault(existing?.Value);
    }

    private async Task SaveAsync(FooterConfig cfg)
    {
        var json = cfg.Serialize();
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == FooterConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = FooterConfig.SettingKey,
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
    public async Task<IActionResult> Index()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
            return AccessDeniedView();

        var cfg = await LoadAsync();
        ViewBag.FooterConfigJson = cfg.Serialize();
        return View(cfg);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string? configJson)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
            return AccessDeniedView();

        if (string.IsNullOrWhiteSpace(configJson))
        {
            _notificationService.ErrorNotification("اطلاعات تنظیمات فوتر ارسال نشده است.");
            return RedirectToAction(nameof(Index));
        }

        var cfg = FooterConfig.DeserializeOrDefault(configJson);
        await SaveAsync(cfg);

        _notificationService.SuccessNotification("تنظیمات فوتر سایت با موفقیت ذخیره شد و بلافاصله در فروشگاه اعمال گردید.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reset()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
            return AccessDeniedView();

        await SaveAsync(FooterConfig.CreateDefault());
        _notificationService.SuccessNotification("تنظیمات فوتر به حالت پیش‌فرض دای‌تک بازگردانده شد.");
        return RedirectToAction(nameof(Index));
    }
}
