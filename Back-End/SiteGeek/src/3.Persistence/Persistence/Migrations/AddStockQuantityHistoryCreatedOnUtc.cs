using Domain.Entities.Catalog;
using FluentMigrator;
using Persistence.Mapping;
using Persistence.Migrations.Enums;

namespace Persistence.Migrations;

[SiteGeekMigration("2025/01/15 10:00:00:0000000", "Add CreatedOnUtc column to StockQuantityHistory table", MigrationProcessType.Update)]
public class AddStockQuantityHistoryCreatedOnUtc : ForwardOnlyMigration
{
    #region Methods

    public override void Up()
    {
        var dataSettings = DataSettingsManager.LoadSettings();

        // Skip if SQLite (not supported)
        if (dataSettings.DataProvider == DataProviderType.Unknown)
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(StockQuantityHistory));
        var columnName = nameof(StockQuantityHistory.CreatedOnUtc);

        // Check if column already exists before adding it
        if (!Schema.Table(tableName).Column(columnName).Exists())
        {
            Alter.Table(tableName)
                .AddColumn(columnName)
                .AsDateTime2()
                .NotNullable()
                .WithDefaultValue(SystemMethods.CurrentDateTime);
        }
    }

    #endregion
}

