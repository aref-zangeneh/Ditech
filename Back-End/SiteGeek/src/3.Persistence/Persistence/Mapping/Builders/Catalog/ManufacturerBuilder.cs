using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a manufacturer entity builder
/// </summary>
public class ManufacturerBuilder : EntityBuilder<Manufacturer>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Manufacturer.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Manufacturer.Description)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Manufacturer.ManufacturerTemplateId)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.ShortcutId)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.SliderId)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.MetaKeywords)).AsString(400).Nullable()
            .WithColumn(nameof(Manufacturer.MetaDescription)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Manufacturer.MetaTitle)).AsString(400).Nullable()
            .WithColumn(nameof(Manufacturer.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.LandingPictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.PageSize)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.AllowCustomersToSelectPageSize)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.PageSizeOptions)).AsString(200).Nullable()
            .WithColumn(nameof(Manufacturer.SubjectToAcl)).AsBoolean().NotNullable()
            //.WithColumn(nameof(Manufacturer.LimitedToStores)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.PriceRangeFiltering)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.PriceFrom)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Manufacturer.PriceTo)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Manufacturer.ManuallyPriceRange)).AsBoolean().NotNullable()
            .WithColumn(nameof(Manufacturer.CustomerClubPoint)).AsInt32().NotNullable()
            .WithColumn(nameof(Manufacturer.ColorSet)).AsString(20).NotNullable(); // e.g. "#FF5733"
    }

    #endregion
}
