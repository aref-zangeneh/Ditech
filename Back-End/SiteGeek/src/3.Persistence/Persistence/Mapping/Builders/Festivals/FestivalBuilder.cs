using Domain.Entities.Festival;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Festivals;

/// <summary>
/// Represents a festival entity builder
/// </summary>
public partial class FestivalBuilder : EntityBuilder<Festival>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>

    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(Festival.Name)).AsString().NotNullable()
        .WithColumn(nameof(Festival.Descriptions)).AsString().Nullable()
        .WithColumn(nameof(Festival.StartDate)).AsDateTime().Nullable()
        .WithColumn(nameof(Festival.EndDate)).AsDateTime().Nullable()
        .WithColumn(nameof(Festival.PictureBannerId)).AsInt32().Nullable()
        .WithColumn(nameof(Festival.PictureRibonId)).AsInt32().Nullable()
        .WithColumn(nameof(Festival.Deleted)).AsBoolean().Nullable().WithDefaultValue(false)
        .WithColumn(nameof(Festival.Published)).AsBoolean().Nullable().WithDefaultValue(false);
    }

    #endregion
}