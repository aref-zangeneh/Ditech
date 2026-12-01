using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a cross sell product entity builder
/// </summary>
public partial class CrossSellProductBuilder : EntityBuilder<CrossSellProduct>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CrossSellProduct.ProductId1)).AsInt32().NotNullable()
            .WithColumn(nameof(CrossSellProduct.ProductId2)).AsInt32().NotNullable();
    }

    #endregion
}