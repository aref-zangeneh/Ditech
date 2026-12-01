using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharedKernel.Configuration;
using SharedKernel.Defaults;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using System.Text;

namespace SharedKernel.Helpers;

/// <summary>
/// Represents the app settings helper
/// </summary>
public partial class AppSettingsHelper
{
    #region Fields

    protected static Dictionary<string, int> _configurationOrder;

    #endregion

    #region Methods
    /// <summary>
    /// Save app settings to the file
    /// </summary>
    /// <param name="appSettings">App settings</param>
    /// <param name="fileProvider">File provider</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public static async Task SaveAppSettingsAsync(AppSettings appSettings, ISiteGeekFileProvider fileProvider = null)
    {
        Singleton<AppSettings>.Instance = appSettings ?? throw new ArgumentNullException(nameof(appSettings));

        fileProvider ??= CommonHelper.DefaultFileProvider;

        //create file if not exists
        var filePath = fileProvider.MapPath(SiteGeekConfigurationDefaults.AppSettingsFilePath);
        fileProvider.CreateFile(filePath);

        //save app settings to the file
        var text = JsonConvert.SerializeObject(appSettings, Formatting.Indented);
        await fileProvider.WriteAllTextAsync(filePath, text, Encoding.UTF8);
    }


    /// <summary>
    /// Create app settings with the passed configurations and save it to the file
    /// </summary>
    /// <param name="configurations">Configurations to save</param>
    /// <param name="fileProvider">File provider</param>
    /// <param name="overwrite">Whether to overwrite appsettings file</param>
    /// <returns>App settings</returns>
    public static AppSettings SaveAppSettings(IList<IConfig> configurations, ISiteGeekFileProvider fileProvider, bool overwrite = true)
    {
        ArgumentNullException.ThrowIfNull(configurations);

        _configurationOrder = configurations.ToDictionary(config => config.Name, config => config.GetOrder());

        //create app settings
        var appSettings = Singleton<AppSettings>.Instance ?? new AppSettings();
        appSettings.Update(configurations);
        Singleton<AppSettings>.Instance = appSettings;

        //create file if not exists
        var filePath = fileProvider.MapPath(SiteGeekConfigurationDefaults.AppSettingsFilePath);
        var fileExists = fileProvider.FileExists(filePath);
        fileProvider.CreateFile(filePath);

        //get raw configuration parameters
        var configuration = JsonConvert.DeserializeObject<AppSettings>(fileProvider.ReadAllText(filePath, Encoding.UTF8))
                                ?.Configuration
                            ?? new();
        foreach (var config in configurations)
        {
            configuration[config.Name] = JToken.FromObject(config);
        }

        //sort configurations for display by order (e.g. data configuration with 0 will be the first)
        appSettings.Configuration = configuration
            .SelectMany(outConfig => _configurationOrder.Where(inConfig => inConfig.Key == outConfig.Key).DefaultIfEmpty(),
                (outConfig, inConfig) => new { OutConfig = outConfig, InConfig = inConfig })
            .OrderBy(config => config.InConfig.Value)
            .Select(config => config.OutConfig)
            .ToDictionary(config => config.Key, config => config.Value);

        //save app settings to the file
        if (!fileExists || overwrite)
        {
            var text = JsonConvert.SerializeObject(appSettings, Formatting.Indented);
            fileProvider.WriteAllText(filePath, text, Encoding.UTF8);
        }

        return appSettings;
    }

    #endregion
}