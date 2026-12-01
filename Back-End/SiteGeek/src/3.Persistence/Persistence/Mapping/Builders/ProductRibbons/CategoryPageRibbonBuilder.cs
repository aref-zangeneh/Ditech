using Domain.Entities.ProductRibbons;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.ProductRibbons;

/// <summary>
/// Represents a category page ribbon entity builder
/// </summary>
public partial class CategoryPageRibbonBuilder : EntityBuilder<CategoryPageRibbon>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CategoryPageRibbon.ProductRibbonId)).AsInt32().NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.PictureId)).AsInt32().Nullable()
            .WithColumn(nameof(CategoryPageRibbon.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.Text)).AsString(1000).NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.Position)).AsString(200).NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.TextStyle)).AsString(1000).NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.ImageStyle)).AsString(1000).NotNullable()
            .WithColumn(nameof(CategoryPageRibbon.ContainerStyle)).AsString(1000).NotNullable();
    }

    #endregion
}