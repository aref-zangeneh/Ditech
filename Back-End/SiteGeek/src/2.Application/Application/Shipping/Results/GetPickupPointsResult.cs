using Domain.Entities.Shipping;

namespace Application.Shipping.Results;

/// <summary>
/// Represents a response of getting pickup points
/// </summary>
public partial class GetPickupPointsResult
{
    /// <summary>
    /// Gets or sets a list of pickup points
    /// </summary>
    public IList<PickupPoint> PickupPoints { get; set; } = new List<PickupPoint>();

    /// <summary>
    /// Gets or sets errors
    /// </summary>
    public IList<string> Errors { get; set; } = new List<string>();

    /// <summary>
    /// Gets a value indicating whether request has been completed successfully
    /// </summary>
    public bool Success => Errors.Count == 0;

    /// <summary>
    /// Add error
    /// </summary>
    /// <param name="error">Error</param>
    public void AddError(string error)
    {
        Errors.Add(error);
    }
}