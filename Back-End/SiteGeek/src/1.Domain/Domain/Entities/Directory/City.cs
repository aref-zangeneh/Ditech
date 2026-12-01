using Domain.Primitives;

namespace Domain.Entities.Directory;

public class City : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the stateProvince identifier
    /// </summary>
    public int StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the abbreviation
    /// </summary>
    public string Abbreviation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the entity is published
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}