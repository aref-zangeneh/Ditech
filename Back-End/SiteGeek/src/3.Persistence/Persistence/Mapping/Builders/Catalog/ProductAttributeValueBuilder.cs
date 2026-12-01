using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product attribute value entity builder
/// </summary>
public partial class ProductAttributeValueBuilder : EntityBuilder<ProductAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductAttributeValue.ProductAttributeMappingId)).AsInt32().NotNullable().ForeignKey<ProductAttributeMapping>()
            .WithColumn(nameof(ProductAttributeValue.AttributeValueTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.AssociatedProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductAttributeValue.ColorSquaresRgb)).AsString(100).Nullable()
            .WithColumn(nameof(ProductAttributeValue.ImageSquaresPictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.PriceAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(ProductAttributeValue.PriceAdjustmentUsePercentage)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.WeightAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(ProductAttributeValue.Cost)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(ProductAttributeValue.CustomerEntersQty)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.Quantity)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductAttributeValue.PictureId)).AsInt32().NotNullable();
    }

    #endregion
}
