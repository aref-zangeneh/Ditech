using Domain.Primitives;

namespace Domain.Extensions;

/// <summary>
/// Provides extension methods for entities derived from <see cref="BaseEntity"/>
/// </summary>
public static class BaseEntityExtensions
{
    /// <summary>
    /// Sorts a list of entities based on the order of their IDs provided in an array
    /// </summary>
    /// <typeparam name="T">The type of the entity, which must inherit from <see cref="BaseEntity"/></typeparam>
    /// <param name="items">The list of items to be sorted</param>
    /// <param name="ids">An array of IDs that defines the desired sort order</param>
    /// <returns>A new list of items sorted according to the provided ID order</returns>
    public static IList<T> SortAs<T>(this IList<T> items, int[] ids) where T : BaseEntity
    {
        return items.OrderBy(x => Array.IndexOf(ids, x.Id)).ToList();
    }
}