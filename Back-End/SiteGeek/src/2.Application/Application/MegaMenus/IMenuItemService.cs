using Domain.Entities.MegaMenu;

namespace Application.MegaMenus;

/// <summary>
/// Represents a service for managing Mega Menu items.
/// </summary>
public interface IMenuItemService
{
    /// <summary>
    /// Retrieves all menu items.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all menu items.
    /// </returns>
    Task<IList<MenuItem>> GetAllItemsAsync();

    /// <summary>
    /// Retrieves all menu items associated with a specific menu.
    /// </summary>
    /// <param name="menuId">The identifier of the menu.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of menu items for the given menu.
    /// </returns>
    Task<IList<MenuItem>> GetAllItemsForMenuAsync(int menuId);

    /// <summary>
    /// Retrieves all child items for a given menu item.
    /// </summary>
    /// <param name="menuItemId">The identifier of the parent menu item.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of child menu items.
    /// </returns>
    Task<IList<MenuItem>> GetAllChildrenForMenuItemAsync(int menuItemId);

    /// <summary>
    /// Retrieves a menu item by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the menu item.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the matched menu item.
    /// </returns>
    Task<MenuItem> GetMenuItemByIdAsync(int id);

    /// <summary>
    /// Creates a new menu item.
    /// </summary>
    /// <param name="menuItem">The menu item to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task CreateAsync(MenuItem menuItem);

    /// <summary>
    /// Updates an existing menu item.
    /// </summary>
    /// <param name="menuItem">The menu item to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(MenuItem menuItem);

    /// <summary>
    /// Deletes a menu item.
    /// </summary>
    /// <param name="menuItem">The menu item to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteAsync(MenuItem menuItem);
}
