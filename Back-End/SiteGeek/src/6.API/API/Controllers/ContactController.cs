using API.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SharedKernel.Settings.Contact;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private static readonly Regex MobileRegex = new(@"^09\d{9}$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "new", "in_progress", "answered", "archived"
    };

    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public ContactController(
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<Setting> settingRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IConfiguration configuration)
    {
        _genericAttributeRepository = genericAttributeRepository;
        _settingRepository = settingRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _configuration = configuration;
    }

    #region Public Contact Page Config

    [HttpGet("info")]
    public async Task<IActionResult> GetContactInfo()
    {
        var setting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == ContactPageConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        var config = ContactPageConfig.DeserializeOrDefault(setting?.Value);
        return Ok(config);
    }

    [HttpPut("info")]
    public async Task<IActionResult> UpdateContactInfo([FromBody] ContactPageConfig request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات تماس ارسال نشده است." });

        var sanitized = ContactPageConfig.DeserializeOrDefault(ContactPageConfig.Serialize(request));
        var json = ContactPageConfig.Serialize(sanitized);

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == ContactPageConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = ContactPageConfig.SettingKey,
                Value = json,
                StoreId = 0
            }, publishEvent: false);
        }
        else
        {
            existing.Value = json;
            await _settingRepository.UpdateAsync(existing, publishEvent: false);
        }

        return Ok(sanitized);
    }

    #endregion

    #region Submit & Manage Contact Messages

    [HttpPost("messages")]
    [EnableRateLimiting("public-form")]
    public async Task<IActionResult> SubmitMessage([FromBody] SubmitContactMessageRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات فرم ارسال نشده است." });

        var fullName = (request.FullName ?? string.Empty).Trim();
        var phoneRaw = NormalizeDigits(request.Phone ?? string.Empty).Replace("-", "").Replace(" ", "");
        var email = (request.Email ?? string.Empty).Trim();
        var subject = (request.Subject ?? string.Empty).Trim();
        var message = (request.Message ?? string.Empty).Trim();

        if (fullName.Length < 2)
            return BadRequest(new { message = "لطفاً نام و نام خانوادگی خود را به‌درستی وارد کنید." });

        if (!MobileRegex.IsMatch(phoneRaw))
            return BadRequest(new { message = "شماره همراه معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹)." });

        if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email))
            return BadRequest(new { message = "نشانی ایمیل واردشده معتبر نیست." });

        if (subject.Length < 2)
            return BadRequest(new { message = "لطفاً موضوع پیام را وارد کنید." });

        if (message.Length < 5)
            return BadRequest(new { message = "لطفاً متن پیام خود را کامل‌تر (حداقل ۵ کاراکتر) وارد کنید." });

        if (message.Length > 4000)
            return BadRequest(new { message = "متن پیام نمی‌تواند بیشتر از ۴۰۰۰ کاراکتر باشد." });

        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        var now = DateTime.UtcNow;
        var trackingCode = $"DT-{now:yyMMdd}-{RandomNumberGenerator.GetInt32(100000, 999999)}";
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;

        var record = new ContactMessageRecord
        {
            TrackingCode = trackingCode,
            FullName = fullName,
            Phone = phoneRaw,
            Email = email,
            Subject = subject,
            Message = message,
            CustomerId = customerId,
            IpAddress = ipAddress,
            IsRead = false,
            Status = "new",
            AdminNote = string.Empty,
            CreatedOnUtc = now,
            UpdatedOnUtc = now
        };

        var attr = new GenericAttribute
        {
            EntityId = customerId ?? 0,
            KeyGroup = ContactMessageRecord.KeyGroup,
            Key = ContactMessageRecord.AttributeKey,
            Value = ContactMessageRecord.Serialize(record),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        };

        await _genericAttributeRepository.InsertAsync(attr, publishEvent: false);
        record.Id = attr.Id;

        // Store the assigned DB Id inside payload too for consistency
        attr.Value = ContactMessageRecord.Serialize(record);
        await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

        return Ok(new
        {
            ok = true,
            message = "پیام شما با موفقیت ثبت شد. کارشناسان دای‌تک در کوتاه‌ترین زمان با شما تماس خواهند گرفت.",
            ticket = record
        });
    }

    [HttpGet("messages")]
    public async Task<IActionResult> ListMessages(
        [FromQuery] string? status = null,
        [FromQuery] bool unreadOnly = false,
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var attrs = (await _genericAttributeRepository.GetAllAsync(
            query => query.Where(a => a.KeyGroup == ContactMessageRecord.KeyGroup &&
                                      a.Key == ContactMessageRecord.AttributeKey)))
            .OrderByDescending(a => a.Id)
            .ToList();

        var all = attrs
            .Select(a => ContactMessageRecord.Deserialize(a.Value, a.Id))
            .Where(r => r != null)
            .Cast<ContactMessageRecord>()
            .ToList();

        var totalAll = all.Count;
        var unreadCount = all.Count(x => !x.IsRead);

        IEnumerable<ContactMessageRecord> filtered = all;
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
        {
            var normStatus = status.Trim().ToLowerInvariant();
            filtered = filtered.Where(x => string.Equals(x.Status, normStatus, StringComparison.OrdinalIgnoreCase));
        }

        if (unreadOnly)
            filtered = filtered.Where(x => !x.IsRead);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var needle = NormalizeDigits(q).Trim().ToLowerInvariant();
            filtered = filtered.Where(x =>
                $"{x.TrackingCode} {x.FullName} {x.Phone} {x.Email} {x.Subject} {x.Message}"
                    .ToLowerInvariant()
                    .Contains(needle));
        }

        var filteredList = filtered.ToList();
        var totalFiltered = filteredList.Count;
        var paged = filteredList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new
        {
            messages = paged,
            unreadCount,
            totalAll,
            pagination = new
            {
                page,
                pageSize,
                totalItems = totalFiltered,
                totalPages = Math.Max(1, (int)Math.Ceiling(totalFiltered / (double)pageSize))
            }
        });
    }

    [HttpGet("messages/{id:int}")]
    public async Task<IActionResult> GetMessageById(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ContactMessageRecord.KeyGroup &&
                              a.Key == ContactMessageRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "پیام مورد نظر یافت نشد." });

        var record = ContactMessageRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "پیام مورد نظر یافت نشد." });

        return Ok(new { ticket = record });
    }

    [HttpPatch("messages/{id:int}")]
    public async Task<IActionResult> UpdateMessage(int id, [FromBody] UpdateContactMessageRequest request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات بروزرسانی ارسال نشده است." });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ContactMessageRecord.KeyGroup &&
                              a.Key == ContactMessageRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "پیام مورد نظر یافت نشد." });

        var record = ContactMessageRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "پیام مورد نظر یافت نشد." });

        if (request.IsRead.HasValue)
            record.IsRead = request.IsRead.Value;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var nextStatus = request.Status.Trim().ToLowerInvariant();
            if (!AllowedStatuses.Contains(nextStatus))
                return BadRequest(new { message = "وضعیت انتخاب‌شده معتبر نیست." });
            record.Status = nextStatus;
        }

        if (request.AdminNote != null)
            record.AdminNote = request.AdminNote.Trim();

        record.UpdatedOnUtc = DateTime.UtcNow;
        attr.Value = ContactMessageRecord.Serialize(record);
        attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
        await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

        return Ok(new { ok = true, ticket = record });
    }

    [HttpDelete("messages/{id:int}")]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ContactMessageRecord.KeyGroup &&
                              a.Key == ContactMessageRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "پیام مورد نظر یافت نشد." });

        await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
        return Ok(new { ok = true, id });
    }

    #endregion

    #region Helpers

    private async Task<(bool Ok, IActionResult? ErrorResult)> EnsureAdminAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return (false, Unauthorized(new { message = "برای مشاهده پیام‌های تماس با ما با حساب مدیریت وارد شوید." }));

        if (!await IsCustomerAdminAsync(customerId.Value))
            return (false, StatusCode(403, new { message = "شما دسترسی مشاهده پیام‌های تماس با ما را ندارید." }));

        return (true, null);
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

    private static string NormalizeDigits(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var chars = input.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] is >= '۰' and <= '۹')
                chars[i] = (char)('0' + (chars[i] - '۰'));
            else if (chars[i] is >= '٠' and <= '٩')
                chars[i] = (char)('0' + (chars[i] - '٠'));
        }
        return new string(chars);
    }

    #endregion

    public sealed class SubmitContactMessageRequest
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
    }

    public sealed class UpdateContactMessageRequest
    {
        public bool? IsRead { get; set; }
        public string? Status { get; set; }
        public string? AdminNote { get; set; }
    }
}
