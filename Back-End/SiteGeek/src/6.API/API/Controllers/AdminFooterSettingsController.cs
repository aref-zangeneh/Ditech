#nullable enable
using API.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Storefront;

namespace API.Controllers;

/// <summary>
/// Admin API for managing DaiTech dynamic Footer sections, texts, links, features,
/// support phone, badges, and copyright lines.
/// </summary>
[ApiController]
public class AdminFooterSettingsController : ControllerBase
{
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public AdminFooterSettingsController(
        IRepository<Setting> settingRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IConfiguration configuration)
    {
        _settingRepository = settingRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _configuration = configuration;
    }

    private async Task<(bool Ok, IActionResult? Error)> EnsureAdminAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return (false, Unauthorized(new { message = "احراز هویت مدیر الزامی است." }));

        var customer = await _customerRepository.GetByIdAsync(customerId.Value, includeDeleted: false);
        if (customer == null || customer.Deleted || !customer.Active)
            return (false, Unauthorized(new { message = "حساب کاربری معتبر نیست." }));

        var adminRoles = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Administrators" && r.Active)))
            .Select(r => r.Id)
            .ToHashSet();

        var mappings = await _customerRoleMappingRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id));

        if (!mappings.Any(m => adminRoles.Contains(m.CustomerRoleId)))
            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی فقط برای مدیر سیستم مجاز است." }));

        return (true, null);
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

    [HttpGet("/api/admin/footer-config")]
    public async Task<IActionResult> GetFooterConfig()
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var cfg = await LoadAsync();
        return Ok(new { footer = cfg });
    }

    [HttpPut("/api/admin/footer-config")]
    public async Task<IActionResult> UpdateFooterConfig([FromBody] FooterConfig? request)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات تنظیمات فوتر ارسال نشده است." });

        var sanitized = FooterConfig.Sanitize(request);
        await SaveAsync(sanitized);
        return Ok(new { footer = sanitized });
    }

    [HttpPost("/api/admin/footer-config/reset")]
    public async Task<IActionResult> ResetFooterConfig()
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var defaults = FooterConfig.CreateDefault();
        await SaveAsync(defaults);
        return Ok(new { footer = defaults });
    }
}
