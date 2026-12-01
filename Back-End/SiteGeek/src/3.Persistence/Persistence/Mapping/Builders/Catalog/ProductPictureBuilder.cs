using Domain.Entities.Catalog;
using Domain.Entities.Media;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product picture entity builder
/// </summary>
public partial class ProductPictureBuilder : EntityBuilder<ProductPicture>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductPicture.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductPicture.PictureId)).AsInt32().NotNullable().ForeignKey<Picture>()
            .WithColumn(nameof(ProductPicture.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}