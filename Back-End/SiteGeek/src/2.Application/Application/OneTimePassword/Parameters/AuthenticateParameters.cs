namespace Application.OneTimePassword.Parameters;

/// <summary>
/// External authentication parameters
/// </summary>
[Serializable]
public partial class AuthenticateParameters
{
    /// <summary>
    /// Gets or sets the system name of external authentication method
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets user external identifier 
    /// </summary>
    public string Code { get; set; } = string.Empty;
}