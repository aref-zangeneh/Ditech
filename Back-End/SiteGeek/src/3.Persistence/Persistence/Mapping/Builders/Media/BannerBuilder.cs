using Domain.Entities.Media;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Media;

/// <summary>
/// Represents a banner entity builder
/// </summary>
public partial class BannerBuilder : EntityBuilder<Banner>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Banner.BannerTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(Banner.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Banner.Text)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Banner.Link)).AsString(1000).NotNullable()
            .WithColumn(nameof(Banner.AltText)).AsString(400).NotNullable()
            .WithColumn(nameof(Banner.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(Banner.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Banner.Deleted)).AsBoolean().NotNullable();
    }

    #endregion
}
