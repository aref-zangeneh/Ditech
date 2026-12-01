using Domain.Primitives;

namespace Domain.Entities.Customers;

/// <summary>
/// Represents a customer note
/// </summary>
public partial class CustomerNote : BaseEntity
{
    /// <summary>
    /// Gets or sets customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets ot sets note
    /// </summary>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets warehouse identifier
    /// </summary>
    public int WarehouseId { get; set; }

    /// <summary>
    /// Gets or sets issuer identifier
    /// </summary>
    public int IssuerId { get; set; }
}