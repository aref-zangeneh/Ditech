using Domain.Entities.Mapping;
using Domain.Entities.Mapping.Enums;
using Domain.Entities.SmartSEO;

namespace Application.SmartSeo;

/// <summary>
/// SEO template service interface
/// </summary>
public interface ISEOTemplateService
{
    /// <summary>
    /// Gets an SEO template by its identifier.
    /// </summary>
    /// <param name="seoTemplateId">SEO template identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the SEO template
    /// </returns>
    Task<SEOTemplate> GetSEOTemplateByIdAsync(int seoTemplateId);

    /// <summary>
    /// Gets all SEO templates.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of all SEO templates
    /// </returns>
    Task<IList<SEOTemplate>> GetAllSEOTempaltesAsync();

    /// <summary>
    /// Inserts a new SEO template.
    /// </summary>
    /// <param name="seoTemplate">The SEO template to insert</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task InsertSEOTemplateAsync(SEOTemplate seoTemplate);

    /// <summary>
    /// Deletes an existing SEO template.
    /// </summary>
    /// <param name="seoTemplate">The SEO template to delete</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task DeleteSEOTemplateAsync(SEOTemplate seoTemplate);

    /// <summary>
    /// Updates an existing SEO template.
    /// </summary>
    /// <param name="seoTemplate">The SEO template to update</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task UpdateSEOTemplateAsync(SEOTemplate seoTemplate);

    /// <summary>
    /// Gets the SEO template for a specific category.
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the SEO template for the category
    /// </returns>
    Task<SEOTemplate> GetSEOTemplateForCategoryAsync(int categoryId);

    /// <summary>
    /// Gets the SEO template for a specific manufacturer.
    /// </summary>
    /// <param name="manufacturerId">Manufacturer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the SEO template for the manufacturer
    /// </returns>
    Task<SEOTemplate> GetSEOTemplateForManufacturerAsync(int manufacturerId);

    /// <summary>
    /// Gets the SEO template for a specific product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the SEO template for the product
    /// </returns>
    Task<SEOTemplate> GetSEOTemplateForProductsAsync(int productId);

    /// <summary>
    /// Gets entity mappings for a specific SEO template.
    /// </summary>
    /// <param name="templateId">SEO template identifier</param>
    /// <param name="mappingType">The mapping type</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of entity mappings for the template
    /// </returns>
    Task<List<EntityMapping>> GetEntityMappingsByTemplateIdAsync(int templateId, MappingType mappingType);

    /// <summary>
    /// Deletes an entity mapping from an SEO template.
    /// </summary>
    /// <param name="entityMapping">The entity mapping to delete</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task DeleteSEOTemplateEntityMappingAsync(EntityMapping entityMapping);

    /// <summary>
    /// Sets the metadata value using default and SmartSEO values.
    /// </summary>
    /// <param name="defaultMetaData">The default metadata value</param>
    /// <param name="smartSEOMetaData">The SmartSEO metadata value</param>
    /// <param name="dontOverrideMetaData">Indicates whether to prevent overriding existing metadata</param>
    /// <returns>
    /// The final metadata value after applying the rules
    /// </returns>
    string SetMetaData(string defaultMetaData, string smartSEOMetaData, bool dontOverrideMetaData);
}