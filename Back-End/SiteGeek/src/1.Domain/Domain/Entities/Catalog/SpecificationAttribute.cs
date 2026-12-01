using Domain.Primitives;

namespace Domain.Entities.Catalog;

/// <summary>
/// Represents a specification attribute
/// </summary>
public partial class SpecificationAttribute : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the specification attribute group identifier
    /// </summary>
    public int? SpecificationAttributeGroupId { get; set; }

    /// <summary>
    /// Gets or sets the value that indicates whetere to allow filtering
    /// </summary>
    public bool AllowFiltering { get; set; }

    /// <summary>
    /// Gets or sets the value that indicates to highlight
    /// </summary>
    public bool Highlight { get; set; }
}