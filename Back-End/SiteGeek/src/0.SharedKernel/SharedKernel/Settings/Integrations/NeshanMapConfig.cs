#nullable enable
using Newtonsoft.Json;
using System.Text.Json;
using STJ = System.Text.Json.Serialization;

namespace SharedKernel.Settings.Integrations;

/// <summary>
/// Central configuration for Neshan Maps Platform (https://platform.neshan.org / https://li.neshan.org/api/).
/// Managed dynamically in Admin Panel (/Admin/NeshanSettings) and stored in Setting under "daitech.neshan.config".
/// Environment variables NESHAN_WEB_KEY and NESHAN_SERVICE_KEY are supported as automatic fallbacks.
/// </summary>
public sealed class NeshanMapConfig
{
    public const string SettingKey = "daitech.neshan.config";
    public const string AddressGeoAttributeKey = "NeshanGeoLocation";
    public const string AddressKeyGroup = "Address";

    [JsonProperty("enabled"), STJ.JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Client-side Neshan Web Map SDK key (web.xxx) for loading official Neshan map tiles.
    /// </summary>
    [JsonProperty("webMapKey"), STJ.JsonPropertyName("webMapKey")]
    public string WebMapKey { get; set; } = string.Empty;

    /// <summary>
    /// Server-side Neshan Web Services API key (service.xxx) for Reverse Geocoding,
    /// Search, Forward Geocoding, and Static Map proxy endpoints. Never exposed to browser clients.
    /// </summary>
    [JsonProperty("serviceApiKey"), STJ.JsonPropertyName("serviceApiKey")]
    public string ServiceApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Neshan map visual theme: dreamy | neshan | standard-day | standard-night | osm-bright | dreamy-gold
    /// </summary>
    [JsonProperty("mapType"), STJ.JsonPropertyName("mapType")]
    public string MapType { get; set; } = "dreamy";

    [JsonProperty("defaultLat"), STJ.JsonPropertyName("defaultLat")]
    public double DefaultLat { get; set; } = 35.7097;

    [JsonProperty("defaultLng"), STJ.JsonPropertyName("defaultLng")]
    public double DefaultLng { get; set; } = 51.4046;

    [JsonProperty("defaultZoom"), STJ.JsonPropertyName("defaultZoom")]
    public int DefaultZoom { get; set; } = 15;

    [JsonProperty("storeLabel"), STJ.JsonPropertyName("storeLabel")]
    public string StoreLabel { get; set; } = "فروشگاه تخصصی دای‌تک";

    [JsonProperty("storeAddress"), STJ.JsonPropertyName("storeAddress")]
    public string StoreAddress { get; set; } =
        "تهران، میدان ولیعصر، بلوار کشاورز، بعد از فلسطین، نبش کبکانیان، پلاک ۳، طبقه ۳، واحد ۱۳";

    [JsonProperty("apiBaseUrl"), STJ.JsonPropertyName("apiBaseUrl")]
    public string ApiBaseUrl { get; set; } = "https://api.neshan.org";

    [JsonProperty("leafletSdkJsUrl"), STJ.JsonPropertyName("leafletSdkJsUrl")]
    public string LeafletSdkJsUrl { get; set; } =
        "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.js";

    [JsonProperty("leafletSdkCssUrl"), STJ.JsonPropertyName("leafletSdkCssUrl")]
    public string LeafletSdkCssUrl { get; set; } =
        "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.css";

    private static readonly HashSet<string> AllowedMapTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "dreamy", "dreamy-gold", "neshan", "standard-day", "standard-night", "osm-bright"
    };

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static NeshanMapConfig CreateDefault() => new();

    public static NeshanMapConfig DeserializeOrDefault(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return CreateDefault();

        try
        {
            var cfg = System.Text.Json.JsonSerializer.Deserialize<NeshanMapConfig>(json, JsonOptions);
            return Sanitize(cfg ?? CreateDefault());
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static NeshanMapConfig Sanitize(NeshanMapConfig? cfg)
    {
        var def = CreateDefault();
        if (cfg == null) return def;

        var mapType = (cfg.MapType ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedMapTypes.Contains(mapType))
            mapType = def.MapType;

        var lat = cfg.DefaultLat is >= -90 and <= 90 && cfg.DefaultLat != 0 ? cfg.DefaultLat : def.DefaultLat;
        var lng = cfg.DefaultLng is >= -180 and <= 180 && cfg.DefaultLng != 0 ? cfg.DefaultLng : def.DefaultLng;
        var zoom = Math.Clamp(cfg.DefaultZoom <= 0 ? def.DefaultZoom : cfg.DefaultZoom, 5, 19);

        var baseUrl = string.IsNullOrWhiteSpace(cfg.ApiBaseUrl) ? def.ApiBaseUrl : cfg.ApiBaseUrl.Trim().TrimEnd('/');
        if (!baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
            !baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            baseUrl = def.ApiBaseUrl;

        return new NeshanMapConfig
        {
            Enabled = cfg.Enabled,
            WebMapKey = (cfg.WebMapKey ?? string.Empty).Trim(),
            ServiceApiKey = (cfg.ServiceApiKey ?? string.Empty).Trim(),
            MapType = mapType,
            DefaultLat = Math.Round(lat, 6),
            DefaultLng = Math.Round(lng, 6),
            DefaultZoom = zoom,
            StoreLabel = string.IsNullOrWhiteSpace(cfg.StoreLabel) ? def.StoreLabel : cfg.StoreLabel.Trim(),
            StoreAddress = string.IsNullOrWhiteSpace(cfg.StoreAddress) ? def.StoreAddress : cfg.StoreAddress.Trim(),
            ApiBaseUrl = baseUrl,
            LeafletSdkJsUrl = string.IsNullOrWhiteSpace(cfg.LeafletSdkJsUrl) ? def.LeafletSdkJsUrl : cfg.LeafletSdkJsUrl.Trim(),
            LeafletSdkCssUrl = string.IsNullOrWhiteSpace(cfg.LeafletSdkCssUrl) ? def.LeafletSdkCssUrl : cfg.LeafletSdkCssUrl.Trim()
        };
    }

    public string ResolveEffectiveWebKey()
    {
        if (!string.IsNullOrWhiteSpace(WebMapKey)) return WebMapKey.Trim();
        return (Environment.GetEnvironmentVariable("NESHAN_WEB_KEY") ?? string.Empty).Trim();
    }

    public string ResolveEffectiveServiceKey()
    {
        if (!string.IsNullOrWhiteSpace(ServiceApiKey)) return ServiceApiKey.Trim();
        return (Environment.GetEnvironmentVariable("NESHAN_SERVICE_KEY") ?? string.Empty).Trim();
    }

    public string Serialize() => System.Text.Json.JsonSerializer.Serialize(Sanitize(this), JsonOptions);
}
