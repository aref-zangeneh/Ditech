using Domain.Entities.Seo;
using Domain.Primitives;
using SharedKernel;
using System.Linq.Expressions;

namespace Application.Seo;

/// <summary>
/// Provides methods for managing SEO-friendly URL records and redirects.
/// </summary>
public partial interface IUrlRecordService
{
    /// <summary>
    /// Deletes a list of URL records.
    /// </summary>
    /// <param name="urlRecords">A list of URL records to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteUrlRecordsAsync(IList<UrlRecord> urlRecords);

    /// <summary>
    /// Deletes a URL redirect record.
    /// </summary>
    /// <param name="urlRecord">The URL redirect to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteUrlRedirectAsync(UrlRedirect urlRecord);

    /// <summary>
    /// Determines whether any URL redirects match the given condition.
    /// </summary>
    /// <param name="expression">A predicate to filter URL redirects.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if any match is found.</returns>
    Task<bool> AnyUrlRedirectAsync(Expression<Func<UrlRedirect, bool>> expression);

    /// <summary>
    /// Retrieves URL records by their identifiers.
    /// </summary>
    /// <param name="urlRecordIds">An array of URL record identifiers.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matched URL records.</returns>
    Task<IList<UrlRecord>> GetUrlRecordsByIdsAsync(int[] urlRecordIds);

    /// <summary>
    /// Inserts a new URL record.
    /// </summary>
    /// <param name="urlRecord">The URL record to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertUrlRecordAsync(UrlRecord urlRecord);

    /// <summary>
    /// Inserts a new URL redirect.
    /// </summary>
    /// <param name="urlRedirect">The URL redirect to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertUrlRedirectAsync(UrlRedirect urlRedirect);

    /// <summary>
    /// Retrieves a URL record by its slug.
    /// </summary>
    /// <param name="slug">The slug of the URL record.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the URL record.</returns>
    Task<UrlRecord> GetBySlugAsync(string slug);

    /// <summary>
    /// Retrieves all URL redirect records.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all URL redirects.</returns>
    Task<IList<UrlRedirect>> GetAllUrlRedirectsAsync();

    /// <summary>
    /// Retrieves all URL records with optional filters and paging.
    /// </summary>
    /// <param name="slug">Slug to filter by (optional).</param>
    /// <param name="languageId">Language ID to filter by; null for any language.</param>
    /// <param name="isActive">Whether to filter by active status.</param>
    /// <param name="pageIndex">The page index.</param>
    /// <param name="pageSize">The number of records per page.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the paged list of URL records.</returns>
    Task<IPagedList<UrlRecord>> GetAllUrlRecordsAsync(string slug = "", int? languageId = null, bool? isActive = null, int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets the active slug for a specified entity and language.
    /// </summary>
    /// <param name="entityId">The entity identifier.</param>
    /// <param name="entityName">The name of the entity.</param>
    /// <param name="languageId">The language identifier.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the active slug.</returns>
    Task<string> GetActiveSlugAsync(int entityId, string entityName, int languageId);

    /// <summary>
    /// Saves the slug for the specified entity.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="entity">The entity instance.</param>
    /// <param name="slug">The slug to save.</param>
    /// <param name="languageId">The language identifier.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SaveSlugAsync<T>(T entity, string slug, int languageId) where T : BaseEntity, ISlugSupported;

    /// <summary>
    /// Retrieves a URL redirect by its identifier.
    /// </summary>
    /// <param name="urlRedirectId">The redirect identifier.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the URL redirect.</returns>
    Task<UrlRedirect> GetUrlRedirectByIdAsync(int urlRedirectId);

    /// <summary>
    /// Gets the SEO-friendly name (slug) for a specified entity.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="entity">The entity instance.</param>
    /// <param name="languageId">Language ID; null to use default language.</param>
    /// <param name="returnDefaultValue">Whether to return the default slug if not found.</param>
    /// <param name="ensureTwoPublishedLanguages">Ensure there are at least two published languages.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the slug.</returns>
    Task<string> GetSeNameAsync<T>(T entity, int? languageId = null, bool returnDefaultValue = true, bool ensureTwoPublishedLanguages = true) where T : BaseEntity, ISlugSupported;

    /// <summary>
    /// Gets the SEO-friendly name (slug) for a specified entity.
    /// </summary>
    /// <param name="entityId">The entity identifier.</param>
    /// <param name="entityName">The name of the entity.</param>
    /// <param name="languageId">The language identifier.</param>
    /// <param name="returnDefaultValue">Whether to return the default slug if not found.</param>
    /// <param name="ensureTwoPublishedLanguages">Ensure there are at least two published languages.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the slug.</returns>
    Task<string> GetSeNameAsync(int entityId, string entityName, int? languageId = null, bool returnDefaultValue = true, bool ensureTwoPublishedLanguages = true);

    /// <summary>
    /// Generates a slug from a given string.
    /// </summary>
    /// <param name="name">The base name.</param>
    /// <param name="convertNonWesternChars">Convert non-Western characters to Western equivalents.</param>
    /// <param name="allowUnicodeCharsInUrls">Allow Unicode characters in the URL.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the generated slug.</returns>
    Task<string> GetSeNameAsync(string name, bool convertNonWesternChars, bool allowUnicodeCharsInUrls);

    /// <summary>
    /// Validates and optionally generates a slug for an entity.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="entity">The entity instance.</param>
    /// <param name="seName">The SEO name to validate.</param>
    /// <param name="name">The friendly name to use as fallback.</param>
    /// <param name="ensureNotEmpty">Whether the slug must be non-empty.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the valid slug.</returns>
    Task<string> ValidateSeNameAsync<T>(T entity, string seName, string name, bool ensureNotEmpty) where T : BaseEntity, ISlugSupported;

    /// <summary>
    /// Validates and optionally generates a slug for an entity.
    /// </summary>
    /// <param name="entityId">The entity identifier.</param>
    /// <param name="entityName">The name of the entity.</param>
    /// <param name="seName">The SEO name to validate.</param>
    /// <param name="name">The friendly name to use as fallback.</param>
    /// <param name="ensureNotEmpty">Whether the slug must be non-empty.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the valid slug.</returns>
    Task<string> ValidateSeNameAsync(int entityId, string entityName, string seName, string name, bool ensureNotEmpty);

    /// <summary>
    /// Updates an existing URL redirect.
    /// </summary>
    /// <param name="uRLRedirect">The URL redirect to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateUrlRedirectAsync(UrlRedirect uRLRedirect);

    /// <summary>
    /// Retrieves a list of URL redirects by their identifiers.
    /// </summary>
    /// <param name="urlRedirectIds">An array of URL redirect identifiers.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of URL redirects.</returns>
    Task<IList<UrlRedirect>> GetUrlRedirectByIdsAsync(int[] urlRedirectIds);

    /// <summary>
    /// Inserts a new URL redirect.
    /// </summary>
    /// <param name="uRLRedirect">The URL redirect to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertUrlRedirect(UrlRedirect uRLRedirect);
}
