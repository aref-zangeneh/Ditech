using SharedKernel.Configuration;

namespace SharedKernel.Settings.SmartSEO;

/// <summary>
/// Represents the default settings for a Smart SEO template, including
/// dynamic metadata definitions and keyword customization options for categories,
/// products, and manufacturers
/// </summary>
public class SmartSEOTemplateSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the template is active and should be used
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the template is considered a global fallback
    /// </summary>
    public bool Global { get; set; }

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
    /// Gets or sets the regex pattern used to further customize category keywords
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
    /// Gets or sets the regex pattern used to further customize product keywords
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
    /// Gets or sets a value indicating whether product keywords in manufacturers should be prefixed with the manufacturer name
    /// </summary>
    public bool PrefixProductKeywordsForManufacturersWithManufacturerName { get; set; }

    /// <summary>
    /// Gets or sets the SEO keywords template for manufacturers
    /// </summary>
    public string ManufacturerKeywordsSEOTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the regex pattern used to further customize manufacturer keywords
    /// </summary>
    public string ManufacturerKeywordsSEOTemplateRegex { get; set; } = string.Empty;
}
