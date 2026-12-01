using Domain.Entities.Condition.Operators;

namespace Domain.Entities.Condition.Helpers;

public interface IOperatorFactory
{
    IOperator CreateOperator(ConditionStatement conditionStatement);
}