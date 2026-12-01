using Domain.Entities.MegaMenu;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.MegaMenu;

/// <summary>
/// Represents a menu item entity builder
/// </summary>
public partial class MenuItemBuilder : EntityBuilder<MenuItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(MenuItem.Type)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(MenuItem.Url)).AsString(1000).NotNullable()
            .WithColumn(nameof(MenuItem.OpenInNewWindow)).AsBoolean().NotNullable()
            .WithColumn(nameof(MenuItem.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.CssClass)).AsString(400).NotNullable()
            .WithColumn(nameof(MenuItem.MaximumNumberOfEntities)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.NumberOfBoxesPerRow)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.CatalogTemplate)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.ImageSize)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.WidgetZone)).AsString(400).NotNullable()
            .WithColumn(nameof(MenuItem.Width)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(MenuItem.ParentMenuItemId)).AsInt32().NotNullable()
            .WithColumn(nameof(MenuItem.MenuId)).AsInt32().Nullable()
            .WithColumn(nameof(MenuItem.SubjectToAcl)).AsBoolean().NotNullable();
    }

    #endregion
}