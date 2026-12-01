using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a related product entity builder
/// </summary>
public partial class RelatedProductBuilder : EntityBuilder<RelatedProduct>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RelatedProduct.ProductId1)).AsInt32().NotNullable()
            .WithColumn(nameof(RelatedProduct.ProductId2)).AsInt32().NotNullable()
            .WithColumn(nameof(RelatedProduct.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}