using SharedKernel.Configuration;

namespace SharedKernel.Settings;

/// <summary>
/// Store information settings
/// </summary>
public class StoreInformationSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether store is closed
    /// </summary>
    public bool StoreClosed { get; set; }

    /// <summary>
    /// Gets or sets a picture identifier of the logo. If 0, then the default one will be used
    /// </summary>
    public int LogoPictureId { get; set; }

    /// <summary>
    /// Gets or sets a default store theme
    /// </summary>
    public string DefaultStoreTheme { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether customers are allowed to select a theme
    /// </summary>
    public bool AllowCustomerToSelectTheme { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether we should display warnings about the new EU cookie law
    /// </summary>
    public bool DisplayEuCookieLawWarning { get; set; }

    /// <summary>
    /// Gets or sets a value of Facebook page URL of the site
    /// </summary>
    public string FacebookLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of Twitter page URL of the site
    /// </summary>
    public string TwitterLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of YouTube channel URL of the site
    /// </summary>
    public string YoutubeLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether "powered by siteGeek" text should be displayed.
    /// </summary>
    public bool HidePoweredBySiteGeek { get; set; }

    /// <summary>
    /// Gets or sets a value of Instagram account URL of the site
    /// </summary>
    public string InstagramLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of Telegram channel/account URL of the site
    /// </summary>
    public string TelegramLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of WhatsApp support URL of the site
    /// </summary>
    public string WhatsAppLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of LinkedIn page URL of the site
    /// </summary>
    public string LinkedInLink { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value of Aparat channel URL of the site
    /// </summary>
    public string AparatLink { get; set; } = string.Empty;

}