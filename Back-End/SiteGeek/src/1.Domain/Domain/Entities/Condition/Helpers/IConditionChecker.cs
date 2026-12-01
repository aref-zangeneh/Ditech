using Domain.Primitives;

namespace Domain.Entities.Condition.Helpers;

public interface IConditionChecker
{
    Task<bool> CheckAsync(Condition condition, IList<BaseEntity> entities);
}