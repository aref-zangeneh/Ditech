using Domain.Entities.Slider;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Sliders;

/// <summary>
/// Represents a slide entity builder
/// </summary>
public partial class SlideBuilder : EntityBuilder<Slide>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Slide.SystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(Slide.Url)).AsString(1000).NotNullable()
            .WithColumn(nameof(Slide.Alt)).AsString(400).NotNullable()
            .WithColumn(nameof(Slide.Visible)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slide.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Slide.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Slide.MobilePictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Slide.Content)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Slide.SlideType)).AsInt32().NotNullable()
            .WithColumn(nameof(Slide.SliderId)).AsInt32().NotNullable();
    }

    #endregion
}