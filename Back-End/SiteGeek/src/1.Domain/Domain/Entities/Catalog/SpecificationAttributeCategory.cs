using Domain.Primitives;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Catalog;

public class SpecificationAttributeCategory : BaseEntity, ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the category identifier
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the specification attribute group identifier
    /// </summary>
    public int SpecificationAttributeGroupId { get; set; }

    /// <summary>
    /// Gets or sets the category identifier
    /// </summary>
    [ForeignKey("CategoryID")]
    public Category Category { get; set; }

    /// <summary>
    /// Gets or sets the SpecificationAttributeGroup
    /// </summary>
    [ForeignKey("SpecificationAttributeGroupId")]
    public SpecificationAttributeGroup SpecificationAttributeGroup { get; set; }


    /// <summary>
    /// Gets or sets the value that indicates whether the record is deleted
    /// </summary>
    public bool Deleted { get; set; }
}