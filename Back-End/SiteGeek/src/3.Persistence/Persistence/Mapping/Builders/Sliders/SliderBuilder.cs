using Domain.Entities.Slider;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Sliders;

/// <summary>
/// Represents a slider entity builder
/// </summary>
public partial class SliderBuilder : EntityBuilder<Slider>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Slider.SystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(Slider.PreLoadFirstSlide)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slider.Autoplay)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slider.AutoplaySpeed)).AsInt32().NotNullable()
            .WithColumn(nameof(Slider.Speed)).AsInt32().NotNullable()
            .WithColumn(nameof(Slider.Fade)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slider.Dots)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slider.Arrows)).AsBoolean().NotNullable()
            .WithColumn(nameof(Slider.MobileBreakpoint)).AsInt32().NotNullable()
            .WithColumn(nameof(Slider.CustomClass)).AsString(400).NotNullable()
            .WithColumn(nameof(Slider.LanguageId)).AsInt32().NotNullable()
            .WithColumn(nameof(Slider.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}
