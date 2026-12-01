using SharedKernel.Configuration;

namespace SharedKernel.Settings.WebApi;

/// <summary>
/// Represents settings of the Web API
/// </summary>
public class WebApiCommonSettings : ISettings
{
    public bool DeveloperMode { get; set; }

    public string SecretKey { get; set; }

    public int TokenLifetimeDays { get; set; }
}
