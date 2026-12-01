namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Represents a string comparison operator that checks if the attribute value contains the specified value
/// </summary>
public class ContainsOperator : IOperator
{
    /// <summary>
    /// Determines whether the attribute value contains the specified value (case-insensitive)
    /// </summary>
    /// <param name="value">The value to search for</param>
    /// <param name="attrValue">The value to search within</param>
    /// <returns>true if <paramref name="attrValue"/> contains <paramref name="value"/>; otherwise, false</returns>
    public bool Match(string value, string attrValue)
    {
        return attrValue.ToLower().Contains(value.ToLower());
    }
}