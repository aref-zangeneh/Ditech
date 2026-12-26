using API.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Media;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Payment;
using System.Text.RegularExpressions;

namespace API.Controllers;

/// <summary>
/// Admin JWT API for managing multiple Online IPGs and BNPL Installment gateways
/// (SnappPay, DigiPay, TorobPay, custom) with custom logo uploads.
/// </summary>
[ApiController]
[Route("api/admin/payment-methods")]
public class AdminPaymentMethodsController : ControllerBase
{
    private static readonly HashSet<string> AllowedLogoMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "image/jpg", "image/webp", "image/gif"
    };

    private static string? DetectSafeRasterMime(byte[] bytes)
    {
        if (bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return "image/png";
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return "image/jpeg";
        if (bytes.Length >= 6 && bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38)
            return "image/gif";
        if (bytes.Length >= 12 && bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
            bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
            return "image/webp";
        return null;
    }
    private const long MaxLogoBytes = 2 * 1024 * 1024;

    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IRepository<Picture> _pictureRepository;
    private readonly IRepository<PictureBinary> _pictureBinaryRepository;
    private readonly IConfiguration _configuration;

    public AdminPaymentMethodsController(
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

    private async Task<List<PaymentMethodConfig>> LoadMethodsAsync()
    {
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null || string.IsNullOrWhiteSpace(existing.Value))
        {
            var defaults = PaymentMethodConfig.CreateDefaults();
            await SaveMethodsAsync(defaults);
            return defaults;
        }

        return PaymentMethodConfig.DeserializeOrDefault(existing.Value)
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Title)
            .ToList();
    }

    private async Task SaveMethodsAsync(List<PaymentMethodConfig> methods)
    {
        var ordered = methods.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Title).ToList();
        var json = PaymentMethodConfig.Serialize(ordered);

        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        if (existing == null)
        {
            await _settingRepository.InsertAsync(new Setting
            {
                Name = PaymentMethodConfig.SettingKey,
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

    private static string NormalizeId(string raw, string fallback)
    {
        var cleaned = Regex.Replace((raw ?? string.Empty).Trim().ToLowerInvariant(), @"[^a-z0-9_\-]+", "-").Trim('-');
        return string.IsNullOrWhiteSpace(cleaned) ? fallback : cleaned;
    }

    private static object MapAdminDto(PaymentMethodConfig m) => new
    {
        id = m.Id,
        systemName = m.SystemName,
        title = m.Title,
        description = m.Description,
        category = m.Category,
        categoryLabel = PaymentMethodConfig.GetCategoryLabel(m.Category),
        providerType = m.ProviderType,
        isActive = m.IsActive,
        isSandbox = m.IsSandbox,
        isDefault = m.IsDefault,
        displayOrder = m.DisplayOrder,
        additionalFee = m.AdditionalFee,
        commissionPercent = m.CommissionPercent,
        minOrderAmount = m.MinOrderAmount,
        maxOrderAmount = m.MaxOrderAmount,
        merchantId = m.MerchantId,
        terminalId = m.TerminalId,
        clientId = m.ClientId,
        username = m.Username,
        baseUrl = m.BaseUrl,
        callbackUrl = m.CallbackUrl,
        iconKey = m.IconKey,
        logoUrl = m.ResolveEffectiveLogoUrl(),
        logoPictureId = m.LogoPictureId,
        installmentCount = m.InstallmentCount,
        installmentSubtitle = m.InstallmentSubtitle,
        bnplPurchaseType = m.BnplPurchaseType,
        hasCredentials = m.HasConfiguredCredentials(),
        hasSecret = !string.IsNullOrWhiteSpace(m.Password) || !string.IsNullOrWhiteSpace(m.ClientSecret) || !string.IsNullOrWhiteSpace(m.ApiKey)
    };

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var methods = await LoadMethodsAsync();
        return Ok(new { paymentMethods = methods.Select(MapAdminDto).ToList() });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertPaymentMethodRequest request)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (request == null || string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "عنوان درگاه پرداخت الزامی است." });

        var methods = await LoadMethodsAsync();
        var baseId = NormalizeId(string.IsNullOrWhiteSpace(request.Id) ? request.ProviderType : request.Id, $"gateway-{methods.Count + 1}");
        var uniqueId = baseId;
        var suffix = 2;
        while (methods.Any(m => m.Id.Equals(uniqueId, StringComparison.OrdinalIgnoreCase)))
            uniqueId = $"{baseId}-{suffix++}";

        var category = string.IsNullOrWhiteSpace(request.Category) ? "online_gateway" : request.Category.Trim().ToLowerInvariant();
        var provider = string.IsNullOrWhiteSpace(request.ProviderType) ? "custom" : request.ProviderType.Trim().ToLowerInvariant();
        var item = new PaymentMethodConfig
        {
            Id = uniqueId,
            SystemName = string.IsNullOrWhiteSpace(request.SystemName)
                ? $"Payments.{char.ToUpperInvariant(uniqueId[0])}{uniqueId[1..]}"
                : request.SystemName.Trim(),
            Title = request.Title.Trim(),
            Description = (request.Description ?? string.Empty).Trim(),
            Category = category,
            ProviderType = provider,
            IsActive = request.IsActive ?? true,
            IsSandbox = provider == "sandbox" ? true : (request.IsSandbox ?? true),
            IsDefault = request.IsDefault ?? false,
            DisplayOrder = request.DisplayOrder ?? (methods.Count > 0 ? methods.Max(m => m.DisplayOrder) + 1 : 1),
            AdditionalFee = request.AdditionalFee ?? 0m,
            CommissionPercent = request.CommissionPercent ?? 0m,
            MinOrderAmount = request.MinOrderAmount,
            MaxOrderAmount = request.MaxOrderAmount,
            MerchantId = (request.MerchantId ?? string.Empty).Trim(),
            TerminalId = (request.TerminalId ?? string.Empty).Trim(),
            ApiKey = (request.ApiKey ?? string.Empty).Trim(),
            ClientId = (request.ClientId ?? string.Empty).Trim(),
            ClientSecret = (request.ClientSecret ?? string.Empty).Trim(),
            Username = (request.Username ?? string.Empty).Trim(),
            Password = (request.Password ?? string.Empty).Trim(),
            BaseUrl = string.IsNullOrWhiteSpace(request.BaseUrl)
                ? PaymentMethodConfig.GetDefaultBaseUrl(provider)
                : request.BaseUrl.Trim(),
            CallbackUrl = string.IsNullOrWhiteSpace(request.CallbackUrl)
                ? $"/payment/callback/{uniqueId}"
                : request.CallbackUrl.Trim(),
            IconKey = string.IsNullOrWhiteSpace(request.IconKey) ? provider : request.IconKey.Trim(),
            LogoUrl = !string.IsNullOrWhiteSpace(request.LogoUrl)
                ? request.LogoUrl.Trim()
                : PaymentMethodConfig.ResolveBuiltInLogo(provider, request.IconKey ?? provider),
            InstallmentCount = category == "installment" ? Math.Max(2, request.InstallmentCount ?? 4) : 1,
            InstallmentSubtitle = (request.InstallmentSubtitle ?? string.Empty).Trim(),
            BnplPurchaseType = string.IsNullOrWhiteSpace(request.BnplPurchaseType) ? "bnpl" : request.BnplPurchaseType.Trim()
        };

        if (item.IsDefault)
        {
            foreach (var m in methods) m.IsDefault = false;
        }

        methods.Add(item);
        await SaveMethodsAsync(methods);

        return Ok(new { paymentMethod = MapAdminDto(item) });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpsertPaymentMethodRequest request)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (request == null || string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "عنوان درگاه پرداخت الزامی است." });

        var methods = await LoadMethodsAsync();
        var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (item == null)
            return NotFound(new { message = "درگاه پرداخت مورد نظر یافت نشد." });

        item.Title = request.Title.Trim();
        if (request.Description != null) item.Description = request.Description.Trim();
        if (!string.IsNullOrWhiteSpace(request.SystemName)) item.SystemName = request.SystemName.Trim();
        if (!string.IsNullOrWhiteSpace(request.Category)) item.Category = request.Category.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(request.ProviderType)) item.ProviderType = request.ProviderType.Trim().ToLowerInvariant();
        if (request.IsActive.HasValue) item.IsActive = request.IsActive.Value;
        if (request.IsSandbox.HasValue) item.IsSandbox = item.ProviderType == "sandbox" ? true : request.IsSandbox.Value;
        if (request.DisplayOrder.HasValue) item.DisplayOrder = request.DisplayOrder.Value;
        if (request.AdditionalFee.HasValue) item.AdditionalFee = request.AdditionalFee.Value;
        if (request.CommissionPercent.HasValue) item.CommissionPercent = request.CommissionPercent.Value;
        item.MinOrderAmount = request.MinOrderAmount;
        item.MaxOrderAmount = request.MaxOrderAmount;
        if (request.MerchantId != null) item.MerchantId = request.MerchantId.Trim();
        if (request.TerminalId != null) item.TerminalId = request.TerminalId.Trim();
        if (request.ClientId != null) item.ClientId = request.ClientId.Trim();
        if (!string.IsNullOrWhiteSpace(request.ClientSecret)) item.ClientSecret = request.ClientSecret.Trim();
        if (!string.IsNullOrWhiteSpace(request.ApiKey)) item.ApiKey = request.ApiKey.Trim();
        if (request.Username != null) item.Username = request.Username.Trim();
        if (!string.IsNullOrWhiteSpace(request.Password)) item.Password = request.Password.Trim();
        if (!string.IsNullOrWhiteSpace(request.BaseUrl)) item.BaseUrl = request.BaseUrl.Trim();
        if (!string.IsNullOrWhiteSpace(request.CallbackUrl)) item.CallbackUrl = request.CallbackUrl.Trim();
        if (!string.IsNullOrWhiteSpace(request.IconKey)) item.IconKey = request.IconKey.Trim();
        if (!string.IsNullOrWhiteSpace(request.LogoUrl)) item.LogoUrl = request.LogoUrl.Trim();
        if (request.InstallmentCount.HasValue)
            item.InstallmentCount = item.Category == "installment" ? Math.Max(2, request.InstallmentCount.Value) : 1;
        if (request.InstallmentSubtitle != null) item.InstallmentSubtitle = request.InstallmentSubtitle.Trim();
        if (!string.IsNullOrWhiteSpace(request.BnplPurchaseType)) item.BnplPurchaseType = request.BnplPurchaseType.Trim();

        if (request.IsDefault == true)
        {
            foreach (var m in methods) m.IsDefault = false;
            item.IsDefault = true;
        }
        else if (request.IsDefault == false)
        {
            item.IsDefault = false;
        }

        await SaveMethodsAsync(methods);
        return Ok(new { paymentMethod = MapAdminDto(item) });
    }

    [HttpPost("{id}/logo")]
    [RequestSizeLimit(MaxLogoBytes)]
    public async Task<IActionResult> UploadLogo(string id, IFormFile? file)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var methods = await LoadMethodsAsync();
        var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (item == null)
            return NotFound(new { message = "درگاه پرداخت مورد نظر یافت نشد." });

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل لوگوی درگاه انتخاب نشده است." });

        if (file.Length > MaxLogoBytes)
            return BadRequest(new { message = "حجم لوگو نباید بیشتر از ۲ مگابایت باشد." });

        var mimeType = (file.ContentType ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedLogoMimeTypes.Contains(mimeType))
            return BadRequest(new { message = "فرمت تصویر مجاز نیست. فرمت‌های مجاز: PNG، JPG، WEBP، GIF (آپلود SVG به دلایل امنیتی مجاز نیست)." });

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.CopyToAsync(ms);
            bytes = ms.ToArray();
        }

        var detectedMime = DetectSafeRasterMime(bytes);
        if (detectedMime == null)
            return BadRequest(new { message = "محتوای فایل باینری تصویر معتبر نیست (فقط PNG، JPEG، WEBP یا GIF واقعی مجاز است)." });
        mimeType = detectedMime;

        var picture = new Picture
        {
            MimeType = mimeType,
            SeoFilename = $"payment-gateway-{item.Id}-{DateTime.UtcNow:yyyyMMddHHmmss}",
            AltAttribute = item.Title,
            TitleAttribute = item.Title,
            IsNew = false,
            VirtualPath = string.Empty
        };

        await _pictureRepository.InsertAsync(picture, publishEvent: false);
        await _pictureBinaryRepository.InsertAsync(new PictureBinary
        {
            PictureId = picture.Id,
            BinaryData = bytes
        }, publishEvent: false);

        item.LogoPictureId = picture.Id;
        item.LogoUrl = $"/api/pictures/{picture.Id}";
        await SaveMethodsAsync(methods);

        return Ok(new
        {
            pictureId = picture.Id,
            logoUrl = item.LogoUrl,
            paymentMethod = MapAdminDto(item)
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var methods = await LoadMethodsAsync();
        var item = methods.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (item == null)
            return NotFound(new { message = "درگاه پرداخت مورد نظر یافت نشد." });

        methods.Remove(item);
        await SaveMethodsAsync(methods);

        return Ok(new { ok = true, deletedId = id });
    }

    public sealed class UpsertPaymentMethodRequest
    {
        [JsonProperty("id")] public string? Id { get; set; }
        [JsonProperty("systemName")] public string? SystemName { get; set; }
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("description")] public string? Description { get; set; }
        [JsonProperty("category")] public string? Category { get; set; }
        [JsonProperty("providerType")] public string? ProviderType { get; set; }
        [JsonProperty("isActive")] public bool? IsActive { get; set; }
        [JsonProperty("isSandbox")] public bool? IsSandbox { get; set; }
        [JsonProperty("isDefault")] public bool? IsDefault { get; set; }
        [JsonProperty("displayOrder")] public int? DisplayOrder { get; set; }
        [JsonProperty("additionalFee")] public decimal? AdditionalFee { get; set; }
        [JsonProperty("commissionPercent")] public decimal? CommissionPercent { get; set; }
        [JsonProperty("minOrderAmount")] public decimal? MinOrderAmount { get; set; }
        [JsonProperty("maxOrderAmount")] public decimal? MaxOrderAmount { get; set; }
        [JsonProperty("merchantId")] public string? MerchantId { get; set; }
        [JsonProperty("terminalId")] public string? TerminalId { get; set; }
        [JsonProperty("apiKey")] public string? ApiKey { get; set; }
        [JsonProperty("clientId")] public string? ClientId { get; set; }
        [JsonProperty("clientSecret")] public string? ClientSecret { get; set; }
        [JsonProperty("username")] public string? Username { get; set; }
        [JsonProperty("password")] public string? Password { get; set; }
        [JsonProperty("baseUrl")] public string? BaseUrl { get; set; }
        [JsonProperty("callbackUrl")] public string? CallbackUrl { get; set; }
        [JsonProperty("iconKey")] public string? IconKey { get; set; }
        [JsonProperty("logoUrl")] public string? LogoUrl { get; set; }
        [JsonProperty("installmentCount")] public int? InstallmentCount { get; set; }
        [JsonProperty("installmentSubtitle")] public string? InstallmentSubtitle { get; set; }
        [JsonProperty("bnplPurchaseType")] public string? BnplPurchaseType { get; set; }
    }
}
