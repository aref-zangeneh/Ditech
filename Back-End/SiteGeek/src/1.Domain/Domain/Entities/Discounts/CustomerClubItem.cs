using Domain.Primitives;

namespace Domain.Entities.Discounts;

/// <summary>
/// Represents a customerclub items
/// </summary>
public partial class CustomerClubItem : BaseEntity
{
    /// <summary>
    /// Gets or sets product id
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets customer club identifier
    /// </summary>
    public int CustomerClubId { get; set; }

    /// <summary>
    /// Gets or sets received points
    /// </summary>
    public int ReceivedPoints { get; set; }

    /// <summary>
    /// Gets or sets the custom code
    /// </summary>
    public string? CustomCode { get; set; }

    /// <summary>
    /// Gets or sets the quantity of purchased items
    /// </summary>
    public int ProductQuantity { get; set; }

}