using FluentMigrator.Runner;

namespace Persistence.Extensions;

public static class MigrationRunnerBuilderExtensions
{
    public static IMigrationRunnerBuilder SetCommandTimeout(this IMigrationRunnerBuilder builder)
    {
        var dataSettings = DataSettingsManager.LoadSettings();

        return dataSettings is not { SQLCommandTimeout: not null }
            ? builder
            : builder.WithGlobalCommandTimeout(TimeSpan.FromSeconds(dataSettings.SQLCommandTimeout.Value));
    }
}