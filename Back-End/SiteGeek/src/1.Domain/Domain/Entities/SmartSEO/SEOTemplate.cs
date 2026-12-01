using Domain.Primitives;

namespace Domain.Entities.SmartSEO;

/// <summary>
/// Represents an SEO template used for generating dynamic metadata for categories,
/// products, and manufacturers with optional regex and keyword customization
/// </summary>
public class SEOTemplate : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the name of the SEO template
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO title template for categories
    /// </summary>
    public string CategoryTitleSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO description template for categories
    /// </summary>
    public string CategoryDescriptionSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether product names should be appended to category keywords
    /// </summary>
    public bool AppendProductsToKeywordsForCategories { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether product keywords in categories should be prefixed with the manufacturer name
    /// </summary>
    public bool PrefixProductKeywordsForCategoriesWithManufacturerName { get; set; }

    /// <summary>
    /// Gets or sets the SEO keywords template for categories
    /// </summary>
    public string CategoryKeywordsSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the regex pattern used for customizing category keywords
    /// </summary>
    public string CategoryKeywordsSEOTemplateRegex { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO title template for products
    /// </summary>
    public string ProductTitleSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO description template for products
    /// </summary>
    public string ProductDescriptionSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO keywords template for products
    /// </summary>
    public string ProductKeywordsSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the regex pattern used for customizing product keywords
    /// </summary>
    public string ProductKeywrodsSEOTemplateRegex { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO title template for manufacturers
    /// </summary>
    public string ManufacturerTitleSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SEO description template for manufacturers
    /// </summary>
    public string ManufacturerDescriptionSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether product names should be appended to manufacturer keywords
    /// </summary>
    public bool AppendProductsToKeywordsForManufacturers { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether product keywords for manufacturers should be prefixed with the manufacturer name
    /// </summary>
    public bool PrefixProductKeywordsForManufacturersWithManufacturerName { get; set; }

    /// <summary>
    /// Gets or sets the SEO keywords template for manufacturers
    /// </summary>
    public string ManufacturerKeywordsSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the regex pattern used for customizing manufacturer keywords
    /// </summary>
    public string ManufacturerKeywordsSEOTemplateRegex { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this template should be treated as a global fallback
    /// </summary>
    public bool Global { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this SEO template is active and in use
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this template should be combined with the global template
    /// </summary>
    public bool CombineWithGlobalTemplate { get; set; }

    /// <summary>
    /// Gets or sets the priority of the template when multiple templates are applicable
    /// </summary>
    public int Priority { get; set; }
}
