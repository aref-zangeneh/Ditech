using Domain.Entities.Catalog;
using Domain.Primitives;

namespace Domain.Entities.Condition.FakeEntity;

/// <summary>
/// The ProductSpecification class represents a simplified or placeholder relationship 
/// between a product and its specification, inheriting from BaseEntity
/// </summary>
public class ProductSpecification : BaseEntity
{
    public ProductSpecification(Product product)
    {
        Product = product;
    }

    /// <summary>
    /// Gets or sets the product reference
    /// </summary>
    public Product Product { get; set; }
}