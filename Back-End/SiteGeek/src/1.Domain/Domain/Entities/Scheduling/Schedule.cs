using Domain.Entities.Condition.Enums;
using Domain.Entities.Scheduling.Enums;
using Domain.Primitives;

namespace Domain.Entities.Scheduling;

/// <summary>
/// Represents a scheduling rule that controls the visibility or activation
/// of an entity (such as a promotion, widget, or campaign) based on time and pattern configuration
/// </summary>
public class Schedule : BaseEntity
{
    /// <summary>
    /// Gets or sets the type of the entity this schedule is associated with (e.g., Widget, ProductRibbon)
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the ID of the specific entity being scheduled
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the start date and time when the entity should become active
    /// </summary>
    public DateTime? EntityFromDate { get; set; }

    /// <summary>
    /// Gets or sets the end date and time when the entity should become inactive
    /// </summary>
    public DateTime? EntityToDate { get; set; }

    /// <summary>
    /// Gets or sets the type of schedule pattern (e.g., daily, weekly, monthly)
    /// </summary>
    public SchedulePatternType SchedulePatternType { get; set; }

    /// <summary>
    /// Gets or sets the time of day when the schedule becomes active (within the pattern)
    /// </summary>
    public TimeSpan? SchedulePatternFromTime { get; set; }

    /// <summary>
    /// Gets or sets the time of day when the schedule becomes inactive (within the pattern)
    /// </summary>
    public TimeSpan? SchedulePatternToTime { get; set; }

    /// <summary>
    /// Gets or sets the exact day of the month or week for applying the schedule (depends on pattern)
    /// </summary>
    public int? ExactDayValue { get; set; }

    /// <summary>
    /// Gets or sets the starting day of a monthly range schedule
    /// </summary>
    public int? EveryMonthFromDayValue { get; set; }

    /// <summary>
    /// Gets or sets the ending day of a monthly range schedule
    /// </summary>
    public int? EveryMonthToDayValue { get; set; }
}
