using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product attribute entity builder
/// </summary>
public partial class ProductAttributeBuilder : EntityBuilder<ProductAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductAttribute.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductAttribute.Description)).AsString(int.MaxValue).NotNullable();
    }

    #endregion
}