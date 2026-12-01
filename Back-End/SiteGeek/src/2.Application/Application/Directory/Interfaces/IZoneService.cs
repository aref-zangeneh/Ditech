using Domain.Entities.Common;
using Domain.Entities.Directory;
using System.Linq.Expressions;

namespace Application.Directory.Interfaces;

/// <summary>
/// State province service interface
/// </summary>
public partial interface IZoneService
{
    /// <summary>
    /// Deletes a Zone
    /// </summary>
    /// <param name="zone">The Zone</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteZoneAsync(Zone zone);

    /// <summary>
    /// Gets a Zone
    /// </summary>
    /// <param name="zoneId">The Zone identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Zone
    /// </returns>
    Task<Zone> GetZoneByIdAsync(int zoneId);

    /// <summary>
    /// Get a zone name by zoneId
    /// </summary>
    /// <param name="ZoneId">The Zone identifier</param>
    /// <returns>return task result contains zone name</returns>
    Task<string> GetZoneNameByIdAsync(int? zoneId);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="address"></param>
    /// <returns></returns>
    Task<Zone> GetZoneByAddressAsync(Address address);

    /// <summary>
    /// Gets all states/provinces
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the states
    /// </returns>
    Task<IList<Zone>> GetZonesAsync(bool showHidden = false);

    /// <summary>
    ///
    /// </summary>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    Task<IList<Zone>> GetZonesByIdsAsync(int[] zoneIds, bool showHidden = false);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns></returns>
    Task<bool> Any(Expression<Func<Zone, bool>> predicate);

    /// <summary>
    /// Inserts a Zone
    /// </summary>
    /// <param name="zone">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertZoneAsync(Zone zone);

    /// <summary>
    /// Updates a Zone
    /// </summary>
    /// <param name="zone">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateZoneAsync(Zone zone);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cityId"></param>
    /// <returns></returns>
    Task<IList<Zone>> GetZonesByCityIdAsync(int cityId);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cityId"></param>
    /// <param name="languageId"></param>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    Task<IList<Zone>> GetZonesByCityIdAsync(int cityId, int languageId = 0, bool showHidden = false);

    /// <summary>
    ///
    /// </summary>
    /// <param name="cityId"></param>
    /// <returns></returns>
    Task<Zone> GetZoneByCityIdAsync(int cityId);
}