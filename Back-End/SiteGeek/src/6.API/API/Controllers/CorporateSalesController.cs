using API.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SharedKernel.Settings.CorporateSales;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/corporate-sales")]
public class CorporateSalesController : ControllerBase
{
    private const long MaxHeroImageBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly Regex MobileRegex = new(@"^(09\d{9}|0\d{10})$", RegexOptions.Compiled);

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "new", "in_progress", "quoted", "completed", "archived"
    };

    private static readonly HashSet<string> AllowedImageMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif", "image/avif"
    };

    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Picture> _pictureRepository;
    private readonly IRepository<PictureBinary> _pictureBinaryRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public CorporateSalesController(
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<Setting> settingRepository,
        IRepository<Picture> pictureRepository,
        IRepository<PictureBinary> pictureBinaryRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IConfiguration configuration)
    {
        _genericAttributeRepository = genericAttributeRepository;
        _settingRepository = settingRepository;
        _pictureRepository = pictureRepository;
        _pictureBinaryRepository = pictureBinaryRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _configuration = configuration;
    }

    #region Public & Admin Corporate Sales Page CMS Content (Texts, Descriptions & Hero Image)

    [HttpGet("content")]
    public async Task<IActionResult> GetContent()
    {
        var config = await LoadContentAsync();
        return Ok(config);
    }

    [HttpPut("content")]
    public async Task<IActionResult> UpdateContent([FromBody] CorporateSalesPageConfig request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "محتوای صفحه خرید سازمانی ارسال نشده است." });

        var current = await LoadContentAsync();

        // Preserve existing uploaded pictureId unless explicitly cleared (<= 0) or replaced with a custom URL
        if (request.HeroImagePictureId == null)
        {
            var requestedUrl = (request.HeroImageUrl ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(requestedUrl) ||
                string.Equals(requestedUrl, current.HeroImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                request.HeroImagePictureId = current.HeroImagePictureId;
            }
        }
        else if (request.HeroImagePictureId <= 0)
        {
            request.HeroImagePictureId = null;
        }

        var sanitized = CorporateSalesPageConfig.Sanitize(request);
        await SaveContentAsync(sanitized);

        return Ok(sanitized);
    }

    [HttpPost("hero-image")]
    [RequestSizeLimit(MaxHeroImageBytes)]
    public async Task<IActionResult> UploadHeroImage(IFormFile? file, [FromForm] string? alt = null)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل تصویر انتخاب نشده است." });

        if (file.Length > MaxHeroImageBytes)
            return BadRequest(new { message = "حجم تصویر نباید بیشتر از ۵ مگابایت باشد." });

        var mimeType = (file.ContentType ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedImageMimeTypes.Contains(mimeType))
            return BadRequest(new { message = "فرمت تصویر مجاز نیست. فرمت‌های مجاز: JPG، PNG، WEBP، GIF، AVIF." });

        if (mimeType == "image/jpg")
            mimeType = "image/jpeg";

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.CopyToAsync(ms);
            bytes = ms.ToArray();
        }

        var seoName = $"corporate-sales-hero-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var picture = new Picture
        {
            MimeType = mimeType,
            SeoFilename = seoName,
            AltAttribute = string.IsNullOrWhiteSpace(alt) ? "خرید سازمانی دای‌تک" : alt.Trim(),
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

        var config = await LoadContentAsync();
        config.HeroImagePictureId = picture.Id;
        config.HeroImageUrl = $"/api/pictures/{picture.Id}";
        if (!string.IsNullOrWhiteSpace(alt))
            config.HeroImageAlt = alt.Trim();

        var sanitized = CorporateSalesPageConfig.Sanitize(config);
        await SaveContentAsync(sanitized);

        return Ok(new
        {
            pictureId = picture.Id,
            heroImageUrl = sanitized.HeroImageUrl,
            content = sanitized
        });
    }

    #endregion

    #region Submit & Manage Corporate Sales Requests (All 4 Figma Fields)

    [HttpPost("requests")]
    [EnableRateLimiting("public-form")]
    public async Task<IActionResult> SubmitRequest([FromBody] SubmitCorporateSalesRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات فرم ارسال نشده است." });

        var organizationName = (request.OrganizationName ?? string.Empty).Trim();
        var phoneRaw = NormalizeDigits(request.Phone ?? string.Empty).Replace("-", "").Replace(" ", "");
        var activityType = (request.ActivityType ?? string.Empty).Trim();
        var message = (request.Message ?? string.Empty).Trim();

        if (organizationName.Length < 2)
            return BadRequest(new { message = "لطفاً نام سازمان یا شرکت را به‌درستی وارد کنید." });

        if (organizationName.Length > 200)
            return BadRequest(new { message = "نام سازمان یا شرکت نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد." });

        if (!MobileRegex.IsMatch(phoneRaw))
            return BadRequest(new { message = "شماره تماس معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹ یا ۰۲۱۹۱۳۱۴۰۱۴)." });

        if (activityType.Length < 2)
            return BadRequest(new { message = "لطفاً نوع فعالیت سازمان یا شرکت را وارد کنید." });

        if (activityType.Length > 200)
            return BadRequest(new { message = "نوع فعالیت نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد." });

        if (message.Length < 5)
            return BadRequest(new { message = "لطفاً متن پیام خود را کامل‌تر (حداقل ۵ کاراکتر) وارد کنید." });

        if (message.Length > 4000)
            return BadRequest(new { message = "متن پیام نمی‌تواند بیشتر از ۴۰۰۰ کاراکتر باشد." });

        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        var now = DateTime.UtcNow;
        var trackingCode = $"CS-{now:yyMMdd}-{RandomNumberGenerator.GetInt32(100000, 999999)}";
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;

        var record = new CorporateSalesRequestRecord
        {
            TrackingCode = trackingCode,
            OrganizationName = organizationName,
            Phone = phoneRaw,
            ActivityType = activityType,
            Message = message,
            CustomerId = customerId,
            IpAddress = ipAddress,
            IsRead = false,
            Status = "new",
            AdminNote = string.Empty,
            CreatedOnUtc = now,
            UpdatedOnUtc = now
        };

        var attribute = new GenericAttribute
        {
            EntityId = customerId ?? 0,
            KeyGroup = CorporateSalesRequestRecord.KeyGroup,
            Key = CorporateSalesRequestRecord.AttributeKey,
            Value = CorporateSalesRequestRecord.Serialize(record),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        };

        await _genericAttributeRepository.InsertAsync(attribute, publishEvent: false);
        record.Id = attribute.Id;

        return StatusCode(StatusCodes.Status201Created, new
        {
            id = record.Id,
            trackingCode = record.TrackingCode,
            organizationName = record.OrganizationName,
            phone = record.Phone,
            activityType = record.ActivityType,
            message = record.Message,
            status = record.Status,
            createdOnUtc = record.CreatedOnUtc,
            confirmationMessage = "درخواست خرید سازمانی شما با موفقیت ثبت شد. کارشناسان فروش سازمانی دای‌تک در کوتاه‌ترین زمان با شما تماس خواهند گرفت."
        });
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests(
        [FromQuery] string? status = null,
        [FromQuery] bool? unreadOnly = null,
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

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

        var unreadCount = all.Count(r => !r.IsRead);

        IEnumerable<CorporateSalesRequestRecord> filtered = all;

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToLowerInvariant();
            filtered = filtered.Where(r => string.Equals(r.Status, st, StringComparison.OrdinalIgnoreCase));
        }

        if (unreadOnly == true)
            filtered = filtered.Where(r => !r.IsRead);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var needle = q.Trim().ToLowerInvariant();
            filtered = filtered.Where(r =>
                $"{r.TrackingCode} {r.OrganizationName} {r.Phone} {r.ActivityType} {r.Message} {r.AdminNote}"
                    .ToLowerInvariant()
                    .Contains(needle));
        }

        var filteredList = filtered.ToList();
        var items = filteredList
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            items,
            totalCount = filteredList.Count,
            totalAll = all.Count,
            unreadCount,
            page,
            pageSize
        });
    }

    [HttpGet("requests/{id:int}")]
    public async Task<IActionResult> GetRequestById(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                              a.Key == CorporateSalesRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست مورد نظر یافت نشد." });

        var record = CorporateSalesRequestRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "درخواست مورد نظر یافت نشد." });

        return Ok(record);
    }

    [HttpPatch("requests/{id:int}")]
    public async Task<IActionResult> UpdateRequest(int id, [FromBody] UpdateCorporateSalesRequestModel request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات بروزرسانی ارسال نشده است." });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                              a.Key == CorporateSalesRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست مورد نظر یافت نشد." });

        var record = CorporateSalesRequestRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "درخواست مورد نظر یافت نشد." });

        if (request.IsRead.HasValue)
            record.IsRead = request.IsRead.Value;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var normalizedStatus = request.Status.Trim().ToLowerInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
                return BadRequest(new { message = "وضعیت نامعتبر است. مقادیر مجاز: new, in_progress, quoted, completed, archived" });
            record.Status = normalizedStatus;
        }

        if (request.AdminNote != null)
            record.AdminNote = request.AdminNote.Trim();

        record.UpdatedOnUtc = DateTime.UtcNow;

        attr.Value = CorporateSalesRequestRecord.Serialize(record);
        attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
        await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

        return Ok(record);
    }

    [HttpDelete("requests/{id:int}")]
    public async Task<IActionResult> DeleteRequest(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == CorporateSalesRequestRecord.KeyGroup &&
                              a.Key == CorporateSalesRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست مورد نظر یافت نشد." });

        await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
        return Ok(new { deleted = true, id });
    }

    #endregion

    #region Helpers

    private async Task<CorporateSalesPageConfig> LoadContentAsync()
    {
        var setting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == CorporateSalesPageConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return CorporateSalesPageConfig.DeserializeOrDefault(setting?.Value);
    }

    private async Task SaveContentAsync(CorporateSalesPageConfig config)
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

    private static string NormalizeDigits(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var chars = input.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            var c = chars[i];
            if (c >= '\u06F0' && c <= '\u06F9')
                chars[i] = (char)('0' + (c - '\u06F0'));
            else if (c >= '\u0660' && c <= '\u0669')
                chars[i] = (char)('0' + (c - '\u0660'));
        }

        return new string(chars);
    }

    private async Task<(bool Ok, IActionResult? Error)> EnsureAdminAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (customerId == null)
            return (false, Unauthorized(new { message = "برای دسترسی به مدیریت خرید سازمانی ابتدا با حساب مدیر وارد شوید." }));

        var customer = await _customerRepository.GetByIdAsync(customerId.Value);
        if (customer == null || customer.Deleted || !customer.Active)
            return (false, Unauthorized(new { message = "حساب کاربری معتبر نیست." }));

        var adminRole = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Administrators"))).FirstOrDefault();

        if (adminRole == null)
            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "نقش مدیریت در سیستم یافت نشد." }));

        var isAdmin = (await _customerRoleMappingRepository.GetAllAsync(
            q => q.Where(m => m.CustomerId == customer.Id && m.CustomerRoleId == adminRole.Id)))
            .Any();

        if (!isAdmin)
            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجوز مدیریت بخش خرید سازمانی را ندارید." }));

        return (true, null);
    }

    #endregion
}

public class SubmitCorporateSalesRequest
{
    public string OrganizationName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class UpdateCorporateSalesRequestModel
{
    public bool? IsRead { get; set; }
    public string? Status { get; set; }
    public string? AdminNote { get; set; }
}
