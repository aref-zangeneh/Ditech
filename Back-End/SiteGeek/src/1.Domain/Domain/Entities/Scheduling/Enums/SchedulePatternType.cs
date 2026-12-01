namespace Domain.Entities.Scheduling.Enums;

/// <summary>
/// Represents the scheduling pattern used to determine on which days an entity should be active
/// </summary>
public enum SchedulePatternType
{
    /// <summary>
    /// The schedule applies every day
    /// </summary>
    Everyday = 5,

    /// <summary>
    /// The schedule applies every month, possibly within a range of days
    /// </summary>
    EveryMonth = 10,

    /// <summary>
    /// The schedule applies only on odd-numbered days (e.g., 1st, 3rd, 5th)
    /// </summary>
    OnOddDays = 0xF,

    /// <summary>
    /// The schedule applies only on even-numbered days (e.g., 2nd, 4th, 6th)
    /// </summary>
    OnEvenDays = 20,

    /// <summary>
    /// The schedule applies on an exact day of the month (e.g., 15th)
    /// </summary>
    OnExactDay = 25,

    /// <summary>
    /// The schedule applies on Mondays
    /// </summary>
    OnMondays = 30,

    /// <summary>
    /// The schedule applies on Tuesdays
    /// </summary>
    OnTuesdays = 35,

    /// <summary>
    /// The schedule applies on Wednesdays
    /// </summary>
    OnWednesdays = 40,

    /// <summary>
    /// The schedule applies on Thursdays
    /// </summary>
    OnThursdays = 45,

    /// <summary>
    /// The schedule applies on Fridays
    /// </summary>
    OnFridays = 50,

    /// <summary>
    /// The schedule applies on Saturdays
    /// </summary>
    OnSaturdays = 55,

    /// <summary>
    /// The schedule applies on Sundays
    /// </summary>
    OnSundays = 60,

    /// <summary>
    /// The schedule applies from Monday through Friday
    /// </summary>
    FromMondayToFriday = 65,

    /// <summary>
    /// The schedule applies on weekends (Saturday and Sunday)
    /// </summary>
    OnSaturdaysAndSundays = 70
}