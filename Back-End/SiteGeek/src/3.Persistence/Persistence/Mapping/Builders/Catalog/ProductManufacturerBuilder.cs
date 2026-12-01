using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product manufacturer entity builder
/// </summary>
public partial class ProductManufacturerBuilder : EntityBuilder<ProductManufacturer>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductManufacturer.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductManufacturer.ManufacturerId)).AsInt32().NotNullable().ForeignKey<Manufacturer>()
            .WithColumn(nameof(ProductManufacturer.IsFeaturedProduct)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductManufacturer.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}