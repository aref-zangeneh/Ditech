namespace Application.Shipping.Dto;

/// <summary>
/// Shipment status event
/// </summary>
public partial class ShipmentStatusEvent
{
    /// <summary>
    /// Event name
    /// </summary>
    public string EventName { get; set; } = string.Empty;

    /// <summary>
    /// Location
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// two-letter stateProvince code
    /// </summary>
    public string StateProvinceCode { get; set; } = string.Empty;

    /// <summary>
    /// Date
    /// </summary>
    public DateTime? Date { get; set; }
}