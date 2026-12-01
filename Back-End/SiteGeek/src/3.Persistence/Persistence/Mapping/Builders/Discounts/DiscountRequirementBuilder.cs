using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount requirement entity builder
/// </summary>
public partial class DiscountRequirementBuilder : EntityBuilder<DiscountRequirement>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DiscountRequirement.DiscountId)).AsInt32().ForeignKey<Discount>()
            .WithColumn(nameof(DiscountRequirement.ParentId)).AsInt32().Nullable().ForeignKey<DiscountRequirement>(onDelete: Rule.None)
            .WithColumn(nameof(DiscountRequirement.DiscountRequirementRuleSystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(DiscountRequirement.InteractionTypeId)).AsInt32().Nullable()
            .WithColumn(nameof(DiscountRequirement.IsGroup)).AsBoolean().NotNullable();
    }

    #endregion
}