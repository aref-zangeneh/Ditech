using Domain.Entities.Common;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using SharedKernel;

namespace Application.Directory.Interfaces;

/// <summary>
/// State province service interface
/// </summary>
public partial interface ICityService
{
    /// <summary>
    /// Deletes a City
    /// </summary>
    /// <param name="city">The City</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteCityAsync(City city);

    /// <summary>
    /// Gets a City
    /// </summary>
    /// <param name="cityId">The City identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the City
    /// </returns>
    Task<City> GetCityByIdAsync(int cityId);

    /// <summary>
    /// Gets a City by abbreviation
    /// </summary>
    /// <param name="abbreviation">The City abbreviation</param>
    /// <param name="stateProvinceId">StateProvince identifier; pass null to load the state regardless of a stateProvince</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the City
    /// </returns>
    /// TODO: Implement this method if required
    //Task<City> GetCityByAbbreviationAsync(string abbreviation, int? stateProvinceId = null);

    /// <summary>
    /// Gets a City by address 
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    Task<City> GetCityByAddressAsync(Address address);

    /// <summary>
    /// Inserts a discount-city mapping record
    /// </summary>
    /// <param name="discountCityMapping">Discount-city mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertDiscountCityMappingAsync(DiscountCityMapping discountCityMapping);

    /// <summary>
    /// Gets discount-city mapping records for a discount 
    /// </summary>
    /// <param name="discountId">Discount id</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<List<DiscountCityMapping>> GetDiscountCityMappingsByDiscountIdAsync(int discountId);

    /// <summary>
    /// Gets discount-city mapping records for a city 
    /// </summary>
    /// <param name="cityId">City id</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<List<DiscountCityMapping>> GetDiscountCityMappingsByCityIdAsync(int cityId);

    /// <summary>
    /// Deletes a discount-city mapping record
    /// </summary>
    /// <param name="discountCityMapping">Discount-city mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteDiscountCityMappingAsync(DiscountCityMapping discountCityMapping);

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
    Task<IList<City>> GetCitysByStateProvinceIdAsync(int stateProvinceId, int languageId = 0, bool showHidden = false);

    /// <summary>
    /// Get a value indicating whether discount is applied to city
    /// </summary>
    /// <param name="categoryId">City identifier</param>
    /// <param name="discountId">Discount identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    Task<DiscountCityMapping> GetDiscountAppliedToCityAsync(int cityId, int discountId);

    /// <summary>
    /// Gets all states/provinces
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the states
    /// </returns>
    Task<IList<City>> GetCitiesAsync(bool showHidden = false);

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
    Task<IPagedList<City>> GetCitiesByAppliedDiscountAsync(int? discountId = null,
         int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets cities by ids
    /// </summary>
    /// <param name="cityIds">City ids</param>
    /// <param name="showHidden">Whther to show hidden records</param>
    /// <returns></returns>
    /// TODO: Implement this method if required
    //Task<IList<City>> GetCitiesByIdsAsync(int[] cityIds, bool showHidden = false);

    /// <summary>
    /// Inserts a City
    /// </summary>
    /// <param name="city">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertCityAsync(City city);

    /// <summary>
    /// Updates a City
    /// </summary>
    /// <param name="city">State/province</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateCityAsync(City city);

    /// <summary>
    /// Gets cities by ids
    /// </summary>
    /// <param name="cityIds"></param>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    Task<IList<City>> GetCitiesByIdsAsync(int[] cityIds, bool showHidden = false);
}