using Domain.Primitives;

namespace Domain.Entities.Directory;

/// <summary>
/// Represents a stateProvince
/// </summary>
public partial class StateProvince : BaseEntity, ILocalizedEntity, IStoreMappingSupported
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether billing is allowed to this stateProvince
    /// </summary>
    public bool AllowsBilling { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether shipping is allowed to this stateProvince
    /// </summary>
    public bool AllowsShipping { get; set; }

    /// <summary>
    /// Gets or sets the two letters ISO code
    /// </summary>
    public string TwoLetterIsoCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the three letters ISO code
    /// </summary>
    public string ThreeLetterIsoCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the numeric ISO code
    /// </summary>
    public int NumericIsoCode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether customers in this stateProvince must be charged EU VAT
    /// </summary>
    public bool SubjectToVat { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entity is published
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entity is limited/restricted to certain stores
    /// </summary>
    public bool LimitedToStores { get; set; }
}