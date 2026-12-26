using API.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SharedKernel.Settings.ProductRequests;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/product-requests")]
public class ProductRequestsController : ControllerBase
{
    private const long MaxHeroImageBytes = 5 * 1024 * 1024; // 5 MB

    // Accepts Iranian mobile (09xxxxxxxxx) or Iranian landline (0xxxxxxxxxx / 8-11 digits starting with 0)
    private static readonly Regex PhoneRegex = new(@"^0\d{9,10}$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "new", "sourcing", "available", "unavailable", "archived"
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

    public ProductRequestsController(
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

    #region Public & Admin CMS Content (Texts, Descriptions & Hero Image — Form Fields Fixed)

    [HttpGet("content")]
    public async Task<IActionResult> GetContent()
    {
        var config = await LoadContentAsync();
        return Ok(config);
    }

    [HttpPut("content")]
    public async Task<IActionResult> UpdateContent([FromBody] ProductRequestPageConfig request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "محتوای صفحه درخواست محصول ارسال نشده است." });

        var current = await LoadContentAsync();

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

        var sanitized = ProductRequestPageConfig.Sanitize(request);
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

        var picture = new Picture
        {
            MimeType = mimeType,
            SeoFilename = $"product-request-hero-{DateTime.UtcNow:yyyyMMddHHmmss}",
            AltAttribute = string.IsNullOrWhiteSpace(alt) ? "درخواست محصول ناموجود دای‌تک" : alt.Trim(),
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

        var config = await LoadContentAsync();
        config.HeroImagePictureId = picture.Id;
        config.HeroImageUrl = $"/api/pictures/{picture.Id}";
        if (!string.IsNullOrWhiteSpace(alt))
            config.HeroImageAlt = alt.Trim();

        var sanitized = ProductRequestPageConfig.Sanitize(config);
        await SaveContentAsync(sanitized);

        return Ok(new
        {
            pictureId = picture.Id,
            heroImageUrl = sanitized.HeroImageUrl,
            content = sanitized
        });
    }

    #endregion

    #region Submit & Manage Product Requests (All 5 Figma Fields)

    [HttpPost]
    [EnableRateLimiting("public-form")]
    public async Task<IActionResult> SubmitRequest([FromBody] SubmitProductRequestModel request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات فرم ارسال نشده است." });

        var productName = (request.ProductName ?? string.Empty).Trim();
        var rawUrl = (request.ProductUrl ?? string.Empty).Trim();
        var phoneRaw = NormalizeDigits(request.Phone ?? string.Empty).Replace("-", "").Replace(" ", "");
        var email = (request.Email ?? string.Empty).Trim();
        var description = (request.Description ?? string.Empty).Trim();

        if (productName.Length < 2)
            return BadRequest(new { message = "لطفاً نام یا مدل محصول مورد نظر را وارد کنید." });

        if (productName.Length > 250)
            return BadRequest(new { message = "نام محصول نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد." });

        var normalizedUrl = string.Empty;
        if (!string.IsNullOrWhiteSpace(rawUrl))
        {
            if (rawUrl.Length > 1000)
                return BadRequest(new { message = "لینک محصول نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد." });

            var candidate = rawUrl.Contains("://") ? rawUrl : $"https://{rawUrl}";
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var parsedUri) ||
                (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(parsedUri.Host) ||
                !parsedUri.Host.Contains('.'))
            {
                return BadRequest(new { message = "لینک محصول واردشده معتبر نیست (مثال: https://example.com/product)." });
            }

            normalizedUrl = parsedUri.ToString();
        }

        if (!PhoneRegex.IsMatch(phoneRaw))
            return BadRequest(new { message = "شماره تماس معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹ یا ۰۲۱۹۱۳۱۴۰۱۴)." });

        if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email))
            return BadRequest(new { message = "نشانی ایمیل واردشده معتبر نیست." });

        if (description.Length > 3000)
            return BadRequest(new { message = "توضیحات نمی‌تواند بیشتر از ۳۰۰۰ کاراکتر باشد." });

        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        var now = DateTime.UtcNow;
        var trackingCode = $"PR-{now:yyMMdd}-{RandomNumberGenerator.GetInt32(100000, 999999)}";
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;

        var record = new ProductRequestRecord
        {
            TrackingCode = trackingCode,
            ProductName = productName,
            ProductUrl = normalizedUrl,
            Phone = phoneRaw,
            Email = email,
            Description = description,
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
            KeyGroup = ProductRequestRecord.KeyGroup,
            Key = ProductRequestRecord.AttributeKey,
            Value = ProductRequestRecord.Serialize(record),
            StoreId = 0,
            CreatedOrUpdatedDateUtc = now
        };

        await _genericAttributeRepository.InsertAsync(attribute, publishEvent: false);
        record.Id = attribute.Id;

        return StatusCode(StatusCodes.Status201Created, new
        {
            id = record.Id,
            trackingCode = record.TrackingCode,
            productName = record.ProductName,
            productUrl = record.ProductUrl,
            phone = record.Phone,
            email = record.Email,
            description = record.Description,
            status = record.Status,
            createdOnUtc = record.CreatedOnUtc,
            confirmationMessage = "درخواست محصول شما با موفقیت ثبت شد. تیم تأمین دای‌تک موجودی و قیمت این محصول را بررسی کرده و در کوتاه‌ترین زمان به شما اطلاع می‌دهد."
        });
    }

    [HttpGet]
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
            query => query.Where(a => a.KeyGroup == ProductRequestRecord.KeyGroup &&
                                      a.Key == ProductRequestRecord.AttributeKey)))
            .OrderByDescending(a => a.Id)
            .ToList();

        var all = attrs
            .Select(a => ProductRequestRecord.Deserialize(a.Value, a.Id))
            .Where(r => r != null)
            .Cast<ProductRequestRecord>()
            .ToList();

        var unreadCount = all.Count(r => !r.IsRead);

        IEnumerable<ProductRequestRecord> filtered = all;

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
                $"{r.TrackingCode} {r.ProductName} {r.ProductUrl} {r.Phone} {r.Email} {r.Description} {r.AdminNote}"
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

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRequestById(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ProductRequestRecord.KeyGroup &&
                              a.Key == ProductRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست محصول مورد نظر یافت نشد." });

        var record = ProductRequestRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "درخواست محصول مورد نظر یافت نشد." });

        return Ok(record);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> UpdateRequest(int id, [FromBody] UpdateProductRequestModel request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات بروزرسانی ارسال نشده است." });

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ProductRequestRecord.KeyGroup &&
                              a.Key == ProductRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست محصول مورد نظر یافت نشد." });

        var record = ProductRequestRecord.Deserialize(attr.Value, attr.Id);
        if (record == null)
            return NotFound(new { message = "درخواست محصول مورد نظر یافت نشد." });

        if (request.IsRead.HasValue)
            record.IsRead = request.IsRead.Value;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var normalizedStatus = request.Status.Trim().ToLowerInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
                return BadRequest(new { message = "وضعیت نامعتبر است. مقادیر مجاز: new, sourcing, available, unavailable, archived" });
            record.Status = normalizedStatus;
        }

        if (request.AdminNote != null)
            record.AdminNote = request.AdminNote.Trim();

        record.UpdatedOnUtc = DateTime.UtcNow;

        attr.Value = ProductRequestRecord.Serialize(record);
        attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
        await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

        return Ok(record);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRequest(int id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        var attr = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.Id == id &&
                              a.KeyGroup == ProductRequestRecord.KeyGroup &&
                              a.Key == ProductRequestRecord.AttributeKey)))
            .FirstOrDefault();

        if (attr == null)
            return NotFound(new { message = "درخواست محصول مورد نظر یافت نشد." });

        await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
        return Ok(new { deleted = true, id });
    }

    #endregion

    #region Helpers

    private async Task<ProductRequestPageConfig> LoadContentAsync()
    {
        var setting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == ProductRequestPageConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return ProductRequestPageConfig.DeserializeOrDefault(setting?.Value);
    }

    private async Task SaveContentAsync(ProductRequestPageConfig config)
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
            return (false, Unauthorized(new { message = "برای دسترسی به مدیریت درخواست محصولات ابتدا با حساب مدیر وارد شوید." }));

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
            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجوز مدیریت بخش درخواست محصولات را ندارید." }));

        return (true, null);
    }

    #endregion
}

public class SubmitProductRequestModel
{
    public string ProductName { get; set; } = string.Empty;
    public string ProductUrl { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateProductRequestModel
{
    public bool? IsRead { get; set; }
    public string? Status { get; set; }
    public string? AdminNote { get; set; }
}
