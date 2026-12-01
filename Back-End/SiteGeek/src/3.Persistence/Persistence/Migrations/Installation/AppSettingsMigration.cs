using FluentMigrator;
using Persistence.Migrations.Enums;
using SharedKernel.Configuration;
using SharedKernel.Helpers;
using SharedKernel.Infrastructure;

namespace Persistence.Migrations.Installation;

[SiteGeekMigration("2025/09/21 21:07:00:2551771", "Pseudo-migration to update appSettings.json file", MigrationProcessType.Update)]
public class AppSettingsMigration : MigrationBase
{
    public override void Up()
    {
        var fileProvider = EngineContext.Current.Resolve<ISiteGeekFileProvider>();

        var rootDir = fileProvider.MapPath("~/");

        var config = new WebOptimizerConfig
        {
            EnableTagHelperBundling = false,
            EnableCaching = true,
            EnableDiskCache = true,
            AllowEmptyBundle = true,
            CacheDirectory = fileProvider.Combine(rootDir, @"wwwroot\bundles")
        };

        AppSettingsHelper.SaveAppSettings(new List<IConfig> { config }, fileProvider);
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}