using Domain.Entities.SmartProductCollections;

namespace Application.SmartProductCollections;

/// <summary>
/// Products group service interface
/// </summary>
public interface IProductsGroupService
{
    /// <summary>
    /// Gets all products groups.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of all products groups
    /// </returns>
    Task<IList<ProductsGroup>> GetAllGroupsAsync();

    /// <summary>
    /// Gets a products group by its identifier.
    /// </summary>
    /// <param name="id">Group identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the products group
    /// </returns>
    Task<ProductsGroup> GetGroupByIdAsync(int id);

    /// <summary>
    /// Creates a new products group.
    /// </summary>
    /// <param name="group">The products group to create</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task CreateGroupAsync(ProductsGroup group);

    /// <summary>
    /// Updates an existing products group.
    /// </summary>
    /// <param name="group">The products group to update</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task UpdateGroupAsync(ProductsGroup group);

    /// <summary>
    /// Deletes a products group.
    /// </summary>
    /// <param name="group">The products group to delete</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task DeleteGroupAsync(ProductsGroup group);

    /// <summary>
    /// Gets all published products groups by widget zone.
    /// </summary>
    /// <param name="widgetZone">The widget zone identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of published products groups for the specified widget zone
    /// </returns>
    Task<IList<ProductsGroup>> GetAllPublishedGroupsByWidgetZoneAsync(string widgetZone);

    /// <summary>
    /// Gets all custom products groups.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of custom products groups
    /// </returns>
    Task<IList<ProductsGroup>> GetAllCustomGroupsAsync();
}