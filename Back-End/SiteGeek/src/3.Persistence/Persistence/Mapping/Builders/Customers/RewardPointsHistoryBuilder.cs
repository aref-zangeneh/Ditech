using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a reward points history entity builder
/// </summary>
public partial class RewardPointsHistoryBuilder : EntityBuilder<RewardPointsHistory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RewardPointsHistory.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(RewardPointsHistory.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(RewardPointsHistory.Points)).AsInt32().NotNullable()
            .WithColumn(nameof(RewardPointsHistory.PointsBalance)).AsInt32().Nullable()
            .WithColumn(nameof(RewardPointsHistory.ValidPoints)).AsInt32().Nullable()
            .WithColumn(nameof(RewardPointsHistory.UsedAmount)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(RewardPointsHistory.Message)).AsString(1000).Nullable()
            .WithColumn(nameof(RewardPointsHistory.EndDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(RewardPointsHistory.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(RewardPointsHistory.UsedWithOrder)).AsGuid().Nullable();
    }

    #endregion
}