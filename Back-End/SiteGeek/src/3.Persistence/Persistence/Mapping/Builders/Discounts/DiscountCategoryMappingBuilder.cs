using Domain.Entities.Catalog;
using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount city mapping entity builder
/// </summary>
public partial class DiscountCategoryMappingBuilder : EntityBuilder<DiscountCategoryMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountCategoryMapping), nameof(DiscountCategoryMapping.DiscountId)))
                .AsInt32().PrimaryKey().ForeignKey<Discount>()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountCategoryMapping), nameof(DiscountCategoryMapping.EntityId)))
                .AsInt32().PrimaryKey().ForeignKey<Category>();
    }

    #endregion
}