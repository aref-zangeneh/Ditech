using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount entity builder
/// </summary>
public partial class CustomerClubBuilder : EntityBuilder<CustomerClub>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerClub.PhoneNumber)).AsString(100).Nullable()
            .WithColumn(nameof(CustomerClub.OrderTotal)).AsDecimal().NotNullable()
            .WithColumn(nameof(CustomerClub.Details)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(CustomerClub.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClub.OrderId)).AsInt32().Nullable()
            .WithColumn(nameof(CustomerClub.CreatedBy)).AsInt32().Nullable()
            .WithColumn(nameof(CustomerClub.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerClub.WarehouseId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClub.TotalDiscount)).AsDecimal().NotNullable()
            .WithColumn(nameof(CustomerClub.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}