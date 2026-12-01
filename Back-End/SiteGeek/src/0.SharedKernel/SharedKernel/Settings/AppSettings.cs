using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharedKernel.Configuration;
using SharedKernel.Exceptions;

namespace SharedKernel.Settings;

public partial class AppSettings
{
    #region Fields
    /// <summary>
    /// Gets or sets cache configuration parameters
    /// </summary>
    public CacheConfig CacheConfig { get; set; } = new CacheConfig();

    protected readonly Dictionary<Type, IConfig> _configurations;

    #endregion

    #region Ctor

    public AppSettings(IList<IConfig> configurations = null)
    {
        _configurations = configurations
                              ?.OrderBy(config => config.GetOrder())
                              ?.ToDictionary(config => config.GetType(), config => config)
                          ?? new Dictionary<Type, IConfig>();
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get configuration parameters by type
    /// </summary>
    /// <typeparam name="TConfig">Configuration type</typeparam>
    /// <returns>Configuration parameters</returns>
    public TConfig Get<TConfig>() where TConfig : class, IConfig
    {
        if (_configurations[typeof(TConfig)] is not TConfig config)
            throw new SiteGeekException($"No configuration with type '{typeof(TConfig)}' found");

        return config;
    }

    /// <summary>
    /// Update app settings
    /// </summary>
    /// <param name="configurations">Configurations to update</param>
    public void Update(IList<IConfig> configurations)
    {
        foreach (var config in configurations)
        {
            _configurations[config.GetType()] = config;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets distributed cache configuration parameters
    /// </summary>
    public DistributedCacheConfig DistributedCacheConfig { get; set; } = new DistributedCacheConfig();
    /// <summary>
    /// Gets or sets raw configuration parameters
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JToken> Configuration { get; set; }

    /// <summary>
    /// Gets or sets common configuration parameters
    /// </summary>
    public CommonConfig CommonConfig { get; set; } = new CommonConfig();

    #endregion
}