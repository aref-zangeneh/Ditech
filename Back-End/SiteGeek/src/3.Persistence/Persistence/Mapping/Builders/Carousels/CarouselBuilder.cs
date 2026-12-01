using Domain.Entities.JCarousel;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.JCarousel;

/// <summary>
/// Represents a carousel entity builder
/// </summary>
public partial class CarouselBuilder : EntityBuilder<Carousel>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Carousel.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Carousel.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(Carousel.DataSourceType)).AsString(200).NotNullable()
            .WithColumn(nameof(Carousel.DataSourceEntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(Carousel.CarouselType)).AsInt32().NotNullable()
            .WithColumn(nameof(Carousel.JCarouselEntitySettings)).AsCustom("NVARCHAR(MAX)").NotNullable();
    }

    #endregion
}