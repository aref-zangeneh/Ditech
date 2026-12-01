using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Domain.Defaults;
using Domain.Entities.Common;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;

namespace Application.Directory;

/// <summary>
/// State province service
/// </summary>
public partial class CityService : ICityService
{
    #region Fields

    private readonly IStaticCacheManager _staticCacheManager;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<City> _cityRepository;
    private readonly IRepository<DiscountCityMapping> _discountCityMappingRepository;

    #endregion

    #region Ctor

    public CityService(IStaticCacheManager staticCacheManager,
        ILocalizationService localizationService,
        IRepository<City> cityRepository,
        IRepository<DiscountCityMapping> discountCityMappingRepository)
    {
        _staticCacheManager = staticCacheManager;
        _localizationService = localizationService;
        _cityRepository = cityRepository;
        _discountCityMappingRepository = discountCityMappingRepository;
    }

    #endregion

    #region Methods
    /// <summary>
    /// Deletes a City
    /// </summary>
    /// <param name="city">The City</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCityAsync(City city)
    {
        await _cityRepository.DeleteAsync(city);
    }

    /// <summary>
    /// Gets a City
    /// </summary>
    /// <param name="cityId">The City identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the City
    /// </returns>
    public virtual async Task<City> GetCityByIdAsync(int cityId)
    {
        return await _cityRepository.GetByIdAsync(cityId, cache => default);
    }

    public virtual async Task<City> GetCityByAddressAsync(Address address)
    {
        return await GetCityByIdAsync(address?.CityId ?? 0);
    }

    /// <summary>
    /// Gets a City collection by stateProvince identifier
    /// </summary>
    /// <param name="stateProvinceId">StateProvince identifier</param>
    /// <param name="languageId">Language identifier. It's used to sort states by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the states
    /// </returns>
    public virtual async Task<IList<City>> GetCitysByStateProvinceIdAsync(int stateProvinceId, int languageId = 0, bool showHidden = false)
    {
        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.CitiesByStateProvinceCacheKey, stateProvinceId, languageId, showHidden);

        return await _staticCacheManager.GetAsync(key, async () =>
        {
            var query = from sp in _cityRepository.Table
                        orderby sp.DisplayOrder, sp.Name
                        where sp.StateProvinceId == stateProvinceId &&
                        (showHidden || sp.Published)
                        select sp;
            var citys = await query.ToListAsync();

            if (languageId > 0)
                //we should sort states by localized names when they have the same display order
                citys = await citys.ToAsyncEnumerable()
                    .OrderBy(c => c.DisplayOrder)
                    .ThenByAwait(async c => await _localizationService.GetLocalizedAsync(c, x => x.Name, languageId))
                    .ToListAsync();

            return citys;
        });
    }

    /// <summary>
    /// Get cities for which a discount is applied
    /// </summary>
    /// <param name="discountId">Discount identifier; pass null to load all records</param>
    /// <param name="showHidden">A value indicating whether to load deleted cities</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of cities
    /// </returns>
    public virtual async Task<IPagedList<City>> GetCitiesByAppliedDiscountAsync(int? discountId = null,
         int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var cities = _cityRepository.Table;

        if (discountId.HasValue)
            cities = from city in cities
                     join dcm in _discountCityMappingRepository.Table on city.Id equals dcm.EntityId
                     where dcm.DiscountId == discountId.Value
                     select city;

        cities = cities.OrderBy(city => city.DisplayOrder).ThenBy(city => city.Id);

        return await cities.ToPagedListAsync(pageIndex, pageSize);
    }

    /// <summary>
    /// Get a value indicating whether discount is applied to city
    /// </summary>
    /// <param name="cityId">City identifier</param>
    /// <param name="discountId">Discount identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<DiscountCityMapping> GetDiscountAppliedToCityAsync(int cityId, int discountId)
    {
        return await _discountCityMappingRepository.Table
            .FirstOrDefaultAsync(dcm => dcm.EntityId == cityId && dcm.DiscountId == discountId);
    }

    /// <summary>
    /// Deletes a discount-city mapping record
    /// </summary>
    /// <param name="discountCityMapping">Discount-city mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteDiscountCityMappingAsync(DiscountCityMapping discountCityMapping)
    {
        await _discountCityMappingRepository.DeleteAsync(discountCityMapping);
    }

    /// <summary>
    /// Inserts a discount-city mapping record
    /// </summary>
    /// <param name="discountCityMapping">Discount-city mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertDiscountCityMappingAsync(DiscountCityMapping discountCityMapping)
    {
        await _discountCityMappingRepository.InsertAsync(discountCityMapping);
    }

    /// <summary>
    /// Gets discount-city mapping records for a discount 
    /// </summary>
    /// <param name="discountId">Discount id</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task<List<DiscountCityMapping>> GetDiscountCityMappingsByDiscountIdAsync(int discountId)
    {
        var query = from dcm in _discountCityMappingRepository.Table
                    where dcm.DiscountId == discountId
                    select dcm;
        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets discount-city mapping records for a city 
    /// </summary>
    /// <param name="cityId">City id</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task<List<DiscountCityMapping>> GetDiscountCityMappingsByCityIdAsync(int cityId)
    {
        var query = from dcm in _discountCityMappingRepository.Table
                    where dcm.EntityId == cityId
                    select dcm;
        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets all states/provinces
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the states
    /// </returns>
    public virtual async Task<IList<City>> GetCitiesAsync(bool showHidden = false)
    {
        var query = from sp in _cityRepository.Table
                    orderby sp.StateProvinceId, sp.DisplayOrder, sp.Name
                    where showHidden || sp.Published
                    select sp;


        var citys = await _staticCacheManager.GetAsync(_staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDirectoryDefaults.CitiesAllCacheKey, showHidden), async () => await query.ToListAsync());

        return citys;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    public virtual async Task<IList<City>> GetCitiesByIdsAsync(int[] cityIds, bool showHidden = false)
    {
        return await _cityRepository.GetByIdsAsync(cityIds, includeDeleted: false);
    }

    /// <summary>
    /// Inserts a City
    /// </summary>
    /// <param name="city">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCityAsync(City city)
    {
        await _cityRepository.InsertAsync(city);
    }

    /// <summary>
    /// Updates a City
    /// </summary>
    /// <param name="city">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateCityAsync(City city)
    {
        await _cityRepository.UpdateAsync(city);
    }

    #endregion
}
