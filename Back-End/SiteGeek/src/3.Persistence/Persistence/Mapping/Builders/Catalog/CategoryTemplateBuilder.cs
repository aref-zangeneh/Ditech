using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a category template entity builder
/// </summary>
public class CategoryTemplateBuilder : EntityBuilder<CategoryTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CategoryTemplate.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CategoryTemplate.ViewPath)).AsString(400).NotNullable()
            .WithColumn(nameof(CategoryTemplate.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}