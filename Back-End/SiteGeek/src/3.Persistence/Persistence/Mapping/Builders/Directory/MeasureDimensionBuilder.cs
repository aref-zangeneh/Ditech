using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents a measure dimension entity builder
/// </summary>
public partial class MeasureDimensionBuilder : EntityBuilder<MeasureDimension>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(MeasureDimension.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(MeasureDimension.SystemKeyword)).AsString(100).NotNullable()
            .WithColumn(nameof(MeasureDimension.Ratio)).AsDecimal(18, 8).NotNullable()
            .WithColumn(nameof(MeasureDimension.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}