using Domain.Primitives;

namespace Domain.Entities.Shipping;

/// <summary>
/// Represents a shipping method-stateProvince mapping class
/// </summary>
public partial class ShippingMethodStateProvinceMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the shipping method identifier
    /// </summary>
    public int ShippingMethodId { get; set; }

    /// <summary>
    /// Gets or sets the stateProvince identifier
    /// </summary>
    public int StateProvinceId { get; set; }
}