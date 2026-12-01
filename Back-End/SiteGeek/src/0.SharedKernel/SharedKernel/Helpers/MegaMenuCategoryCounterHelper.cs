namespace SharedKernel.Helpers;

/// <summary>
/// Provides helper functionality for tracking and incrementing the number of categories
/// associated with a specific Mega Menu
/// </summary>
public class MegaMenuCategoryCounterHelper : IMegaMenuCategoryCounterHelper
{
    /// <summary>
    /// Internal dictionary to keep track of category counts per menu ID
    /// </summary>
    private readonly IDictionary<int, int> _megaMenuCategoryCountCollection = new Dictionary<int, int>();

    /// <summary>
    /// Gets the current count of categories associated with the specified menu ID.
    /// Increments the count each time it's called for the same menu.
    /// </summary>
    /// <param name="menuId">The ID of the menu</param>
    /// <returns>The updated category count for the specified menu ID</returns>
    public int GetCategoryCount(int menuId)
    {
        if (_megaMenuCategoryCountCollection.TryGetValue(menuId, out var value))
            return _megaMenuCategoryCountCollection[menuId] = value + 1;

        _megaMenuCategoryCountCollection.Add(menuId, 1);
        return 1;
    }
}