using Persistence.Migrations.Enums;
using SharedKernel;

namespace Persistence.Migrations;

/// <summary>
/// Attribute for update migration
/// </summary>
public partial class SiteGeekUpdateMigrationAttribute : SiteGeekMigrationAttribute
{
    /// <summary>
    /// Initializes a new instance of the SiteGeekUpdateMigrationAttribute class
    /// </summary>
    /// <param name="dateTime">The migration date time string to convert on version</param>
    /// <param name="sitegeekVersion">sitegeek full version</param>
    /// <param name="migrationType">The migration type</param>
    public SiteGeekUpdateMigrationAttribute(string dateTime, string sitegeekVersion, UpdateMigrationType migrationType) :
        base(dateTime, sitegeekVersion, migrationType, MigrationProcessType.Update)
    {
        ApplyInDbOnDebugMode = !_config.SiteGeekVersion.Equals(SiteGeekVersion.CURRENT_VERSION, StringComparison.CurrentCultureIgnoreCase);
    }
}