#nullable enable
using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Integrations;

namespace Presentation.Areas.Admin.Controllers;

/// <summary>
/// Admin Panel UI for configuring Neshan Maps Platform API keys (Web Map Key &amp; Service API Key),
/// map theme, and DaiTech store location coordinates.
/// Route: /Admin/NeshanSettings
/// </summary>
public class NeshanSettingsController : BaseAdminController
{
    private readonly IRepository<Setting> _settingRepository;
    private readonly IPermissionService _permissionService;
    private readonly INotificationService _notificationService;

    public NeshanSettingsController(
        IRepository<Setting> settingRepository,
        IPermissionService permissionService,
        INotificationService notificationService)
    {
        _settingRepository = settingRepository;
        _permissionService = permissionService;
        _notificationService = notificationService;
    }

    private async Task<NeshanMapConfig> LoadAsync()
    {
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == NeshanMapConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return NeshanMapConfig.DeserializeOrDefault(existing?.Value);
    }

    private async Task SaveAsync(NeshanMapConfig cfg)
    {
        var json = cfg.Serialize();
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == NeshanMapConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = NeshanMapConfig.SettingKey,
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
        ViewBag.HasEffectiveWebKey = !string.IsNullOrWhiteSpace(cfg.ResolveEffectiveWebKey());
        ViewBag.HasEffectiveServiceKey = !string.IsNullOrWhiteSpace(cfg.ResolveEffectiveServiceKey());
        return View(cfg);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(NeshanMapConfig model)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
            return AccessDeniedView();

        var sanitized = NeshanMapConfig.Sanitize(model);
        await SaveAsync(sanitized);

        _notificationService.SuccessNotification("تنظیمات سرویس نقشه «نشان» با موفقیت ذخیره شد و بلافاصله در کل سایت اعمال گردید.");
        return RedirectToAction(nameof(Index));
    }
}
