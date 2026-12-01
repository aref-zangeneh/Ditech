using Domain.Entities.Tasks;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Tasks;

/// <summary>
/// Represents a schedule task entity builder
/// </summary>
public partial class ScheduleTaskBuilder : EntityBuilder<ScheduleTask>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ScheduleTask.Name)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ScheduleTask.Type)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ScheduleTask.Seconds)).AsInt32().NotNullable()
            .WithColumn(nameof(ScheduleTask.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(ScheduleTask.StopOnError)).AsBoolean().NotNullable()
            .WithColumn(nameof(ScheduleTask.LastStartUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(ScheduleTask.LastEndUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(ScheduleTask.LastSuccessUtc)).AsDateTime().Nullable();
    }

    #endregion
}