using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product template entity builder
/// </summary>
public partial class ProductTemplateBuilder : EntityBuilder<ProductTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductTemplate.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductTemplate.ViewPath)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductTemplate.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductTemplate.IgnoredProductTypes)).AsString(1000).NotNullable();
    }

    #endregion
}