using Domain.Entities.MegaMenu;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.MegaMenu;

/// <summary>
/// Represents a menu entity builder
/// </summary>
public partial class MenuBuilder : EntityBuilder<Menu>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Menu.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(Menu.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Menu.CssClass)).AsString(400).NotNullable()
            .WithColumn(nameof(Menu.ShowDropdownsOnClick)).AsBoolean().NotNullable()
            .WithColumn(nameof(Menu.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}