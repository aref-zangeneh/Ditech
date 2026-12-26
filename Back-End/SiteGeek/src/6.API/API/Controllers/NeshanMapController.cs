#nullable enable
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using API.Security;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SharedKernel.Settings.Integrations;

namespace API.Controllers;

/// <summary>
/// Permanent, reusable Neshan Maps Platform integration controller.
/// Exposes:
/// - Public safe config (/api/maps/neshan/config — never exposes ServiceApiKey)
/// - Server-side proxied Neshan APIs:
///     * Reverse Geocoding (/api/maps/neshan/reverse -> v5/reverse)
///     * Place Search      (/api/maps/neshan/search  -> v1/search)
///     * Forward Geocoding (/api/maps/neshan/geocode -> v4/geocoding)
///     * Static Map Image  (/api/maps/neshan/static  -> v4/static)
/// - Admin JWT configuration endpoints (/api/admin/neshan-config)
/// </summary>
[ApiController]
[EnableRateLimiting("neshan-proxy")]
public class NeshanMapController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private HttpClient CreateNeshanClient() => _httpClientFactory.CreateClient("NeshanMap");

    // Built-in Iranian city & Tehran landmark directory for graceful offline/no-key fallback
    private static readonly List<(string Title, string Province, string City, string Region, double Lat, double Lng)> IranFallbackPlaces = new()
    {
        ("میدان ولیعصر", "تهران", "تهران", "تهران، منطقه ۶", 35.7117, 51.4070),
        ("بلوار کشاورز", "تهران", "تهران", "تهران، منطقه ۶", 35.7097, 51.4046),
        ("میدان ونک", "تهران", "تهران", "تهران، منطقه ۳", 35.7575, 51.4100),
        ("میدان آزادی", "تهران", "تهران", "تهران، منطقه ۹", 35.6997, 51.3381),
        ("سعادت‌آباد", "تهران", "تهران", "تهران، منطقه ۲", 35.7834, 51.3765),
        ("تجریش", "تهران", "تهران", "تهران، منطقه ۱", 35.8044, 51.4282),
        ("میرداماد", "تهران", "تهران", "تهران، منطقه ۳", 35.7592, 51.4342),
        ("پاسداران", "تهران", "تهران", "تهران، منطقه ۴", 35.7747, 51.4648),
        ("تهرانپارس", "تهران", "تهران", "تهران، منطقه ۴", 35.7366, 51.5318),
        ("پونک", "تهران", "تهران", "تهران، منطقه ۵", 35.7623, 51.3347),
        ("جردن (نلسون ماندلا)", "تهران", "تهران", "تهران، منطقه ۳", 35.7712, 51.4184),
        ("انقلاب", "تهران", "تهران", "تهران، منطقه ۶", 35.7009, 51.3912),
        ("اصفهان — میدان نقش جهان", "اصفهان", "اصفهان", "اصفهان", 32.6572, 51.6776),
        ("مشهد — بلوار وکیل‌آباد", "خراسان رضوی", "مشهد", "مشهد", 36.3220, 59.5142),
        ("شیراز — بلوار زند", "فارس", "شیراز", "شیراز", 29.6199, 52.5388),
        ("تبریز — ولیعصر", "آذربایجان شرقی", "تبریز", "تبریز", 38.0672, 46.3647),
        ("میدان امام میانه", "آذربایجان شرقی", "میانه", "آذربایجان شرقی، میانه", 37.4210, 47.7150),
        ("خیابان داشاقیان میانه", "آذربایجان شرقی", "میانه", "آذربایجان شرقی، میانه", 37.4224, 47.7172),
        ("میانه — خیابان امام خمینی", "آذربایجان شرقی", "میانه", "آذربایجان شرقی، میانه", 37.4196, 47.7138),
        ("مراغه — میدان مصلی", "آذربایجان شرقی", "مراغه", "آذربایجان شرقی، مراغه", 37.3919, 46.2391),
        ("مرند — میدان امام", "آذربایجان شرقی", "مرند", "آذربایجان شرقی، مرند", 38.4329, 45.7749),
        ("کرج — گوهردشت", "البرز", "کرج", "کرج", 35.8477, 50.9756),
        ("رشت — گلسار", "گیلان", "رشت", "رشت", 37.2950, 49.5892),
        ("اهواز — کیانپارس", "خوزستان", "اهواز", "اهواز", 31.3422, 48.6844),
        ("قم — بلوار امین", "قم", "قم", "قم", 34.6189, 50.8669),
        ("یزد — بلوار صفاییه", "یزد", "یزد", "یزد", 31.8364, 54.3827),
        ("کرمان — بلوار جمهوری", "کرمان", "کرمان", "کرمان", 30.2839, 57.0834),
        ("ارومیه — خیابان امام", "آذربایجان غربی", "ارومیه", "ارومیه", 37.5527, 45.0761),
        ("ساری — خیابان قارن", "مازندران", "ساری", "ساری", 36.5633, 53.0601),
        ("همدان — میدان آرامگاه بوعلی", "همدان", "همدان", "همدان", 34.7982, 48.5146),
        ("کرمانشاه — نوبهار", "کرمانشاه", "کرمانشاه", "کرمانشاه", 34.3422, 47.0869),
        ("بندرعباس — گلشهر", "هرمزگان", "بندرعباس", "بندرعباس", 27.1963, 56.3183),
        ("قزوین — خیابان خیام", "قزوین", "قزوین", "قزوین", 36.2797, 50.0049),
        ("زنجان — سبزه میدان", "زنجان", "زنجان", "زنجان", 36.6684, 48.4847),
        ("اردبیل — میدان شریعتی", "اردبیل", "اردبیل", "اردبیل", 38.2498, 48.2933),
        ("اراک — خیابان ملک", "مرکزی", "اراک", "اراک", 34.0954, 49.7013),
        ("سنندج — میدان آزادی", "کردستان", "سنندج", "سنندج", 35.3144, 46.9923),
        ("گرگان — ناهارخوران", "گلستان", "گرگان", "گرگان", 36.8456, 54.4393),
        ("بوشهر — خیابان لیان", "بوشهر", "بوشهر", "بوشهر", 28.9684, 50.8385),
        ("خرم‌آباد — خیابان مطهری", "لرستان", "خرم‌آباد", "خرم‌آباد", 33.4878, 48.3558),
        ("زاهدان — خیابان دانشگاه", "سیستان و بلوچستان", "زاهدان", "زاهدان", 29.4963, 60.8629),
        ("سمنان — میدان سعدی", "سمنان", "سمنان", "سمنان", 35.5769, 53.3953),
        ("بیرجند — خیابان معلم", "خراسان جنوبی", "بیرجند", "بیرجند", 32.8663, 59.2211),
        ("بجنورد — میدان شهید", "خراسان شمالی", "بجنورد", "بجنورد", 37.4747, 57.3290),
        ("شهرکرد — بلوار کاشانی", "چهارمحال و بختیاری", "شهرکرد", "شهرکرد", 32.3256, 50.8644),
        ("یاسوج — بلوار مطهری", "کهگیلویه و بویراحمد", "یاسوج", "یاسوج", 30.6684, 51.5880),
        ("ایلام — میدان ۲۲ بهمن", "ایلام", "ایلام", "ایلام", 33.6374, 46.4227),
    };

    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IConfiguration _configuration;

    public NeshanMapController(
        IRepository<Setting> settingRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory)
    {
        _settingRepository = settingRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _httpClientFactory = httpClientFactory;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _configuration = configuration;
    }

    private async Task<NeshanMapConfig> LoadConfigAsync()
    {
        var existing = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == NeshanMapConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();

        return NeshanMapConfig.DeserializeOrDefault(existing?.Value);
    }

    private async Task SaveConfigAsync(NeshanMapConfig cfg)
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

    /// <summary>
    /// Safe public Neshan configuration for client map components.
    /// Never exposes ServiceApiKey.
    /// </summary>
    [HttpGet("/api/maps/neshan/config")]
    public async Task<IActionResult> GetPublicConfig()
    {
        var cfg = await LoadConfigAsync();
        var webKey = cfg.ResolveEffectiveWebKey();
        var serviceKey = cfg.ResolveEffectiveServiceKey();

        return Ok(new
        {
            enabled = cfg.Enabled,
            provider = "neshan",
            hasWebKey = !string.IsNullOrWhiteSpace(webKey),
            hasServiceKey = !string.IsNullOrWhiteSpace(serviceKey),
            webKey,
            mapType = cfg.MapType,
            defaultCenter = new { lat = cfg.DefaultLat, lng = cfg.DefaultLng },
            defaultZoom = cfg.DefaultZoom,
            storeLocation = new
            {
                lat = cfg.DefaultLat,
                lng = cfg.DefaultLng,
                label = cfg.StoreLabel,
                address = cfg.StoreAddress
            },
            sdk = new
            {
                jsUrl = cfg.LeafletSdkJsUrl,
                cssUrl = cfg.LeafletSdkCssUrl
            }
        });
    }

    /// <summary>
    /// Proxies Neshan Reverse Geocoding API (https://api.neshan.org/v5/reverse).
    /// Converts (lat, lng) into normalized Iranian province, city, neighbourhood, and formatted address.
    /// </summary>
    [HttpGet("/api/maps/neshan/reverse")]
    public async Task<IActionResult> ReverseGeocode([FromQuery] double lat, [FromQuery] double lng)
    {
        if (lat is < -90 or > 90 || lng is < -180 or > 180 || (lat == 0 && lng == 0))
            return BadRequest(new { message = "مختصات جغرافیایی نامعتبر است." });

        var cfg = await LoadConfigAsync();
        var serviceKey = cfg.ResolveEffectiveServiceKey();

        if (cfg.Enabled && !string.IsNullOrWhiteSpace(serviceKey))
        {
            try
            {
                var latStr = lat.ToString("0.######", CultureInfo.InvariantCulture);
                var lngStr = lng.ToString("0.######", CultureInfo.InvariantCulture);
                var url = $"{cfg.ApiBaseUrl}/v5/reverse?lat={latStr}&lng={lngStr}";

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Add("Api-Key", serviceKey);
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                using var resp = await CreateNeshanClient().SendAsync(req);
                if (resp.IsSuccessStatusCode)
                {
                    var raw = await resp.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(raw);
                    var root = doc.RootElement;

                    var formatted = GetStr(root, "formatted_address");
                    var rawState = GetStr(root, "state");
                    var rawCity = GetStr(root, "city");
                    var county = GetStr(root, "county");
                    var neighbourhood = GetStr(root, "neighbourhood");
                    var routeName = GetStr(root, "route_name");
                    var place = GetStr(root, "place");
                    var zone = GetStr(root, "municipality_zone");
                    var inTraffic = GetBool(root, "in_traffic_zone");
                    var inOddEven = GetBool(root, "in_odd_even_zone");

                    var province = NormalizeProvince(rawState);
                    var city = NormalizeCity(!string.IsNullOrWhiteSpace(rawCity) ? rawCity : county);

                    return Ok(new
                    {
                        provider = "neshan",
                        configured = true,
                        lat,
                        lng,
                        formattedAddress = formatted,
                        province,
                        city,
                        neighbourhood,
                        routeName,
                        place,
                        municipalityZone = zone,
                        inTrafficZone = inTraffic,
                        inOddEvenZone = inOddEven
                    });
                }
            }
            catch
            {
                // Fall through cleanly to local Iranian nearest-place estimator
            }
        }

        // Graceful fallback when ServiceApiKey is not yet configured or offline
        var nearest = IranFallbackPlaces
            .OrderBy(p => DistanceSq(lat, lng, p.Lat, p.Lng))
            .First();

        var fallbackFormatted = $"{nearest.Province}، {nearest.City}، محدوده {nearest.Title}";
        return Ok(new
        {
            provider = "fallback",
            configured = !string.IsNullOrWhiteSpace(serviceKey),
            lat,
            lng,
            formattedAddress = fallbackFormatted,
            province = nearest.Province,
            city = nearest.City,
            neighbourhood = nearest.Title,
            routeName = nearest.Title,
            place = string.Empty,
            municipalityZone = string.Empty,
            inTrafficZone = false,
            inOddEvenZone = false
        });
    }

    /// <summary>
    /// Proxies Neshan Search API (https://api.neshan.org/v1/search).
    /// Searches Iranian streets, neighborhoods, cities, and POIs near (lat, lng).
    /// </summary>
    [HttpGet("/api/maps/neshan/search")]
    public async Task<IActionResult> SearchPlaces(
        [FromQuery] string? term,
        [FromQuery] double? lat = null,
        [FromQuery] double? lng = null)
    {
        var query = (term ?? string.Empty).Trim();
        if (query.Length < 2)
            return Ok(new { provider = "neshan", configured = true, count = 0, items = Array.Empty<object>() });

        var cfg = await LoadConfigAsync();
        var centerLat = lat ?? cfg.DefaultLat;
        var centerLng = lng ?? cfg.DefaultLng;
        var serviceKey = cfg.ResolveEffectiveServiceKey();

        if (cfg.Enabled && !string.IsNullOrWhiteSpace(serviceKey))
        {
            try
            {
                var latStr = centerLat.ToString("0.######", CultureInfo.InvariantCulture);
                var lngStr = centerLng.ToString("0.######", CultureInfo.InvariantCulture);
                var url = $"{cfg.ApiBaseUrl}/v1/search?term={Uri.EscapeDataString(query)}&lat={latStr}&lng={lngStr}";

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Add("Api-Key", serviceKey);
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                using var resp = await CreateNeshanClient().SendAsync(req);
                if (resp.IsSuccessStatusCode)
                {
                    var raw = await resp.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(raw);
                    var root = doc.RootElement;
                    var list = new List<object>();

                    if (root.TryGetProperty("items", out var itemsEl) && itemsEl.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in itemsEl.EnumerateArray().Take(10))
                        {
                            double itemLat = centerLat;
                            double itemLng = centerLng;
                            if (item.TryGetProperty("location", out var locEl) && locEl.ValueKind == JsonValueKind.Object)
                            {
                                if (locEl.TryGetProperty("y", out var yEl) && yEl.TryGetDouble(out var yVal)) itemLat = yVal;
                                if (locEl.TryGetProperty("x", out var xEl) && xEl.TryGetDouble(out var xVal)) itemLng = xVal;
                            }

                            list.Add(new
                            {
                                title = GetStr(item, "title"),
                                address = GetStr(item, "address"),
                                neighbourhood = GetStr(item, "neighbourhood"),
                                region = GetStr(item, "region"),
                                type = GetStr(item, "type"),
                                category = GetStr(item, "category"),
                                location = new { lat = itemLat, lng = itemLng }
                            });
                        }
                    }

                    return Ok(new
                    {
                        provider = "neshan",
                        configured = true,
                        count = list.Count,
                        items = list
                    });
                }
            }
            catch
            {
                // Fall through to local fallback directory
            }
        }

        // Graceful fallback search over major Iranian cities & Tehran areas
        var normQ = NormalizeSearchText(query);
        var matched = IranFallbackPlaces
            .Where(p =>
                NormalizeSearchText(p.Title).Contains(normQ, StringComparison.OrdinalIgnoreCase) ||
                NormalizeSearchText(p.City).Contains(normQ, StringComparison.OrdinalIgnoreCase) ||
                NormalizeSearchText(p.Province).Contains(normQ, StringComparison.OrdinalIgnoreCase) ||
                NormalizeSearchText(p.Region).Contains(normQ, StringComparison.OrdinalIgnoreCase))
            .Take(8)
            .Select(p => (object)new
            {
                title = p.Title,
                address = $"{p.Province}، {p.City}، {p.Title}",
                neighbourhood = p.Title,
                region = p.Region,
                type = "place",
                category = "place",
                location = new { lat = p.Lat, lng = p.Lng }
            })
            .ToList();

        return Ok(new
        {
            provider = "fallback",
            configured = !string.IsNullOrWhiteSpace(serviceKey),
            count = matched.Count,
            items = matched
        });
    }

    /// <summary>
    /// Proxies Neshan Geocoding API (https://api.neshan.org/v4/geocoding).
    /// Converts a Persian text address into coordinates.
    /// </summary>
    [HttpGet("/api/maps/neshan/geocode")]
    public async Task<IActionResult> GeocodeAddress([FromQuery] string? address)
    {
        var query = (address ?? string.Empty).Trim();
        if (query.Length < 2)
            return BadRequest(new { message = "نشانی برای جست‌وجو وارد نشده است." });

        var cfg = await LoadConfigAsync();
        var serviceKey = cfg.ResolveEffectiveServiceKey();

        if (cfg.Enabled && !string.IsNullOrWhiteSpace(serviceKey))
        {
            try
            {
                var url = $"{cfg.ApiBaseUrl}/v4/geocoding?address={Uri.EscapeDataString(query)}";
                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Add("Api-Key", serviceKey);
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                using var resp = await CreateNeshanClient().SendAsync(req);
                if (resp.IsSuccessStatusCode)
                {
                    var raw = await resp.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(raw);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("location", out var loc) && loc.ValueKind == JsonValueKind.Object)
                    {
                        var latVal = loc.TryGetProperty("y", out var yEl) && yEl.TryGetDouble(out var y) ? y : cfg.DefaultLat;
                        var lngVal = loc.TryGetProperty("x", out var xEl) && xEl.TryGetDouble(out var x) ? x : cfg.DefaultLng;
                        return Ok(new
                        {
                            provider = "neshan",
                            configured = true,
                            address = query,
                            location = new { lat = latVal, lng = lngVal }
                        });
                    }
                }
            }
            catch
            {
                // Fall through cleanly
            }
        }

        var normQ = NormalizeSearchText(query);
        var match = IranFallbackPlaces.FirstOrDefault(p =>
            normQ.Contains(NormalizeSearchText(p.City), StringComparison.OrdinalIgnoreCase) ||
            normQ.Contains(NormalizeSearchText(p.Title), StringComparison.OrdinalIgnoreCase) ||
            normQ.Contains(NormalizeSearchText(p.Province), StringComparison.OrdinalIgnoreCase));

        var resolvedLat = match.Lat != 0 ? match.Lat : cfg.DefaultLat;
        var resolvedLng = match.Lng != 0 ? match.Lng : cfg.DefaultLng;

        return Ok(new
        {
            provider = "fallback",
            configured = !string.IsNullOrWhiteSpace(serviceKey),
            address = query,
            location = new { lat = resolvedLat, lng = resolvedLng }
        });
    }

    /// <summary>
    /// Proxies Neshan Static Map API (https://api.neshan.org/v4/static) server-side
    /// so ServiceApiKey is never exposed in image URLs.
    /// </summary>
    [HttpGet("/api/maps/neshan/static")]
    public async Task<IActionResult> GetStaticMapImage(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] int zoom = 15,
        [FromQuery] int width = 420,
        [FromQuery] int height = 300,
        [FromQuery] string? type = null)
    {
        if (lat is < -90 or > 90 || lng is < -180 or > 180)
            return BadRequest(new { message = "مختصات نامعتبر است." });

        var cfg = await LoadConfigAsync();
        var serviceKey = cfg.ResolveEffectiveServiceKey();
        if (!cfg.Enabled || string.IsNullOrWhiteSpace(serviceKey))
            return NotFound(new { message = "کلید سرویس نقشه نشان تنظیم نشده است." });

        zoom = Math.Clamp(zoom, 5, 19);
        width = Math.Clamp(width, 200, 1200);
        height = Math.Clamp(height, 150, 1000);
        var mapStyle = string.IsNullOrWhiteSpace(type) ? cfg.MapType : type.Trim();
        var center = $"{lat.ToString("0.######", CultureInfo.InvariantCulture)},{lng.ToString("0.######", CultureInfo.InvariantCulture)}";

        var url = $"{cfg.ApiBaseUrl}/v4/static?key={Uri.EscapeDataString(serviceKey)}&type={Uri.EscapeDataString(mapStyle)}&zoom={zoom}&center={Uri.EscapeDataString(center)}&width={width}&height={height}&marker=red";

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("Api-Key", serviceKey);
            using var resp = await CreateNeshanClient().SendAsync(req);
            if (!resp.IsSuccessStatusCode)
                return StatusCode((int)resp.StatusCode, new { message = "دریافت تصویر نقشه نشان ناموفق بود." });

            var bytes = await resp.Content.ReadAsByteArrayAsync();
            var contentType = resp.Content.Headers.ContentType?.MediaType ?? "image/png";
            Response.Headers.CacheControl = "public, max-age=3600";
            return File(bytes, contentType);
        }
        catch
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = "ارتباط با سرویس نقشه استاتیک نشان برقرار نشد." });
        }
    }

    [HttpGet("/api/admin/neshan-config")]
    public async Task<IActionResult> GetAdminConfig()
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        var cfg = await LoadConfigAsync();
        return Ok(new
        {
            neshan = cfg,
            hasEnvWebKey = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("NESHAN_WEB_KEY")),
            hasEnvServiceKey = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("NESHAN_SERVICE_KEY"))
        });
    }

    [HttpPut("/api/admin/neshan-config")]
    public async Task<IActionResult> UpdateAdminConfig([FromBody] NeshanMapConfig? request)
    {
        var (ok, err) = await EnsureAdminAsync();
        if (!ok) return err!;

        if (request == null)
            return BadRequest(new { message = "اطلاعات تنظیمات نقشه نشان ارسال نشده است." });

        var sanitized = NeshanMapConfig.Sanitize(request);
        await SaveConfigAsync(sanitized);
        return Ok(new { neshan = sanitized });
    }

    private static string GetStr(JsonElement el, string prop)
    {
        if (el.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String)
            return v.GetString()?.Trim() ?? string.Empty;
        return string.Empty;
    }

    private static bool GetBool(JsonElement el, string prop)
    {
        if (el.TryGetProperty(prop, out var v) && (v.ValueKind == JsonValueKind.True || v.ValueKind == JsonValueKind.False))
            return v.GetBoolean();
        return false;
    }

    private static string NormalizeProvince(string raw)
    {
        var s = (raw ?? string.Empty).Trim();
        if (s.StartsWith("استان ", StringComparison.Ordinal))
            s = s[6..].Trim();
        return s.Replace("ي", "ی").Replace("ك", "ک");
    }

    private static string NormalizeCity(string raw)
    {
        var s = (raw ?? string.Empty).Trim();
        if (s.StartsWith("شهرستان ", StringComparison.Ordinal))
            s = s[8..].Trim();
        else if (s.StartsWith("شهر ", StringComparison.Ordinal))
            s = s[4..].Trim();
        return s.Replace("ي", "ی").Replace("ك", "ک");
    }

    private static string NormalizeSearchText(string raw) =>
        (raw ?? string.Empty).Trim().Replace("ي", "ی").Replace("ك", "ک").Replace("‌", " ");

    private static double DistanceSq(double lat1, double lng1, double lat2, double lng2)
    {
        var dLat = lat1 - lat2;
        var dLng = lng1 - lng2;
        return dLat * dLat + dLng * dLng;
    }
}
