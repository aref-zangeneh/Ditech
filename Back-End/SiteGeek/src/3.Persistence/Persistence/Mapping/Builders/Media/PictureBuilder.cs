using Domain.Entities.Media;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Media;

/// <summary>
/// Represents a picture entity builder
/// </summary>
public partial class PictureBuilder : EntityBuilder<Picture>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Picture.MimeType)).AsString(40).NotNullable()
            .WithColumn(nameof(Picture.SeoFilename)).AsString(300).Nullable()
            .WithColumn(nameof(Picture.AltAttribute)).AsString(300).Nullable()
            .WithColumn(nameof(Picture.TitleAttribute)).AsString(300).Nullable()
            .WithColumn(nameof(Picture.IsNew)).AsBoolean().NotNullable()
            .WithColumn(nameof(Picture.VirtualPath)).AsString(1000).Nullable();
    }

    #endregion
}
