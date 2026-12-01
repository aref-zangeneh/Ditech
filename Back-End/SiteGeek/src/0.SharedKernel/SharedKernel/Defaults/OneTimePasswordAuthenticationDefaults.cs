namespace SharedKernel.Defaults;

/// <summary>
/// Represents one time password authentication constants
/// </summary>
public class OneTimePasswordAuthenticationDefaults
{
    /// <summary>
    /// Gets a name of the view component to display login button
    /// </summary>
    public const string VIEW_COMPONENT_NAME = "OneTimePasswordAuthentication";

    /// <summary>
    /// Gets a system name
    /// </summary>
    public static string SystemName = "Authentication.OneTimePassword";

    /// <summary>
    /// Gets a name of error callback method
    /// </summary>
    public static string ErrorCallback = "ErrorCallback";
}