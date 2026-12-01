using Domain.Entities.ProductRibbons;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.ProductRibbons;

/// <summary>
/// Represents a ribbon picture entity builder
/// </summary>
public partial class RibbonPictureBuilder : EntityBuilder<RibbonPicture>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RibbonPicture.PictureId)).AsInt32().NotNullable();
    }

    #endregion
}
