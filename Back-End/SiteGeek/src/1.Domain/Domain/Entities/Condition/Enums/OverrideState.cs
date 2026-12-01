namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the override state for a condition, indicating whether it should be included or excluded
/// </summary>
public enum OverrideState
{
    /// <summary>
    /// The condition is explicitly included for the target (e.g., customer)
    /// </summary>
    Include,

    /// <summary>
    /// The condition is explicitly excluded for the target (e.g., customer)
    /// </summary>
    Exclude
}