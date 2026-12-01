using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a predefined product attribute value entity builder
/// </summary>
public partial class PredefinedProductAttributeValueBuilder : EntityBuilder<PredefinedProductAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PredefinedProductAttributeValue.ProductAttributeId)).AsInt32().NotNullable().ForeignKey<ProductAttribute>()
            .WithColumn(nameof(PredefinedProductAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.PriceAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.PriceAdjustmentUsePercentage)).AsBoolean().NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.WeightAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.Cost)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(PredefinedProductAttributeValue.ColorCode)).AsString(20).NotNullable(); // Enough for hex codes like #RRGGBB
    }

    #endregion
}