using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Stores;
using Domain;
using Domain.Defaults;
using Domain.Entities.Common;
using Domain.Entities.Directory;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;

namespace Application.Directory;

/// <summary>
/// StateProvince service
/// </summary>
public partial class StateProvinceService : IStateProvinceService
{
    #region Fields

    private readonly IStaticCacheManager _staticCacheManager;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly IStoreContext _storeContext;
    private readonly IStoreMappingService _storeMappingService;
    private readonly ICityService _cityService;

    #endregion

    #region Ctor

    public StateProvinceService(
        IStaticCacheManager staticCacheManager,
        ILocalizationService localizationService,
        IRepository<StateProvince> stateProvinceRepository,
        IStoreContext storeContext,
        IStoreMappingService storeMappingService,
        ICityService cityService)
    {
        _staticCacheManager = staticCacheManager;
        _localizationService = localizationService;
        _stateProvinceRepository = stateProvinceRepository;
        _storeContext = storeContext;
        _storeMappingService = storeMappingService;
        _cityService = cityService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Deletes a stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteStateProvinceAsync(StateProvince stateProvince)
    {
        await _stateProvinceRepository.DeleteAsync(stateProvince);
    }

    /// <summary>
    /// Gets all countries
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    public virtual async Task<IList<StateProvince>> GetAllStateProvinceAsync(int languageId = 0, bool showHidden = false)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.CountriesAllCacheKey, languageId,
            showHidden, store);

        return await _staticCacheManager.GetAsync(key, async () =>
        {
            var countries = await _stateProvinceRepository.GetAllAsync(async query =>
            {
                if (!showHidden)
                    query = query.Where(c => c.Published);

                //apply store mapping constraints
                if (!showHidden)
                    query = await _storeMappingService.ApplyStoreMapping(query, store.Id);

                return query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name);
            });

            if (languageId > 0)
            {
                //we should sort countries by localized names when they have the same display order
                countries = await countries
                    .ToAsyncEnumerable()
                    .OrderBy(c => c.DisplayOrder)
                    .ThenByAwait(async c => await _localizationService.GetLocalizedAsync(c, x => x.Name, languageId))
                    .ToListAsync();
            }

            return countries;
        });
    }

    /// <summary>
    /// Gets all countries that allow billing
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    public virtual async Task<IList<StateProvince>> GetAllCountriesForBillingAsync(int languageId = 0, bool showHidden = false)
    {
        return (await GetAllStateProvinceAsync(languageId, showHidden)).Where(c => c.AllowsBilling).ToList();
    }

    /// <summary>
    /// Gets all countries that allow shipping
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    public virtual async Task<IList<StateProvince>> GetAllCountriesForShippingAsync(int languageId = 0, bool showHidden = false)
    {
        return (await GetAllStateProvinceAsync(languageId, showHidden)).Where(c => c.AllowsShipping).ToList();
    }

    /// <summary>
    /// Gets a stateProvince by address 
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    public virtual async Task<StateProvince> GetStateProvinceByAddressAsync(Address address)
    {
        if (address == null)
            return null;
        if (!address.StateProvinceId.HasValue || address.StateProvinceId == 0)
        {
            if (address.CityId.HasValue)
            {
                var cityId = await _cityService.GetCityByIdAsync(address.CityId.Value);
                return await GetStateProvinceByIdAsync(cityId.StateProvinceId);
            }
            else return null;
        }
        else return await GetStateProvinceByIdAsync(address?.StateProvinceId ?? 0);
    }

    /// <summary>
    /// Gets a stateProvince 
    /// </summary>
    /// <param name="stateProvinceId">StateProvince identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    public virtual async Task<StateProvince> GetStateProvinceByIdAsync(int stateProvinceId)
    {
        return await _stateProvinceRepository.GetByIdAsync(stateProvinceId, cache => default);
    }

    /// <summary>
    /// Get countries by identifiers
    /// </summary>
    /// <param name="stateProvinceIds">StateProvince identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    public virtual async Task<IList<StateProvince>> GetCountriesByIdsAsync(int[] stateProvinceIds)
    {
        return await _stateProvinceRepository.GetByIdsAsync(stateProvinceIds);
    }

    /// <summary>
    /// Gets a stateProvince by two letter ISO code
    /// </summary>
    /// <param name="threeLetterIsoCode">StateProvince two letter ISO code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    public virtual async Task<StateProvince> GetStateProvinceByTwoLetterIsoCodeAsync(string threeLetterIsoCode)
    {
        if (string.IsNullOrEmpty(threeLetterIsoCode))
            return null;

        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.CountriesByTwoLetterCodeCacheKey, threeLetterIsoCode);

        var query = from c in _stateProvinceRepository.Table
                    where c.ThreeLetterIsoCode == threeLetterIsoCode
                    select c;

        return await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());
    }

    /// <summary>
    /// Gets a stateProvince by three letter ISO code
    /// </summary>
    /// <param name="threeLetterIsoCode">StateProvince three letter ISO code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    public virtual async Task<StateProvince> GetStateProvinceByThreeLetterIsoCodeAsync(string threeLetterIsoCode)
    {
        if (string.IsNullOrEmpty(threeLetterIsoCode))
            return null;

        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.CountriesByThreeLetterCodeCacheKey, threeLetterIsoCode);

        var query = from c in _stateProvinceRepository.Table
                    where c.ThreeLetterIsoCode == threeLetterIsoCode
                    select c;

        return await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());
    }

    /// <summary>
    /// Inserts a stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertStateProvinceAsync(StateProvince stateProvince)
    {
        await _stateProvinceRepository.InsertAsync(stateProvince);
    }

    /// <summary>
    /// Updates the stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateStateProvinceAsync(StateProvince stateProvince)
    {
        await _stateProvinceRepository.UpdateAsync(stateProvince);
    }

    public virtual async Task<string> GetStateProvinceNameByIdAsync(int? stateProvinceId)
    {
        if (stateProvinceId == 0 || stateProvinceId == null)
            return "";

        var query = from sp in _stateProvinceRepository.Table
                    where sp.Id == stateProvinceId
                    select sp.Name.ToString();

        return query.ToString();
    }

    #endregion
}
