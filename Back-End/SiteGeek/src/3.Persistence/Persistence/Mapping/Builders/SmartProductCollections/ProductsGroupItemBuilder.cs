using Domain.Entities.SmartProductCollections;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.SmartProductCollections;

/// <summary>
/// Represents a products group item entity builder
/// </summary>
public partial class ProductsGroupItemBuilder : EntityBuilder<ProductsGroupItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductsGroupItem.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductsGroupItem.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductsGroupItem.SourceType)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroupItem.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroupItem.SortMethod)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroupItem.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductsGroupItem.GroupId)).AsInt32().NotNullable();
    }

    #endregion
}
