using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product category entity builder
/// </summary>
public partial class ProductCategoryBuilder : EntityBuilder<ProductCategory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductCategory.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductCategory.CategoryId)).AsInt32().NotNullable().ForeignKey<Category>()
            .WithColumn(nameof(ProductCategory.IsFeaturedProduct)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductCategory.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}