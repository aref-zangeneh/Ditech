using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Domain.Defaults;
using Domain.Entities.Common;
using Domain.Entities.Directory;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;
using System.Linq.Expressions;

namespace Application.Directory;

/// <summary>
/// State province service
/// </summary>
public partial class ZoneService : IZoneService
{
    #region Fields

    private readonly IStaticCacheManager _staticCacheManager;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<Zone> _zoneRepository;

    #endregion

    #region Ctor

    public ZoneService(IStaticCacheManager staticCacheManager,
        ILocalizationService localizationService,
        IRepository<Zone> zoneRepository)
    {
        _staticCacheManager = staticCacheManager;
        _localizationService = localizationService;
        _zoneRepository = zoneRepository;
    }

    public async Task<bool> Any(Expression<Func<Zone, bool>> predicate)
    {
        return await _zoneRepository.Table.AnyAsync(predicate);
    }

    #endregion

    #region Methods
    /// <summary>
    /// Deletes a Zone
    /// </summary>
    /// <param name="zone">The Zone</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteZoneAsync(Zone zone)
    {
        await _zoneRepository.DeleteAsync(zone);
    }

    /// <summary>
    /// Gets a Zone
    /// </summary>
    /// <param name="zoneId">The Zone identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Zone
    /// </returns>
    public virtual async Task<Zone> GetZoneByIdAsync(int zoneId)
    {
        return await _zoneRepository.GetByIdAsync(zoneId, cache => default);
    }

    public virtual async Task<string> GetZoneNameByIdAsync(int? zoneId)
    {
        if (!zoneId.HasValue)
            return "";
        if (zoneId.Value == 0)
            return "";
        var zone = await GetZoneByIdAsync(zoneId.Value);
        return zone.Name;
    }

    /// <summary>
    /// Gets all states/provinces
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the states
    /// </returns>
    public virtual async Task<IList<Zone>> GetZonesAsync(bool showHidden = false)
    {
        var query = from sp in _zoneRepository.Table
                    orderby sp.CityId, sp.Name
                    where showHidden || !sp.Deleted
                    select sp;


        var zones = await _staticCacheManager.GetAsync(_staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.ZonesAllCacheKey, showHidden), async () => await query.ToListAsync());

        return zones;
    }

    public virtual async Task<IList<Zone>> GetZonesByCityIdAsync(int cityId, int languageId = 0, bool showHidden = false)
    {
        //var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.ZonesByCityCacheKey, cityId, languageId, showHidden);

        //return await _staticCacheManager.GetAsync(key, async () =>
        //{
        //    var query = from sp in _zoneRepository.Table
        //                orderby sp.Name
        //                where sp.CityId == cityId && !sp.Deleted
        //                select sp;
        //    var citys = await query.ToListAsync();

        //    if (languageId > 0)
        //        //we should sort states by localized names when they have the same display order
        //        citys = await citys.ToAsyncEnumerable()
        //            .OrderBy(c => c.Name)
        //            .ThenByAwait(async c => await _localizationService.GetLocalizedAsync(c, x => x.Name, languageId))
        //            .ToListAsync();

        //    return citys;
        //});

        return new List<Zone>();
    }

    public virtual async Task<Zone> GetZoneByCityIdAsync(int cityId)
    {
        var query = from z in _zoneRepository.Table
                    orderby z.Name
                    where z.CityId == cityId && !z.Deleted
                    select z;
        return await query.FirstOrDefaultAsync();
    }

    public async Task<IList<Zone>> GetZonesByCityIdAsync(int cityId)
    {
        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.AllZoneByCity, cityId);


        return await _staticCacheManager.GetAsync(key, async () =>
        {
            var query = from sp in _zoneRepository.Table
                        where sp.CityId == cityId && !sp.Deleted
                        orderby sp.Name
                        select sp;
            var z = await query.ToListAsync();
            return z;
        });
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    public virtual async Task<IList<Zone>> GetZonesByIdsAsync(int[] zoneIds, bool showHidden = false)
    {
        return await _zoneRepository.GetByIdsAsync(zoneIds, includeDeleted: false);
    }

    /// <summary>
    /// Inserts a Zone
    /// </summary>
    /// <param name="zone">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertZoneAsync(Zone zone)
    {
        await _zoneRepository.InsertAsync(zone);
    }

    /// <summary>
    /// Updates a Zone
    /// </summary>
    /// <param name="zone">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateZoneAsync(Zone zone)
    {
        await _zoneRepository.UpdateAsync(zone);
    }

    public virtual async Task<Zone> GetZoneByAddressAsync(Address address)
    {
        return await GetZoneByIdAsync(address?.ZoneId ?? 0);
    }

    #endregion
}
