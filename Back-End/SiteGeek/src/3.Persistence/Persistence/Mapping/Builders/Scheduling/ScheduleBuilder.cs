using Domain.Entities.Scheduling;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Scheduling;

/// <summary>
/// Represents a schedule entity builder
/// </summary>
public partial class ScheduleBuilder : EntityBuilder<Schedule>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Schedule.EntityType)).AsInt32().NotNullable()
            .WithColumn(nameof(Schedule.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(Schedule.EntityFromDate)).AsDateTime().Nullable()
            .WithColumn(nameof(Schedule.EntityToDate)).AsDateTime().Nullable()
            .WithColumn(nameof(Schedule.SchedulePatternType)).AsInt32().NotNullable()
            .WithColumn(nameof(Schedule.SchedulePatternFromTime)).AsTime().Nullable()
            .WithColumn(nameof(Schedule.SchedulePatternToTime)).AsTime().Nullable()
            .WithColumn(nameof(Schedule.ExactDayValue)).AsInt32().Nullable()
            .WithColumn(nameof(Schedule.EveryMonthFromDayValue)).AsInt32().Nullable()
            .WithColumn(nameof(Schedule.EveryMonthToDayValue)).AsInt32().Nullable();
    }

    #endregion
}