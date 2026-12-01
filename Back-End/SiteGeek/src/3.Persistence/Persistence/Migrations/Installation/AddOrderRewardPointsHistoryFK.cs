//Note: we use this migration instead of build rules because
//both tables (Order and RewardPointsHistory) have FK to each other
//and cant be created by the Create.TableFor method
//if we specify both FK by the build rules,
//so we extract one FK into separate migration 
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using FluentMigrator;
using Persistence.Migrations.Enums;
using System.Data;

namespace Persistence.Migrations.Installation;

[SiteGeekSchemaMigration("2025/09/21 21:07:00:2551771", "Add FK on RewardPointsHistory into order table", MigrationProcessType.Installation)]
public class AddOrderRewardPointsHistoryFK : ForwardOnlyMigration
{
    #region Methods          

    public override void Up()
    {
        var dataSettings = DataSettingsManager.LoadSettings();

        //foreign keys are not supported in SQLite
        if (dataSettings.DataProvider == DataProviderType.Unknown)
            return;

        Create.ForeignKey().FromTable(nameof(Order)).ForeignColumn(nameof(Order.RewardPointsHistoryEntryId))
            .ToTable(nameof(RewardPointsHistory)).PrimaryColumn(nameof(RewardPointsHistory.Id)).OnDelete(Rule.None);
    }

    #endregion
}