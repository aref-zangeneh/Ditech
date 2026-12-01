namespace SharedKernel.Helpers;

/// <summary>
/// Defines a contract for tracking and retrieving the number of categories
/// associated with a specific Mega Menu
/// </summary>
public interface IMegaMenuCategoryCounterHelper
{
    /// <summary>
    /// Gets the current count of categories associated with the specified menu ID.
    /// Increments the count each time it's called for the same menu.
    /// </summary>
    /// <param name="menuId">The ID of the menu</param>
    /// <returns>The updated category count for the specified menu ID</returns>
    int GetCategoryCount(int menuId);
}