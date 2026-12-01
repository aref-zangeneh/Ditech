namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Represents a default operator that always returns false.
/// This can be used as a fallback or placeholder when no valid comparison is applicable.
/// </summary>
public class DefaultFalseOperator : IOperator
{
    /// <summary>
    /// Always returns false regardless of the input values.
    /// </summary>
    /// <param name="value">The value to compare</param>
    /// <param name="attrValue">The attribute value to compare against</param>
    /// <returns>false</returns>
    public bool Match(string value, string attrValue)
    {
        return false;
    }
}