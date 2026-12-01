using Domain.Entities.MegaMenu;

namespace Application.MegaMenus;

/// <summary>
/// Represents a service for managing Mega Menus.
/// </summary>
public interface IMenuService
{
    /// <summary>
    /// Retrieves all available menus.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all menus.
    /// </returns>
    Task<IList<Menu>> GetAllMenusAsync();

    /// <summary>
    /// Retrieves menus assigned to a specific widget zone.
    /// </summary>
    /// <param name="widgetZone">The widget zone identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of menus for the given widget zone.
    /// </returns>
    Task<IList<Menu>> GetMenusByWidgetZoneAsync(string widgetZone);

    /// <summary>
    /// Retrieves a menu by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the menu.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the matched menu.
    /// </returns>
    Task<Menu> GetMenuByIdAsync(int id);

    /// <summary>
    /// Creates a new menu.
    /// </summary>
    /// <param name="menu">The menu to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task CreateMenuAsync(Menu menu);

    /// <summary>
    /// Updates an existing menu.
    /// </summary>
    /// <param name="menu">The menu to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateMenuAsync(Menu menu);

    /// <summary>
    /// Deletes a menu.
    /// </summary>
    /// <param name="menu">The menu to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteMenuAsync(Menu menu);
}
