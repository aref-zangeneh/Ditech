using Domain.Entities.SmartSEO;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.SmartSEO;

/// <summary>
/// Represents an SEO template entity builder
/// </summary>
public partial class SEOTemplateBuilder : EntityBuilder<SEOTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SEOTemplate.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(SEOTemplate.CategoryTitleSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.CategoryDescriptionSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.AppendProductsToKeywordsForCategories)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.PrefixProductKeywordsForCategoriesWithManufacturerName)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.CategoryKeywordsSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.CategoryKeywordsSEOTemplateRegex)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ProductTitleSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ProductDescriptionSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ProductKeywordsSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ProductKeywrodsSEOTemplateRegex)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ManufacturerTitleSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ManufacturerDescriptionSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.AppendProductsToKeywordsForManufacturers)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.PrefixProductKeywordsForManufacturersWithManufacturerName)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.ManufacturerKeywordsSEOTemplate)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.ManufacturerKeywordsSEOTemplateRegex)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SEOTemplate.Global)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.CombineWithGlobalTemplate)).AsBoolean().NotNullable()
            .WithColumn(nameof(SEOTemplate.Priority)).AsInt32().NotNullable();
    }

    #endregion
}
