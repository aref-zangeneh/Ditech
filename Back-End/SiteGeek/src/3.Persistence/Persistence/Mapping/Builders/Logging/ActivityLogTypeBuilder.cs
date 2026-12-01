using Domain.Entities.Logging;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Logging;

/// <summary>
/// Represents an activity log type entity builder
/// </summary>
public partial class ActivityLogTypeBuilder : EntityBuilder<ActivityLogType>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ActivityLogType.SystemKeyword)).AsString(100).NotNullable()
            .WithColumn(nameof(ActivityLogType.Name)).AsString(200).NotNullable()
            .WithColumn(nameof(ActivityLogType.Enabled)).AsBoolean().NotNullable();
    }

    #endregion
}