using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a customer club item entity builder
/// </summary>
public partial class CustomerClubItemBuilder : EntityBuilder<CustomerClubItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerClubItem.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubItem.CustomerClubId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubItem.ReceivedPoints)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubItem.CustomCode)).AsString(200).Nullable()
            .WithColumn(nameof(CustomerClubItem.ProductQuantity)).AsInt32().NotNullable();
    }

    #endregion
}