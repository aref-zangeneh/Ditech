using System.Globalization;

namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Represents a comparison operator that checks whether the specified value 
/// is greater than or equal to the attribute value.
/// Only works for values that can be parsed as decimals.
/// </summary>
public class GreaterThanOrEqualToOperator : IOperator
{
    /// <summary>
    /// Determines whether the specified value is greater than or equal to the attribute value.
    /// Performs a numeric comparison using invariant culture formatting.
    /// </summary>
    /// <param name="value">The value to compare</param>
    /// <param name="attrValue">The attribute value to compare against</param>
    /// <returns>true if <paramref name="value"/> is greater than or equal to <paramref name="attrValue"/>; otherwise, false</returns>
    public bool Match(string value, string attrValue)
    {
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) &&
            decimal.TryParse(attrValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
            return result >= result2;

        return false;
    }
}