namespace SharedKernel.Defaults
{
    /// <summary>
    /// Represents Google Authenticator constants
    /// </summary>
    public class GoogleAuthenticatorDefaults
    {
        public const string VIEW_COMPONENT_NAME = "GoogleAuthenticator.Auth";
        public const string VERIFICATION_VIEW_COMPONENT_NAME = "GoogleAuthenticator.Verify";
        public static string SystemName = "MultiFactorAuth.GoogleAuthenticator";
        public static string ConfigurationRouteName => "Plugin.MultiFactorAuth.GoogleAuthenticator.Configure";
        public static int DefaultQRPixelsPerModule => 3;
        public static string PrefixCacheKey => "SiteGeek.Plugin.MultiFactorAuth.GoogleAuthenticator";
        public static string HideSearchBlockAttribute = "GoogleAuthenticator.HideSearchBlock";
        // Add the missing ConfigurationCacheKey property
        public static string ConfigurationCacheKey => "SiteGeek.PluginMultiFactorAuth.GoogleAuthenticator.Configuration-{0}";
    }
}