using Domain.Entities.Common;
using Domain.Entities.Directory;

namespace Application.Directory.Interfaces;

/// <summary>
/// StateProvince service interface
/// </summary>
public partial interface IStateProvinceService
{
    /// <summary>
    /// Deletes a stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteStateProvinceAsync(StateProvince stateProvince);

    /// <summary>
    /// Gets all countries
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    Task<IList<StateProvince>> GetAllStateProvinceAsync(int languageId = 0, bool showHidden = false);

    /// <summary>
    /// Gets all countries that allow billing
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    Task<IList<StateProvince>> GetAllCountriesForBillingAsync(int languageId = 0, bool showHidden = false);

    /// <summary>
    /// Gets all countries that allow shipping
    /// </summary>
    /// <param name="languageId">Language identifier. It's used to sort countries by localized names (if specified); pass 0 to skip it</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    Task<IList<StateProvince>> GetAllCountriesForShippingAsync(int languageId = 0, bool showHidden = false);

    /// <summary>
    /// Gets a stateProvince by address 
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    Task<StateProvince> GetStateProvinceByAddressAsync(Address address);

    /// <summary>
    /// Gets a stateProvince 
    /// </summary>
    /// <param name="stateProvinceId">StateProvince identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    Task<StateProvince> GetStateProvinceByIdAsync(int stateProvinceId);

    /// <summary>
    /// Get countries by identifiers
    /// </summary>
    /// <param name="stateProvinceIds">StateProvince identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the countries
    /// </returns>
    Task<IList<StateProvince>> GetCountriesByIdsAsync(int[] stateProvinceIds);

    /// <summary>
    /// Gets a stateProvince by two letter ISO code
    /// </summary>
    /// <param name="twoLetterIsoCode">StateProvince two letter ISO code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    Task<StateProvince> GetStateProvinceByTwoLetterIsoCodeAsync(string twoLetterIsoCode);

    /// <summary>
    /// Gets a stateProvince by three letter ISO code
    /// </summary>
    /// <param name="threeLetterIsoCode">StateProvince three letter ISO code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stateProvince
    /// </returns>
    Task<StateProvince> GetStateProvinceByThreeLetterIsoCodeAsync(string threeLetterIsoCode);

    /// <summary>
    /// Inserts a stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertStateProvinceAsync(StateProvince stateProvince);

    /// <summary>
    /// Updates the stateProvince
    /// </summary>
    /// <param name="stateProvince">StateProvince</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateStateProvinceAsync(StateProvince stateProvince);

    /// <summary>
    /// get province name as a string 
    /// </summary>
    /// <param name="stateProvinceId">StateProvince Identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<string> GetStateProvinceNameByIdAsync(int? stateProvinceId);
}