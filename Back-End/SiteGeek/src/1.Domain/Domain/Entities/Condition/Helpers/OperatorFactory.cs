using Domain.Entities.Condition.Enums;
using Domain.Entities.Condition.Operators;

namespace Domain.Entities.Condition.Helpers;

public class OperatorFactory : IOperatorFactory
{
    public IOperator CreateOperator(ConditionStatement conditionStatement)
    {
        return conditionStatement.OperatorType switch
        {
            OperatorType.EqualTo => new EqualOperator(),
            OperatorType.NotEqualTo => new NotEqualOperator(),
            OperatorType.GreaterThan => new GreaterThanOperator(),
            OperatorType.LessThan => new LessThanOperator(),
            OperatorType.GreaterThanOrEqualTo => new GreaterThanOrEqualToOperator(),
            OperatorType.LessThanOrEqualTo => new LessThanOrEqualToOperator(),
            OperatorType.Contains => new ContainsOperator(),
            OperatorType.DoesNotContain => new DoesNotContainOperator(),
            _ => new DefaultFalseOperator()
        };
    }
}