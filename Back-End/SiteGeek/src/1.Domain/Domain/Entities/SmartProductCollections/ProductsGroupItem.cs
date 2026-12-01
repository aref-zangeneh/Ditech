using Domain.Entities.SmartProductCollections.Enums;
using Domain.Primitives;

namespace Domain.Entities.SmartProductCollections;

/// <summary>
/// Represents an individual item within a smart product group,
/// defining how products are sourced, sorted, and displayed
/// </summary>
public class ProductsGroupItem : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets a value indicating whether the item is active and should be rendered
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the title of the group item for display purposes
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source type used to fetch products (e.g., category, manufacturer)
    /// </summary>
    public ProductsSourceType SourceType { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the entity (e.g., category ID, manufacturer ID) used by the source type
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the sorting method applied to the fetched products
    /// </summary>
    public ProductsSortMethod SortMethod { get; set; }

    /// <summary>
    /// Gets or sets the order in which this group item should be displayed relative to others
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent product group this item belongs to
    /// </summary>
    public int GroupId { get; set; }
}