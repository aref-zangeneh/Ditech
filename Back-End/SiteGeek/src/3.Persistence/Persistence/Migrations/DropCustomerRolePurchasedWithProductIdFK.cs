using Domain.Entities.Customers;
using FluentMigrator;
using Persistence.Extensions;
using Persistence.Mapping;
using Persistence.Migrations.Enums;
using System.Data;

namespace Persistence.Migrations;

[SiteGeekSchemaMigration("2025/01/14 00:00:00:0000000", "Drop FK constraint on CustomerRole.PurchasedWithProductId", MigrationProcessType.Installation)]
public class DropCustomerRolePurchasedWithProductIdFK : ForwardOnlyMigration
{
    #region Methods

    public override void Up()
    {
        var dataSettings = DataSettingsManager.LoadSettings();

        //foreign keys are not supported in SQLite
        if (dataSettings.DataProvider == DataProviderType.Unknown)
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(CustomerRole));
        var foreignKeyName = "FK_CustomerRole_PurchasedWithProductId_Product_Id";

        // FIX: Check if the constraint exists before dropping it
        if (Schema.Table(tableName).Constraint(foreignKeyName).Exists())
        {
            Delete.ForeignKey(foreignKeyName).OnTable(tableName);
        }
    }

    #endregion
}

