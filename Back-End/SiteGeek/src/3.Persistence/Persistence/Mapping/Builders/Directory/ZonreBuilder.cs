using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents a state/province entity builder
/// </summary>
public class ZonreBuilder : EntityBuilder<Zone>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Zone.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(Zone.Deleted)).AsBoolean().Nullable()
            .WithColumn(nameof(Zone.CityId)).AsInt32().ForeignKey<City>();
    }

    #endregion
}
