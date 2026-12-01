using Domain.Entities.SaleOfTheDay;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.SaleOfTheDay;

/// <summary>
/// Represents a Sale of the Day offer entity builder
/// </summary>
public partial class SaleOfTheDayOfferBuilder : EntityBuilder<SaleOfTheDayOffer>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SaleOfTheDayOffer.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(SaleOfTheDayOffer.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(SaleOfTheDayOffer.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}