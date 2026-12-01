
namespace Framework.Models;

/// <summary>
/// Action confirmation model
/// </summary>
public partial class ActionConfirmationModel
{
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
    /// <summary>
    /// Additionl confirm text
    /// </summary>
    public string AdditonalConfirmText { get; set; } = string.Empty;
}