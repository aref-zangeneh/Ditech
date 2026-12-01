using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount product mapping entity builder
/// </summary>
public partial class DiscountSkuMappingBuilder : EntityBuilder<DiscountSkuMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountSkuMapping), nameof(DiscountSkuMapping.DiscountId)))
                .AsInt32().ForeignKey<Discount>()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountSkuMapping), nameof(DiscountSkuMapping.Sku)))
                .AsString();
    }

    #endregion
}