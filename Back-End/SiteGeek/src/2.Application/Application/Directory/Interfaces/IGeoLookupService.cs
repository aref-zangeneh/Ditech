namespace Application.Directory.Interfaces;

/// <summary>
/// GEO lookup service
/// </summary>
public partial interface IGeoLookupService
{
    /// <summary>
    /// Get stateProvince ISO code
    /// </summary>
    /// <param name="ipAddress">IP address</param>
    /// <returns>StateProvince name</returns>
    string LookupStateProvinceIsoCode(string ipAddress);

    /// <summary>
    /// Get stateProvince name
    /// </summary>
    /// <param name="ipAddress">IP address</param>
    /// <returns>StateProvince name</returns>
    string LookupStateProvinceName(string ipAddress);
}