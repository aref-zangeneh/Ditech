using Domain.Primitives;

namespace Domain.Entities.Condition.Helpers;

public interface IConditionTypeChecker<in T> where T : BaseEntity
{
    Task<bool> CheckStatementAsync(ConditionStatement statement, T entity);

    Task<bool?> CheckOverridesAsync(Condition condition, T entity);
}