using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a specification attribute category entity builder
/// </summary>
public partial class SpecificationAttributeCategoryBuilder : EntityBuilder<SpecificationAttributeCategory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SpecificationAttributeCategory.CategoryId)).AsInt32().NotNullable().ForeignKey<Category>()
            .WithColumn(nameof(SpecificationAttributeCategory.SpecificationAttributeGroupId)).AsInt32().NotNullable().ForeignKey<SpecificationAttributeGroup>()
            .WithColumn(nameof(SpecificationAttributeCategory.Deleted)).AsBoolean().NotNullable();
    }

    #endregion
}