namespace Framework.Models;

/// <summary>
/// Alert model
/// </summary>
public partial record ActionAlertModel : BaseSiteGeekEntityModel
{
    /// <summary>
    /// Window ID
    /// </summary>
    public string WindowId { get; set; } = string.Empty;
    /// <summary>
    /// Alert ID
    /// </summary>
    public string AlertId { get; set; } = string.Empty;
    /// <summary>
    /// Alert message
    /// </summary>
    public string AlertMessage { get; set; } = string.Empty;
}