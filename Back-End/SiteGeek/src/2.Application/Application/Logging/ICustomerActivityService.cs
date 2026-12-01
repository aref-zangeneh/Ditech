using Domain.Entities.Customers;
using Domain.Entities.Logging;
using Domain.Primitives;
using SharedKernel;

namespace Application.Logging;

/// <summary>
/// Represents a service for managing customer activity logs.
/// </summary>
public partial interface ICustomerActivityService
{
    /// <summary>
    /// Updates an activity log type item.
    /// </summary>
    /// <param name="activityLogType">Activity log type item to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateActivityTypeAsync(ActivityLogType activityLogType);

    /// <summary>
    /// Gets all activity log type items.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the list of activity log types.
    /// </returns>
    Task<IList<ActivityLogType>> GetAllActivityTypesAsync();

    /// <summary>
    /// Gets an activity log type item by its identifier.
    /// </summary>
    /// <param name="activityLogTypeId">Activity log type identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the activity log type item.
    /// </returns>
    Task<ActivityLogType> GetActivityTypeByIdAsync(int activityLogTypeId);

    /// <summary>
    /// Inserts a new activity log item.
    /// </summary>
    /// <param name="systemKeyword">System keyword representing the activity.</param>
    /// <param name="comment">Comment or description of the activity.</param>
    /// <param name="entity">Optional related entity.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the created activity log item.
    /// </returns>
    Task<ActivityLog> InsertActivityAsync(string systemKeyword, string comment, BaseEntity entity = null);

    /// <summary>
    /// Inserts a new activity log item for a specific customer.
    /// </summary>
    /// <param name="customer">Customer associated with the activity.</param>
    /// <param name="systemKeyword">System keyword representing the activity.</param>
    /// <param name="comment">Comment or description of the activity.</param>
    /// <param name="entity">Optional related entity.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the created activity log item.
    /// </returns>
    Task<ActivityLog> InsertActivityAsync(Customer customer, string systemKeyword, string comment, BaseEntity entity = null);

    /// <summary>
    /// Deletes an activity log item.
    /// </summary>
    /// <param name="activityLog">Activity log item to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteActivityAsync(ActivityLog activityLog);

    /// <summary>
    /// Gets all activity log items based on filtering criteria.
    /// </summary>
    /// <param name="createdOnFrom">Start date filter; pass null to ignore.</param>
    /// <param name="createdOnTo">End date filter; pass null to ignore.</param>
    /// <param name="customerId">Customer identifier; pass null to load all records.</param>
    /// <param name="activityLogTypeId">Activity log type identifier; pass null to load all records.</param>
    /// <param name="ipAddress">IP address filter; pass null or empty to load all records.</param>
    /// <param name="entityName">Entity name filter; pass null to load all records.</param>
    /// <param name="entityId">Entity identifier filter; pass null to load all records.</param>
    /// <param name="pageIndex">Page index.</param>
    /// <param name="pageSize">Page size.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the paginated list of activity logs.
    /// </returns>
    Task<IPagedList<ActivityLog>> GetAllActivitiesAsync(DateTime? createdOnFrom = null, DateTime? createdOnTo = null,
        int? customerId = null, int? activityLogTypeId = null, string ipAddress = null, string entityName = null, int? entityId = null,
        int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets all activity log items filtered by a list of customer identifiers or nulls.
    /// </summary>
    /// <param name="createdOnFrom">Start date filter; pass null to ignore.</param>
    /// <param name="createdOnTo">End date filter; pass null to ignore.</param>
    /// <param name="customerIds">Array of customer identifiers; pass null to include all.</param>
    /// <param name="activityLogTypeId">Activity log type identifier; pass null to load all records.</param>
    /// <param name="ipAddress">IP address filter; pass null or empty to load all records.</param>
    /// <param name="entityName">Entity name filter; pass null to load all records.</param>
    /// <param name="entityId">Entity identifier filter; pass null to load all records.</param>
    /// <param name="pageIndex">Page index.</param>
    /// <param name="pageSize">Page size.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the paginated list of activity logs.
    /// </returns>
    Task<IPagedList<ActivityLog>> GetAllActivitiesByCustomerIdsOrNullsAsync(DateTime? createdOnFrom = null, DateTime? createdOnTo = null,
        int[] customerIds = null, int? activityLogTypeId = null, string ipAddress = null, string entityName = null, int? entityId = null,
        int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets an activity log item by its identifier.
    /// </summary>
    /// <param name="activityLogId">Activity log identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the activity log item.
    /// </returns>
    Task<ActivityLog> GetActivityByIdAsync(int activityLogId);

    /// <summary>
    /// Clears all activity log records.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ClearAllActivitiesAsync();
}
