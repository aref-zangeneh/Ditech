using Domain.Entities.SmartProductCollections;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.SmartProductCollections;

/// <summary>
/// Represents a products group entity builder
/// </summary>
public partial class ProductsGroupBuilder : EntityBuilder<ProductsGroup>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductsGroup.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductsGroup.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductsGroup.WidgetZone)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductsGroup.Store)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroup.NumberOfProductsPerItem)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroup.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}