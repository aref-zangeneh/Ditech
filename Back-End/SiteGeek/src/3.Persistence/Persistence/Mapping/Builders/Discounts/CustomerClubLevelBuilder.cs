using Domain.Entities.Discounts;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Discounts;

/// <summary>
/// Represents a customer club level entity builder
/// </summary>
public partial class CustomerClubLevelBuilder : EntityBuilder<CustomerClubLevel>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerClubLevel.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CustomerClubLevel.PointsFrom)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubLevel.PointsTo)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerClubLevel.SystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(CustomerClubLevel.Deleted)).AsBoolean().NotNullable();
    }

    #endregion
}