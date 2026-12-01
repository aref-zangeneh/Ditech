using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product review review type mapping entity builder
/// </summary>
public partial class ProductReviewReviewTypeMappingBuilder : EntityBuilder<ProductReviewReviewTypeMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductReviewReviewTypeMapping.ProductReviewId)).AsInt32().NotNullable().ForeignKey<ProductReview>()
            .WithColumn(nameof(ProductReviewReviewTypeMapping.ReviewTypeId)).AsInt32().NotNullable().ForeignKey<ReviewType>()
            .WithColumn(nameof(ProductReviewReviewTypeMapping.Rating)).AsInt32().NotNullable();
    }

    #endregion
}