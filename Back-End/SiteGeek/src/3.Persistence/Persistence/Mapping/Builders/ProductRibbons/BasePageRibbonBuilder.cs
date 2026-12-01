using Domain.Entities.ProductRibbons;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.ProductRibbons;

/// <summary>
/// Represents a base page ribbon entity builder
/// </summary>
public partial class BasePageRibbonBuilder : EntityBuilder<BasePageRibbon>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(BasePageRibbon.ProductRibbonId)).AsInt32().NotNullable()
            .WithColumn(nameof(BasePageRibbon.PictureId)).AsInt32().Nullable()
            .WithColumn(nameof(BasePageRibbon.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(BasePageRibbon.Text)).AsString(1000).NotNullable()
            .WithColumn(nameof(BasePageRibbon.Position)).AsString(200).NotNullable()
            .WithColumn(nameof(BasePageRibbon.TextStyle)).AsString(1000).NotNullable()
            .WithColumn(nameof(BasePageRibbon.ImageStyle)).AsString(1000).NotNullable()
            .WithColumn(nameof(BasePageRibbon.ContainerStyle)).AsString(1000).NotNullable();
    }

    #endregion
}