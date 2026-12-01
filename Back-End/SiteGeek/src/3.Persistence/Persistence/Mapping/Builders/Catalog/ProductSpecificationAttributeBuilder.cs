using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product specification attribute entity builder
/// </summary>
public partial class ProductSpecificationAttributeBuilder : EntityBuilder<ProductSpecificationAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductSpecificationAttribute.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductSpecificationAttribute.SpecificationAttributeOptionId)).AsInt32().NotNullable().ForeignKey<SpecificationAttributeOption>()
            .WithColumn(nameof(ProductSpecificationAttribute.CustomValue)).AsString(4000).Nullable()
            .WithColumn(nameof(ProductSpecificationAttribute.AttributeTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductSpecificationAttribute.AllowFiltering)).AsBoolean().Nullable()
            .WithColumn(nameof(ProductSpecificationAttribute.ShowOnProductPage)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductSpecificationAttribute.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductSpecificationAttribute.Highlight)).AsBoolean().NotNullable();
    }

    #endregion
}