using Domain.Entities.ProductRibbons;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.ProductRibbons;

/// <summary>
/// Represents a product ribbon entity builder
/// </summary>
public partial class ProductRibbonBuilder : EntityBuilder<ProductRibbon>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductRibbon.Enabled)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductRibbon.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductRibbon.StopAddingRibbonsAftherThisOneIsAdded)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductRibbon.Priority)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductRibbon.FromDate)).AsDateTime().Nullable()
            .WithColumn(nameof(ProductRibbon.ToDate)).AsDateTime().Nullable();
    }

    #endregion
}
