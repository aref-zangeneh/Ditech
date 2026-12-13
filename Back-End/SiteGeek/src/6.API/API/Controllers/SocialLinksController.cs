using API.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Settings.Social;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/social-links")]
public class SocialLinksController : ControllerBase
{
    private static readonly HashSet<string> AllowedPlatforms = new(StringComparer.OrdinalIgnoreCase)
    {
        "instagram", "telegram", "whatsapp", "twitter", "youtube",
        "linkedin", "aparat", "facebook", "email", "custom"
    };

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

    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public SocialLinksController(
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

    [HttpGet]
    public async Task<IActionResult> GetSocialLinks(
        [FromQuery] string placement = "all",
        [FromQuery] bool includeInactive = false)
    {
        var all = await LoadConfiguredLinksAsync();

        var canIncludeInactive = includeInactive && await IsAdminRequestAsync();
        IEnumerable<SocialLinkConfig> filtered = all;

        if (!canIncludeInactive)
            filtered = filtered.Where(x => x.IsActive && !string.IsNullOrWhiteSpace(x.Url));

        var normPlacement = (placement ?? "all").Trim().ToLowerInvariant();
        if (normPlacement == "footer")
            filtered = filtered.Where(x => x.ShowInFooter);
        else if (normPlacement == "login")
            filtered = filtered.Where(x => x.ShowInLogin);

        var items = filtered
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Title)
            .Select(MapToDto)
            .ToList();

        var map = BuildLegacyMap(
            all.Where(x => x.IsActive && !string.IsNullOrWhiteSpace(x.Url)).ToList());

        return Ok(new
        {
            items,
            map
        });
    }

    [HttpPost]
    public async Task<IActionResult> UpsertSocialLink([FromBody] UpsertSocialLinkRequest request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات شبکه اجتماعی ارسال نشده است." });

        var validationError = ValidateRequest(request, out var sanitized);
        if (!string.IsNullOrEmpty(validationError))
            return BadRequest(new { message = validationError });

        var list = await LoadConfiguredLinksAsync();
        var existingIdx = list.FindIndex(x => string.Equals(x.Id, sanitized.Id, StringComparison.OrdinalIgnoreCase));

        if (existingIdx >= 0)
        {
            list[existingIdx] = sanitized;
        }
        else
        {
            if (sanitized.DisplayOrder <= 0)
                sanitized.DisplayOrder = list.Count > 0 ? list.Max(x => x.DisplayOrder) + 1 : 1;
            list.Add(sanitized);
        }

        await SaveConfiguredLinksAsync(list);
        await SyncLegacySettingsAsync(list);

        return Ok(new
        {
            message = "شبکه اجتماعی با موفقیت ذخیره شد.",
            item = MapToDto(sanitized),
            items = list.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title).Select(MapToDto).ToList()
        });
    }

    [HttpPut]
    public async Task<IActionResult> ReplaceSocialLinks([FromBody] ReplaceSocialLinksRequest request)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (request?.Items == null)
            return BadRequest(new { message = "لیست شبکه‌های اجتماعی ارسال نشده است." });

        var nextList = new List<SocialLinkConfig>();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < request.Items.Count; i++)
        {
            var entry = request.Items[i];
            if (entry == null) continue;

            var validationError = ValidateRequest(entry, out var sanitized);
            if (!string.IsNullOrEmpty(validationError))
                return BadRequest(new { message = $"ردیف {i + 1}: {validationError}" });

            if (!seenIds.Add(sanitized.Id))
                sanitized.Id = $"{sanitized.Id}-{i + 1}";

            if (sanitized.DisplayOrder <= 0)
                sanitized.DisplayOrder = i + 1;

            nextList.Add(sanitized);
        }

        await SaveConfiguredLinksAsync(nextList);
        await SyncLegacySettingsAsync(nextList);

        var ordered = nextList.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title).ToList();
        return Ok(new
        {
            message = "لیست شبکه‌های اجتماعی با موفقیت به‌روزرسانی شد.",
            items = ordered.Select(MapToDto).ToList(),
            map = BuildLegacyMap(ordered.Where(x => x.IsActive && !string.IsNullOrWhiteSpace(x.Url)).ToList())
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSocialLink(string id)
    {
        var (ok, errorResult) = await EnsureAdminAsync();
        if (!ok) return errorResult!;

        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(new { message = "شناسه شبکه اجتماعی نامعتبر است." });

        var list = await LoadConfiguredLinksAsync();
        var removed = list.RemoveAll(x => string.Equals(x.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
            return NotFound(new { message = "شبکه اجتماعی مورد نظر یافت نشد." });

        await SaveConfiguredLinksAsync(list);
        await SyncLegacySettingsAsync(list);

        return Ok(new
        {
            ok = true,
            id = id.Trim(),
            items = list.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title).Select(MapToDto).ToList()
        });
    }

    private async Task<List<SocialLinkConfig>> LoadConfiguredLinksAsync()
    {
        var allSettings = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == SocialLinkConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).ToList();

        var existing = allSettings.FirstOrDefault();
        if (existing != null && !string.IsNullOrWhiteSpace(existing.Value))
        {
            return SocialLinkConfig.DeserializeOrDefault(existing.Value)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .ToList();
        }

        var defaults = SocialLinkConfig.CreateDefaults();
        await SaveConfiguredLinksAsync(defaults);
        return defaults;
    }

    private async Task SaveConfiguredLinksAsync(List<SocialLinkConfig> items)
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

    private async Task<(bool Ok, IActionResult? ErrorResult)> EnsureAdminAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return (false, Unauthorized(new { message = "برای مدیریت شبکه‌های اجتماعی، احراز هویت مدیر الزامی است." }));

        if (!await IsCustomerAdminAsync(customerId.Value))
            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "دسترسی مدیریت شبکه‌های اجتماعی فقط برای مدیران سایت مجاز است." }));

        return (true, null);
    }

    private async Task<bool> IsAdminRequestAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        return customerId.HasValue && await IsCustomerAdminAsync(customerId.Value);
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

    private static string ValidateRequest(UpsertSocialLinkRequest req, out SocialLinkConfig result)
    {
        result = new SocialLinkConfig();

        var platform = (req.Platform ?? "custom").Trim().ToLowerInvariant();
        if (!AllowedPlatforms.Contains(platform))
            platform = "custom";

        var title = (req.Title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
            title = DefaultTitleForPlatform(platform);

        var url = (req.Url ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(url))
            return "وارد کردن آدرس (لینک) شبکه اجتماعی الزامی است.";

        if (!IsSafeUrl(url))
            return "فرمت لینک معتبر نیست (باید با https://، http://، mailto: یا tel: شروع شود).";

        var rawId = string.IsNullOrWhiteSpace(req.Id) ? platform : req.Id;
        var cleanId = Regex.Replace(rawId.Trim().ToLowerInvariant(), @"[^a-z0-9_\-]+", "-").Trim('-');
        if (string.IsNullOrWhiteSpace(cleanId))
            cleanId = platform;

        result = new SocialLinkConfig
        {
            Id = cleanId,
            Platform = platform,
            Title = title,
            Url = url,
            Handle = (req.Handle ?? string.Empty).Trim(),
            IsActive = req.IsActive ?? true,
            ShowInFooter = req.ShowInFooter ?? true,
            ShowInLogin = req.ShowInLogin ?? true,
            DisplayOrder = req.DisplayOrder ?? 0
        };
        return string.Empty;
    }

    private static bool IsSafeUrl(string url)
    {
        return url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("tel:", StringComparison.OrdinalIgnoreCase);
    }

    private static string DefaultTitleForPlatform(string platform) => platform switch
    {
        "instagram" => "اینستاگرام دای‌تک",
        "telegram" => "تلگرام دای‌تک",
        "whatsapp" => "واتساپ دای‌تک",
        "twitter" => "توییتر دای‌تک",
        "youtube" => "یوتیوب دای‌تک",
        "linkedin" => "لینکدین دای‌تک",
        "aparat" => "آپارات دای‌تک",
        "facebook" => "فیسبوک دای‌تک",
        "email" => "ایمیل دای‌تک",
        _ => "شبکه اجتماعی دای‌تک"
    };

    private static object MapToDto(SocialLinkConfig item) => new
    {
        id = item.Id,
        platform = item.Platform,
        title = item.Title,
        url = item.Url,
        handle = item.Handle,
        isActive = item.IsActive,
        showInFooter = item.ShowInFooter,
        showInLogin = item.ShowInLogin,
        displayOrder = item.DisplayOrder
    };

    private static Dictionary<string, string> BuildLegacyMap(List<SocialLinkConfig> activeItems)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in activeItems.OrderBy(x => x.DisplayOrder))
        {
            if (!map.ContainsKey(item.Platform))
                map[item.Platform] = item.Url;
        }
        return map;
    }

    public sealed class UpsertSocialLinkRequest
    {
        [JsonProperty("id")]
        public string? Id { get; set; }
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        [JsonProperty("title")]
        public string? Title { get; set; }
        [JsonProperty("url")]
        public string? Url { get; set; }
        [JsonProperty("handle")]
        public string? Handle { get; set; }
        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
        [JsonProperty("showInFooter")]
        public bool? ShowInFooter { get; set; }
        [JsonProperty("showInLogin")]
        public bool? ShowInLogin { get; set; }
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
    }

    public sealed class ReplaceSocialLinksRequest
    {
        [JsonProperty("items")]
        public List<UpsertSocialLinkRequest> Items { get; set; } = new();
    }
}
