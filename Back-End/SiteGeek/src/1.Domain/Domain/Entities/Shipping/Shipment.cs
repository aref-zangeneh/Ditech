using Domain.Primitives;

namespace Domain.Entities.Shipping;

/// <summary>
/// Represents a shipment record
/// </summary>
public partial class Shipment : BaseEntity
{
    /// <summary>
    /// Gets or sets the order identifier
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the tracking number of this shipment
    /// </summary>
    public string TrackingNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the post tracking number
    /// </summary>
    public string PostTrackingNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Delivery Code of this shipment
    /// </summary>
    public string DeliveryCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total weight of this shipment
    /// It's nullable for compatibility with the previous versions
    /// </summary>
    public decimal? TotalWeight { get; set; }

    /// <summary>
    /// Gets or sets the shipped date and time
    /// </summary>
    public DateTime? ShippedDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the delivery date and time
    /// </summary>
    public DateTime? DeliveryDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the admin comment
    /// </summary>
    public string AdminComment { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the tipax post tracking number
    /// </summary>
    public string TipaxPostTrackingNumber { get; set; }

    /// <summary>
    /// Gets or sets the ready for pickup date and time
    /// </summary>
    public DateTime? ReadyForPickupDateUtc { get; set; }
}