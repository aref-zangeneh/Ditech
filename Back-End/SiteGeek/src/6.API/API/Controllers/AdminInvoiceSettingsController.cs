using API.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Orders;

namespace API.Controllers;

/// <summary>
/// Manages dynamic Seller Information displayed on DaiTech Official Invoices.
/// </summary>
[ApiController]
public class AdminInvoiceSettingsController : ControllerBase
{
    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "image/jpg", "image/webp"
    };
    private const long MaxStampBytes = 2 * 1024 * 1024;

    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IRepository<Picture> _pictureRepository;
    private readonly IRepository<PictureBinary> _pictureBinaryRepository;
    private readonly IConfiguration _configuration;

    public AdminInvoiceSettingsController(
        IRepository<Setting> settingRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IRepository<Picture> pictureRepository,
        IRepository<PictureBinary> pictureBinaryRepository,
        IConfiguration configuration)
    {
        _settingRepository = settingRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _pictureRepository = pictureRepository;
        _pictureBinaryRepository = pictureBinaryRepository;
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

    private async Task<InvoiceSellerConfig> LoadAsync()
    {
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == InvoiceSellerConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return InvoiceSellerConfig.DeserializeOrDefault(existing?.Value);
    }

    private async Task SaveAsync(InvoiceSellerConfig cfg)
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

    [HttpGet("/api/invoice/seller")]
    public async Task<IActionResult> GetPublicSellerInfo()
    {
        var cfg = await LoadAsync();
        return Ok(new { seller = cfg });
    }

    [HttpGet("/api/admin/invoice-seller")]
    public async Task<IActionResult> GetAdminSellerInfo()
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var cfg = await LoadAsync();
        return Ok(new { seller = cfg });
    }

    [HttpPut("/api/admin/invoice-seller")]
    public async Task<IActionResult> UpdateAdminSellerInfo([FromBody] UpdateSellerRequest request)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (request == null || string.IsNullOrWhiteSpace(request.SellerName))
            return BadRequest(new { message = "نام فروشنده الزامی است." });

        var current = await LoadAsync();
        var next = InvoiceSellerConfig.Sanitize(new InvoiceSellerConfig
        {
            SellerName = request.SellerName,
            NationalId = request.NationalId ?? current.NationalId,
            EconomicCode = request.EconomicCode ?? current.EconomicCode,
            RegistrationNumber = request.RegistrationNumber ?? current.RegistrationNumber,
            Province = request.Province ?? current.Province,
            City = request.City ?? current.City,
            PostalCode = request.PostalCode ?? current.PostalCode,
            Address = request.Address ?? current.Address,
            Phone = request.Phone ?? current.Phone,
            Website = request.Website ?? current.Website,
            InvoiceTitle = request.InvoiceTitle ?? current.InvoiceTitle,
            WatermarkText = request.WatermarkText ?? current.WatermarkText,
            SignatureTitle = request.SignatureTitle ?? current.SignatureTitle,
            FooterNote = request.FooterNote ?? current.FooterNote,
            StampPictureId = request.ClearStamp == true ? null : current.StampPictureId,
            StampImageUrl = request.ClearStamp == true ? string.Empty : current.StampImageUrl
        });

        await SaveAsync(next);
        return Ok(new { seller = next });
    }

    [HttpPost("/api/admin/invoice-seller/stamp")]
    [RequestSizeLimit(MaxStampBytes)]
    public async Task<IActionResult> UploadStamp(IFormFile? file)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل مهر انتخاب نشده است." });

        var mimeType = (file.ContentType ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedMimeTypes.Contains(mimeType))
            return BadRequest(new { message = "فرمت تصویر مجاز نیست." });
        if (mimeType == "image/jpg") mimeType = "image/jpeg";

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.CopyToAsync(ms);
            bytes = ms.ToArray();
        }

        var pic = new Picture
        {
            MimeType = mimeType,
            SeoFilename = $"daitech-invoice-stamp-{DateTime.UtcNow:yyyyMMddHHmmss}",
            AltAttribute = "مهر و امضای فروشنده",
            TitleAttribute = "مهر و امضای فروشنده",
            IsNew = false,
            VirtualPath = string.Empty
        };
        await _pictureRepository.InsertAsync(pic, publishEvent: false);
        await _pictureBinaryRepository.InsertAsync(new PictureBinary
        {
            PictureId = pic.Id,
            BinaryData = bytes
        }, publishEvent: false);

        var current = await LoadAsync();
        current.StampPictureId = pic.Id;
        current.StampImageUrl = $"/api/pictures/{pic.Id}";
        await SaveAsync(current);

        return Ok(new { pictureId = pic.Id, stampImageUrl = current.StampImageUrl, seller = current });
    }

    public sealed class UpdateSellerRequest
    {
        [JsonProperty("sellerName")] public string SellerName { get; set; } = string.Empty;
        [JsonProperty("nationalId")] public string? NationalId { get; set; }
        [JsonProperty("economicCode")] public string? EconomicCode { get; set; }
        [JsonProperty("registrationNumber")] public string? RegistrationNumber { get; set; }
        [JsonProperty("province")] public string? Province { get; set; }
        [JsonProperty("city")] public string? City { get; set; }
        [JsonProperty("postalCode")] public string? PostalCode { get; set; }
        [JsonProperty("address")] public string? Address { get; set; }
        [JsonProperty("phone")] public string? Phone { get; set; }
        [JsonProperty("website")] public string? Website { get; set; }
        [JsonProperty("invoiceTitle")] public string? InvoiceTitle { get; set; }
        [JsonProperty("watermarkText")] public string? WatermarkText { get; set; }
        [JsonProperty("signatureTitle")] public string? SignatureTitle { get; set; }
        [JsonProperty("footerNote")] public string? FooterNote { get; set; }
        [JsonProperty("clearStamp")] public bool? ClearStamp { get; set; }
    }
}
