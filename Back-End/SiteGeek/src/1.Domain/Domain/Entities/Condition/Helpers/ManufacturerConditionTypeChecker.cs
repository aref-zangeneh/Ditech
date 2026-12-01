using Domain.Entities.Catalog;
using Domain.Entities.Condition.Enums;
using Domain.Entities.Condition.Operators;
using Domain.Primitives;
using System.Globalization;

namespace Domain.Entities.Condition.Helpers;

public class ManufacturerConditionTypeChecker<T> : IConditionTypeChecker<BaseEntity> where T : Manufacturer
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
        if (conditionStatement.ConditionType != ConditionType.Manufacturer)
            throw new ArgumentException("Condition type is not a manufacturer");
        var manufacturer = entity as Manufacturer;
        _operator = OperatorFactory.CreateOperator(conditionStatement);
        var value = conditionStatement.Value;
        if (conditionStatement.ConditionProperty == 1) return CheckName(manufacturer, value);
        return await Task.FromResult(false);
    }

    private bool CheckName(Manufacturer manufacturer, string value)
    {
        return _operator.Match(value, manufacturer.Id.ToString(CultureInfo.InvariantCulture));
    }
}