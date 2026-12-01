using Domain.Primitives;

namespace Domain.Entities.Customers;

public partial class CustomerRecommendation : BaseEntity
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the product identifier
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the value that indicates whether the customer recommends this product
    /// </summary>
    public bool Recommend { get; set; }

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

}
