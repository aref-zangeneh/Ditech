namespace Domain.Entities.Condition.Operators;

/// <summary>
/// Defines a contract for implementing comparison operators used in evaluating condition statements
/// </summary>
public interface IOperator
{
    /// <summary>
    /// Evaluates whether the specified value satisfies the condition based on the attribute value
    /// </summary>
    /// <param name="value">The value to compare</param>
    /// <param name="attrValue">The attribute value to compare against</param>
    /// <returns>true if the condition is met; otherwise, false</returns>
    bool Match(string value, string attrValue);
}