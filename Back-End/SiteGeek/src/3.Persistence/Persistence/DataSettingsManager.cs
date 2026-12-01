using Newtonsoft.Json;
using Persistence.Configuration;
using SharedKernel.Configuration;
using SharedKernel.Helpers;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using System.Text;

namespace Persistence;

/// <summary>
/// Represents the data settings manager
/// </summary>
public partial class DataSettingsManager
{
    #region Fields

    /// <summary>
    /// Gets a cached value indicating whether the database is installed. We need this value invariable during installation process
    /// </summary>
    protected static bool? _databaseIsInstalled;

    #endregion

    #region Utilities

    /// <summary>
    /// Gets data settings from the old txt file
    /// </summary>
    /// <param name="data">Old txt file data</param>
    /// <returns>Data settings</returns>
    protected static DataSettings LoadDataSettingsFromOldFile(string data)
    {
        var dataSettings = new DataSettings();
        using var reader = new StringReader(data);
        string settingsLine;
        while ((settingsLine = reader.ReadLine()) != null)
        {
            var separatorIndex = settingsLine.IndexOf(':');
            if (separatorIndex == -1)
                continue;

            var key = settingsLine[0..separatorIndex].Trim();
            var value = settingsLine[(separatorIndex + 1)..].Trim();

            switch (key)
            {
                case "DataProvider":
                    dataSettings.DataProvider = Enum.TryParse(value, true, out DataProviderType providerType) ? providerType : DataProviderType.Unknown;
                    continue;
                case "DataConnectionString":
                    dataSettings.ConnectionString = value;
                    continue;
                case "SQLCommandTimeout":
                    //If parsing isn't successful, we set a negative timeout, that means the current provider will usе a default value
                    dataSettings.SQLCommandTimeout = int.TryParse(value, out var timeout) ? timeout : -1;
                    continue;
                case "DatabaseName":
                    dataSettings.DatabaseName = value;
                    continue;
                default:
                    dataSettings.RawDataSettings.Add(key, value);
                    continue;
            }
        }

        return dataSettings;
    }

    /// <summary>
    /// Gets data settings from the old txt file (Settings.txt)
    /// </summary>
    /// <param name="data">Old txt file data</param>
    /// <returns>Data settings</returns>
    protected static DataConfig LoadDataSettingsFromOldTxtFile(string data)
    {
        if (string.IsNullOrEmpty(data))
            return null;

        var dataSettings = new DataConfig();
        using var reader = new StringReader(data);
        string settingsLine;
        while ((settingsLine = reader.ReadLine()) != null)
        {
            var separatorIndex = settingsLine.IndexOf(':');
            if (separatorIndex == -1)
                continue;

            var key = settingsLine[0..separatorIndex].Trim();
            var value = settingsLine[(separatorIndex + 1)..].Trim();

            switch (key)
            {
                case "DataProvider":
                    dataSettings.DataProvider = Enum.TryParse(value, true, out DataProviderType providerType) ? providerType : DataProviderType.Unknown;
                    continue;
                case "DataConnectionString":
                    dataSettings.ConnectionString = value;
                    continue;
                case "SQLCommandTimeout":
                    //If parsing isn't successful, we set a negative timeout, that means the current provider will use a default value
                    dataSettings.SQLCommandTimeout = int.TryParse(value, out var timeout) ? timeout : -1;
                    continue;
                case "DatabaseName":
                    dataSettings.DatabaseName = value;
                    continue;
                default:
                    break;
            }
        }

        return dataSettings;
    }

    /// <summary>
    /// Gets data settings from the old json file (dataSettings.json)
    /// </summary>
    /// <param name="data">Old json file data</param>
    /// <returns>Data settings</returns>
    protected static DataConfig LoadDataSettingsFromOldJsonFile(string data)
    {
        if (string.IsNullOrEmpty(data))
            return null;

        var jsonDataSettings = JsonConvert.DeserializeAnonymousType(data,
            new { DataConnectionString = "", DataProvider = DataProviderType.SqlServer, SQLCommandTimeout = "", DatabaseName = "" });
        var dataSettings = new DataConfig
        {
            ConnectionString = jsonDataSettings.DataConnectionString,
            DataProvider = jsonDataSettings.DataProvider,
            SQLCommandTimeout = int.TryParse(jsonDataSettings.SQLCommandTimeout, out var result) ? result : null,
            DatabaseName = jsonDataSettings.DatabaseName
        };

        return dataSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Load data settings
    /// </summary>
    /// <param name="filePath">File path; pass null to use the default settings file</param>
    /// <param name="reloadSettings">Whether to reload data, if they already loaded</param>
    /// <param name="fileProvider">File provider</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the data settings
    /// </returns>
    public static async Task<DataSettings> LoadSettingsAsync(string filePath = null, bool reloadSettings = false, ISiteGeekFileProvider fileProvider = null)
    {
        if (!reloadSettings && Singleton<DataSettings>.Instance != null)
            return Singleton<DataSettings>.Instance;

        fileProvider ??= CommonHelper.DefaultFileProvider;
        filePath ??= fileProvider.MapPath(SiteGeekDataSettingsDefaults.FilePath);

        //check whether file exists
        if (!fileProvider.FileExists(filePath))
        {
            //if not, try to parse the file that was used in previous SiteGeek versions
            filePath = fileProvider.MapPath(SiteGeekDataSettingsDefaults.ObsoleteFilePath);
            if (!fileProvider.FileExists(filePath))
                return new DataSettings();

            //get data settings from the old txt file
            var dataSettings_old =
                LoadDataSettingsFromOldFile(await fileProvider.ReadAllTextAsync(filePath, Encoding.UTF8));

            //save data settings to the new file
            await SaveSettingsAsync(dataSettings_old, fileProvider);

            //and delete the old one
            fileProvider.DeleteFile(filePath);

            Singleton<DataSettings>.Instance = dataSettings_old;
            return Singleton<DataSettings>.Instance;
        }

        var text = await fileProvider.ReadAllTextAsync(filePath, Encoding.UTF8);
        if (string.IsNullOrEmpty(text))
            return new DataSettings();

        //get data settings from the JSON file
        var dataSettings = JsonConvert.DeserializeObject<DataSettings>(text);

        var dataConnectionString = Environment.GetEnvironmentVariable(SiteGeekDataSettingsDefaults.EnvironmentVariableDataConnectionString);
        var dataProvider = Environment.GetEnvironmentVariable(SiteGeekDataSettingsDefaults.EnvironmentVariableDataProvider);
        var sqlCommandTimeout = Environment.GetEnvironmentVariable(SiteGeekDataSettingsDefaults.EnvironmentVariableSQLCommandTimeout);
        var databaseName = Environment.GetEnvironmentVariable(SiteGeekDataSettingsDefaults.EnvironmentVariableSQLCommandTimeout);

        if (!string.IsNullOrEmpty(dataConnectionString))
            dataSettings.ConnectionString = dataConnectionString;

        if (!string.IsNullOrEmpty(dataConnectionString))
            dataSettings.ConnectionString = dataConnectionString;

        if (!string.IsNullOrEmpty(dataProvider))
            dataSettings.DataProvider = JsonConvert.DeserializeObject<DataProviderType>(dataProvider);

        if (!string.IsNullOrEmpty(sqlCommandTimeout) && int.TryParse(sqlCommandTimeout, out var sqlTimeOut))
            dataSettings.SQLCommandTimeout = sqlTimeOut;

        Singleton<DataSettings>.Instance = dataSettings;

        return Singleton<DataSettings>.Instance;
    }

    /// <summary>
    /// Load data settings
    /// </summary>
    /// <param name="fileProvider">File provider</param>
    /// <param name="reload">Force loading settings from disk</param>
    /// <returns>Data settings</returns>
    public static DataConfig LoadSettings(ISiteGeekFileProvider fileProvider = null, bool reload = false)
    {
        if (!reload && Singleton<DataConfig>.Instance is not null)
            return Singleton<DataConfig>.Instance;

        //backward compatibility
        fileProvider ??= CommonHelper.DefaultFileProvider;
        var filePath_json = fileProvider.MapPath(SiteGeekDataSettingsDefaults.FilePath);
        var filePath_txt = fileProvider.MapPath(SiteGeekDataSettingsDefaults.ObsoleteFilePath);
        if (fileProvider.FileExists(filePath_json) || fileProvider.FileExists(filePath_txt))
        {
            var dataSettings = fileProvider.FileExists(filePath_json)
                ? LoadDataSettingsFromOldJsonFile(fileProvider.ReadAllText(filePath_json, Encoding.UTF8))
                : LoadDataSettingsFromOldTxtFile(fileProvider.ReadAllText(filePath_txt, Encoding.UTF8))
                  ?? new DataConfig();

            fileProvider.DeleteFile(filePath_json);
            fileProvider.DeleteFile(filePath_txt);

            AppSettingsHelper.SaveAppSettings(new List<IConfig> { dataSettings }, fileProvider);
            Singleton<DataConfig>.Instance = dataSettings;
        }
        else
        {
            Singleton<DataConfig>.Instance = Singleton<AppSettings>.Instance.Get<DataConfig>();
        }

        return Singleton<DataConfig>.Instance;
    }

    /// <summary>
    /// Save data settings to the file
    /// </summary>
    /// <param name="settings">Data settings</param>
    /// <param name="fileProvider">File provider</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public static async Task SaveSettingsAsync(DataSettings settings, ISiteGeekFileProvider fileProvider = null)
    {
        Singleton<DataSettings>.Instance = settings ?? throw new ArgumentNullException(nameof(settings));

        fileProvider ??= CommonHelper.DefaultFileProvider;
        var filePath = fileProvider.MapPath(SiteGeekDataSettingsDefaults.FilePath);

        //create file if not exists
        fileProvider.CreateFile(filePath);

        //save data settings to the file
        var text = JsonConvert.SerializeObject(Singleton<DataSettings>.Instance, Formatting.Indented);
        await fileProvider.WriteAllTextAsync(filePath, text, Encoding.UTF8);
    }

    /// <summary>
    /// Save data settings
    /// </summary>
    /// <param name="dataSettings">Data settings</param>
    /// <param name="fileProvider">File provider</param>
    public static void SaveSettings(DataConfig dataSettings, ISiteGeekFileProvider fileProvider)
    {
        AppSettingsHelper.SaveAppSettings(new List<IConfig> { dataSettings }, fileProvider);
        LoadSettings(fileProvider, reload: true);
    }

    /// <summary>
    /// Gets a value indicating whether database is already installed
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public static async Task<bool> IsDatabaseInstalledAsync()
    {
        _databaseIsInstalled ??= !string.IsNullOrEmpty((await LoadSettingsAsync(reloadSettings: true))?.ConnectionString);

        return _databaseIsInstalled.Value;
    }

    /// <summary>
    /// Gets a value indicating whether database is already installed
    /// </summary>
    public static bool IsDatabaseInstalled()
    {
        _databaseIsInstalled ??= !string.IsNullOrEmpty(LoadSettings()?.ConnectionString);

        return _databaseIsInstalled.Value;
    }

    /// <summary>
    /// Gets the command execution timeout.
    /// </summary>
    /// <value>
    /// Number of seconds. Negative timeout value means that a default timeout will be used. 0 timeout value corresponds to infinite timeout.
    /// </value>
    public static int GetSqlCommandTimeout()
    {
        return LoadSettings()?.SQLCommandTimeout ?? -1;
    }

    /// <summary>
    /// Gets a value that indicates whether to add NoLock hint to SELECT statements (applies only to SQL Server, otherwise returns false)
    /// </summary>
    public static bool UseNoLock()
    {
        var settings = LoadSettings();

        if (settings is null)
            return false;

        return settings.DataProvider == DataProviderType.SqlServer && settings.WithNoLock;
    }

    #endregion
}