using System.Globalization;

namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Represents a comparison operator that checks whether two values are not equal.
/// Supports both numeric and string comparisons.
/// </summary>
public class NotEqualOperator : IOperator
{
    /// <summary>
    /// Determines whether the specified value is not equal to the attribute value.
    /// If both values can be parsed as decimals, a numeric comparison is performed;
    /// otherwise, a case-sensitive string comparison is used.
    /// </summary>
    /// <param name="value">The value to compare</param>
    /// <param name="attrValue">The attribute value to compare against</param>
    /// <returns>true if the values are not equal; otherwise, false</returns>
    public bool Match(string value, string attrValue)
    {
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) &&
            decimal.TryParse(attrValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
            return result != result2;

        return value != attrValue;
    }
}