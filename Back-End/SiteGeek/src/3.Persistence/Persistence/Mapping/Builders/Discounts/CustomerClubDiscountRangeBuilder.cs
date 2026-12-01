using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a customer club discount range entity builder
/// </summary>
public partial class CustomerClubDiscountRangeBuilder : EntityBuilder<CustomerClubDiscountRange>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerClubDiscountRange.From)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubDiscountRange.To)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubDiscountRange.DiscountPercentage)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubDiscountRange.MaxDiscount)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(CustomerClubDiscountRange.CustomerClubLevelId)).AsInt32().NotNullable();
    }

    #endregion
}