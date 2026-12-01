using System.Linq.Expressions;

namespace SharedKernel.Extensions.Data;
public static class QueryExtensions
{
    public static IQueryable<T> WhereBetween<T>(
        this IQueryable<T> source,
        Expression<Func<T, DateTime?>> startSelector,
        Expression<Func<T, DateTime?>> endSelector,
        DateTime compareDate)
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        var start = Expression.Invoke(startSelector, parameter);
        var end = Expression.Invoke(endSelector, parameter);

        var min = Expression.Constant(DateTime.MinValue, typeof(DateTime?));
        var max = Expression.Constant(DateTime.MaxValue, typeof(DateTime?));
        var now = Expression.Constant(compareDate, typeof(DateTime));

        var startCoalesce = Expression.Coalesce(start, min);
        var endCoalesce = Expression.Coalesce(end, max);

        var lowerBound = Expression.LessThanOrEqual(startCoalesce, now);
        var upperBound = Expression.GreaterThanOrEqual(endCoalesce, now);

        var betweenExpr = Expression.AndAlso(lowerBound, upperBound);

        var lambda = Expression.Lambda<Func<T, bool>>(betweenExpr, parameter);

        return source.Where(lambda);
    }

}