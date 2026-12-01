using Domain.Primitives;

namespace Domain.Entities.Directory;

/// <summary>
/// Represents a stateProvince
/// </summary>
public partial class Zone : BaseEntity, ILocalizedEntity, ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the zone name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// City id from city data
    /// </summary>
    public int CityId { get; set; }

    /// <summary>
    /// Deleted
    /// </summary>
    public bool Deleted { get; set; }
}