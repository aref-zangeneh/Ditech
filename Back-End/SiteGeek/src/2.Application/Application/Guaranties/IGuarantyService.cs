using Domain.Entities.Guaranties;
using SharedKernel;

namespace Application.Guaranties;

/// <summary>
/// Represents a service for managing guaranties.
/// </summary>
public partial interface IGuarantyService
{
    /// <summary>
    /// Insert a Guaranty 
    /// </summary>
    /// <param name="guaranty"></param>
    /// <returns></returns>
    Task InsertGuarantyAsync(Guaranty guaranty);

    /// <summary>
    /// Update a Guaranty
    /// </summary>
    /// <param name="guaranty"></param>
    /// <returns></returns>
    Task UpdateGuarantyAsync(Guaranty guaranty);

    /// <summary>
    /// Deletes a guaranty
    /// </summary>
    /// <param name="guaranty">guaranty</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<Tuple<bool, string>> DeleteGuarantyAsync(Guaranty guaranty);

    /// <summary>
    /// Gets a guaranty by identifier
    /// </summary>
    /// <param name="guarantyId">The guaranty identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the guaranty
    /// </returns>
    Task<Guaranty> GetGuarantyByIdAsync(int guarantyId);

    /// <summary>
    /// Gets a Guaranty by name
    /// </summary>
    /// <param name="guarantyName"></param>
    /// <returns></returns>
    Task<Guaranty> GetGuarantyByNameAsync(string guarantyName);


    /// <summary>
    /// Gets all guaranties
    /// </summary>
    /// <returns></returns>
    Task<IList<Guaranty>> GetAllGuaranties();

    /// <summary>
    ///Get guaranties by ids
    /// </summary>
    /// <param name="guarantyIds"></param>
    /// <returns></returns>
    Task<IList<Guaranty>> GetGuarantyByIdsAsync(int[] guarantyIds);

    /// <summary>
    /// Get child of guaranties by their parent id
    /// </summary>
    /// <param name="parentId"></param>
    /// <returns></returns>
    Task<IList<Guaranty>> GetChildGuarantiesByParentIdAsync(int parentId);

    /// <summary>
    /// Get children of guaranties
    /// </summary>
    /// <returns></returns>
    Task<IList<Guaranty>> GetChildGuarantiesAsync();

    /// <summary>
    /// Get guaranties parent
    /// </summary>
    /// <returns></returns>
    Task<IList<Guaranty>> GetParentGuarantiesAsync();

    /// <summary>
    /// Clear cache
    /// </summary>
    /// <returns></returns>
    Task ClearCacheAsync();

    /// <summary>
    /// Search Guaranties
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    Task<IPagedList<Guaranty>> SearchGuarantiesAsync(
        int pageIndex = 0,
        int pageSize = int.MaxValue,
        string name = "");
}
