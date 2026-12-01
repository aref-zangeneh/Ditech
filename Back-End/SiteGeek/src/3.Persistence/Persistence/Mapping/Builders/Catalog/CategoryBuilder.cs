using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a category entity builder
/// </summary>
public partial class CategoryBuilder : EntityBuilder<Category>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Category.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Category.Description)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Category.CategoryTemplateId)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.MetaKeywords)).AsString(400).Nullable()
            .WithColumn(nameof(Category.MetaDescription)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Category.MetaTitle)).AsString(400).Nullable()
            .WithColumn(nameof(Category.ParentCategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.PageSize)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.AllowCustomersToSelectPageSize)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.PageSizeOptions)).AsString(200).Nullable()
            .WithColumn(nameof(Category.ShowOnHomepage)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.IncludeInTopMenu)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.SubjectToAcl)).AsBoolean().NotNullable()
            //.WithColumn(nameof(Category.LimitedToStores)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.PriceRangeFiltering)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.PriceFrom)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Category.PriceTo)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Category.AdminComment)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Category.ManuallyPriceRange)).AsBoolean().NotNullable()
            .WithColumn(nameof(Category.CustomerClubPoint)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.SliderId)).AsInt32().NotNullable()
            .WithColumn(nameof(Category.ShortcutId)).AsInt32().NotNullable();
    }

    #endregion
}
