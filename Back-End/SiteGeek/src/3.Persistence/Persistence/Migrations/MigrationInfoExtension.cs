using FluentMigrator.Infrastructure;
using System.Reflection;

namespace Persistence.Migrations;

public static partial class MigrationInfoExtension
{
    /// <summary>
    /// Gets the flag which indicate whether the migration should be applied into DB on the debug mode
    /// </summary>
    public static bool IsNeedToApplyInDbOnDebugMode(this IMigrationInfo info)
    {
        var applyInDbOnDebugMode = info.Migration.GetType().GetCustomAttribute<SiteGeekMigrationAttribute>()?.ApplyInDbOnDebugMode;

        return applyInDbOnDebugMode ?? true;
    }
}