
namespace Framework.Models;

/// <summary>
/// Represents base SiteGeek entity model
/// </summary>
public partial record BaseSiteGeekEntityModel : BaseSiteGeekModel
{
    /// <summary>
    /// Gets or sets model identifier
    /// </summary>
    public virtual int Id { get; set; }
}
