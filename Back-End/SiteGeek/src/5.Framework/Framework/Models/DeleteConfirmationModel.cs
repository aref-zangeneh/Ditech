
namespace Framework.Models;

/// <summary>
/// Delete confirmation model
/// </summary>
public partial record DeleteConfirmationModel : BaseSiteGeekModel
{
    /// <summary>
    /// Identifier
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Controller name
    /// </summary>
    public string ControllerName { get; set; } = string.Empty;

    /// <summary>
    /// Action name
    /// </summary>
    public string ActionName { get; set; } = string.Empty;

    /// <summary>
    /// Window ID
    /// </summary>
    public string WindowId { get; set; } = string.Empty;
}