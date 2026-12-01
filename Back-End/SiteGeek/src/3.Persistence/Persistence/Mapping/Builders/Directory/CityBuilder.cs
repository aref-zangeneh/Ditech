using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents a city and province entity builder
/// </summary>
public partial class CityBuilder : EntityBuilder<City>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(City.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(City.Abbreviation)).AsString(100).Nullable()
            .WithColumn(nameof(City.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(City.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(City.StateProvinceId)).AsInt32().ForeignKey<StateProvince>();
    }

    #endregion
}