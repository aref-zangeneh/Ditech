using Domain.Primitives;

namespace Domain.Entities.Guaranties;

/// <summary>
/// Represents a guaranty
/// </summary>
public class Guaranty : BaseEntity
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the logo identifier
    /// </summary>
    public int? LogoId { get; set; }

    /// <summary>
    /// Gets or sets the parent guaranty identifier
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// Gets or sets the value that indicates whether the record is deleted
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}