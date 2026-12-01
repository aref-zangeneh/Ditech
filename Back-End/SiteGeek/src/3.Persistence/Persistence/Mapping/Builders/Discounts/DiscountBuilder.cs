using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount entity builder
/// </summary>
public partial class DiscountBuilder : EntityBuilder<Discount>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Discount.Name)).AsString(200).NotNullable()
            .WithColumn(nameof(Discount.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Discount.DiscountTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(Discount.UsePercentage)).AsBoolean().NotNullable()
            .WithColumn(nameof(Discount.DiscountPercentage)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Discount.DiscountAmount)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Discount.MaximumDiscountAmount)).AsDecimal(18, 4).Nullable()
            .WithColumn(nameof(Discount.StartDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Discount.EndDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Discount.RequiresCouponCode)).AsBoolean().NotNullable()
            .WithColumn(nameof(Discount.CouponCode)).AsString(100).Nullable()
            .WithColumn(nameof(Discount.IsCumulative)).AsBoolean().NotNullable()
            .WithColumn(nameof(Discount.DiscountLimitationId)).AsInt32().NotNullable()
            .WithColumn(nameof(Discount.LimitationTimes)).AsInt32().NotNullable()
            .WithColumn(nameof(Discount.MaximumDiscountedQuantity)).AsInt32().Nullable()
            .WithColumn(nameof(Discount.AppliedToSubCategories)).AsBoolean().NotNullable();
    }

    #endregion
}