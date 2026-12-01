using Domain.Entities.Condition.Enums;
using Domain.Entities.Condition.Operators;
using Domain.Entities.Topics;
using Domain.Primitives;
using System.Globalization;

namespace Domain.Entities.Condition.Helpers;

public class TopicConditionTypeChecker<T> : IConditionTypeChecker<BaseEntity> where T : Topic
{
    private IOperator _operator;
    private IOperatorFactory _operatorFactory;

    private IOperatorFactory OperatorFactory => _operatorFactory ??= new OperatorFactory();

    public async Task<bool?> CheckOverridesAsync(Condition condition, BaseEntity entity)
    {
        await Task.CompletedTask;
        return null;
    }

    public async Task<bool> CheckStatementAsync(ConditionStatement conditionStatement, BaseEntity entity)
    {
        if (conditionStatement.ConditionType != ConditionType.Topic)
            throw new ArgumentException("Condition type is not a topic");
        var topic = entity as Topic;
        _operator = OperatorFactory.CreateOperator(conditionStatement);
        var value = conditionStatement.Value;
        if (conditionStatement.ConditionProperty == 1) return CheckSystemName(topic, value);
        return await Task.FromResult(false);
    }

    private bool CheckSystemName(Topic topic, string value)
    {
        return _operator.Match(value, topic.Id.ToString(CultureInfo.InvariantCulture));
    }
}