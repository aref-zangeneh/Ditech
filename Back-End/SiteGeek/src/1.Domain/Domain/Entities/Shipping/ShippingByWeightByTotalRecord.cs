using Domain.Primitives;

namespace Domain.Entities.Shipping;

/// <summary>
/// Represents a shipping rate record based on weight and order total
/// </summary>
public partial class ShippingByWeightByTotalRecord : BaseEntity
{
    /// <summary>
    /// Gets or sets the store identifier.
    /// </summary>
    public int StoreId { get; set; }

    /// <summary>
    /// Gets or sets the warehouse identifier.
    /// </summary>
    public int WarehouseId { get; set; }

    /// <summary>
    /// Gets or sets the state or province identifier.
    /// </summary>
    public int StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the zone identifier.
    /// </summary>
    public int ZoneId { get; set; }

    /// <summary>
    /// Gets or sets the city identifier.
    /// </summary>
    public int CityId { get; set; }

    /// <summary>
    /// Gets or sets the zip or postal code.
    /// </summary>
    public string Zip { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the shipping method identifier.
    /// </summary>
    public int ShippingMethodId { get; set; }

    /// <summary>
    /// Gets or sets the number of transit days.
    /// </summary>
    public int? TransitDays { get; set; }

    /// <summary>
    /// Gets or sets the lower bound of the weight range.
    /// </summary>
    public decimal WeightFrom { get; set; }

    /// <summary>
    /// Gets or sets the upper bound of the weight range.
    /// </summary>
    public decimal WeightTo { get; set; }

    /// <summary>
    /// Gets or sets the lower bound of the order subtotal range.
    /// </summary>
    public decimal OrderSubtotalFrom { get; set; }

    /// <summary>
    /// Gets or sets the upper bound of the order subtotal range.
    /// </summary>
    public decimal OrderSubtotalTo { get; set; }

    /// <summary>
    /// Gets or sets the additional fixed cost added to the shipping charge.
    /// </summary>
    public decimal AdditionalFixedCost { get; set; }

    /// <summary>
    /// Gets or sets the percentage of the order subtotal to charge as shipping.
    /// </summary>
    public decimal PercentageRateOfSubtotal { get; set; }

    /// <summary>
    /// Gets or sets the rate to charge per weight unit.
    /// </summary>
    public decimal RatePerWeightUnit { get; set; }

    /// <summary>
    /// Gets or sets the lower weight limit for applying this rate.
    /// </summary>
    public decimal LowerWeightLimit { get; set; }
}
