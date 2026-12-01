namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Represents a string comparison operator that checks if the attribute value does not contain the specified value
/// </summary>
public class DoesNotContainOperator : IOperator
{
    /// <summary>
    /// Determines whether the attribute value does not contain the specified value (case-insensitive)
    /// </summary>
    /// <param name="value">The value to check for exclusion</param>
    /// <param name="attrValue">The value to check within</param>
    /// <returns>true if <paramref name="attrValue"/> does not contain <paramref name="value"/>; otherwise, false</returns>
    public bool Match(string value, string attrValue)
    {
        return !attrValue.ToLower().Contains(value.ToLower());
    }
}