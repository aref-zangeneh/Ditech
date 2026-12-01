namespace Application.ExportImport;

/// <summary>
/// Import manager interface
/// </summary>
public partial interface IImportManager
{
    /// <summary>
    /// Imports products from an XLSX file.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ImportProductsFromXlsxAsync(Stream stream);

    /// <summary>
    /// Imports phone numbers from an XLS/XLSX file.
    /// </summary>
    /// <param name="stream">Stream containing the XLS or XLSX file data</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of phone numbers.</returns>
    Task<List<string>> ImportPhonenumbersFromXlsxAsync(Stream stream);

    /// <summary>
    /// Updates product prices from an XLSX file.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of update results or error messages.</returns>
    Task<List<string>> UpdateProductsPriceFromXlsxAsync(Stream stream);

    /// <summary>
    /// Updates zone information from an XLSX file based on the provided city.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <param name="cityId">City identifier to associate updated zones with</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of update results or error messages.</returns>
    Task<List<string>> UpdateZonesFromXlsxAsync(Stream stream, int cityId);

    /// <summary>
    /// Imports newsletter subscribers from a TXT file.
    /// </summary>
    /// <param name="stream">Stream containing the TXT file data</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the number of imported subscribers.</returns>
    Task<int> ImportNewsletterSubscribersFromTxtAsync(Stream stream);

    /// <summary>
    /// Imports states from a TXT file.
    /// </summary>
    /// <param name="stream">Stream containing the TXT file data</param>
    /// <param name="writeLog">Indicates whether to log the import process</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the number of imported states.</returns>
    Task<int> ImportStatesFromTxtAsync(Stream stream, bool writeLog = true);

    /// <summary>
    /// Imports manufacturers from an XLSX file.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ImportManufacturersFromXlsxAsync(Stream stream);

    /// <summary>
    /// Imports categories from an XLSX file.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ImportCategoriesFromXlsxAsync(Stream stream);

    /// <summary>
    /// Imports festival items from an XLSX file and associates them with a specific festival.
    /// </summary>
    /// <param name="stream">Stream containing the XLSX file data</param>
    /// <param name="festivalId">Festival identifier to associate the imported items with</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ImportFestivalItemsFromXlsxAsync(Stream stream, int festivalId);
}
