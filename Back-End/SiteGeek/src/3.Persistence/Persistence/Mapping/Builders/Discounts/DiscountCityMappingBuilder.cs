using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount category mapping entity builder
/// </summary>
public partial class DiscountCityMappingBuilder : EntityBuilder<DiscountCityMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountCityMapping), nameof(DiscountCityMapping.DiscountId)))
                .AsInt32().PrimaryKey().ForeignKey<Discount>()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(DiscountCityMapping), nameof(DiscountCityMapping.EntityId)))
                .AsInt32().PrimaryKey().ForeignKey<City>();
    }

    #endregion
}