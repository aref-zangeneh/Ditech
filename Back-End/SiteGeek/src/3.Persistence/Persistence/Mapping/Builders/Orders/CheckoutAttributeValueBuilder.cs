using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a checkout attribute value entity builder
/// </summary>
public partial class CheckoutAttributeValueBuilder : EntityBuilder<CheckoutAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CheckoutAttributeValue.CheckoutAttributeId)).AsInt32().ForeignKey<CheckoutAttribute>()
            .WithColumn(nameof(CheckoutAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CheckoutAttributeValue.ColorSquaresRgb)).AsString(100).Nullable()
            .WithColumn(nameof(CheckoutAttributeValue.PriceAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(CheckoutAttributeValue.WeightAdjustment)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(CheckoutAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(CheckoutAttributeValue.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}
