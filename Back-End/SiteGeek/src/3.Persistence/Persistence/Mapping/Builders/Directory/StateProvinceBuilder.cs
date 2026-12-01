using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents a state/province entity builder
/// </summary>
public partial class StateProvinceBuilder : EntityBuilder<StateProvince>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(StateProvince.Name)).AsString(100).NotNullable()
        .WithColumn(nameof(StateProvince.AllowsBilling)).AsBoolean().NotNullable()
        .WithColumn(nameof(StateProvince.AllowsShipping)).AsBoolean().NotNullable()
        .WithColumn(nameof(StateProvince.TwoLetterIsoCode)).AsString(2).Nullable()
        .WithColumn(nameof(StateProvince.ThreeLetterIsoCode)).AsString(3).Nullable()
        .WithColumn(nameof(StateProvince.NumericIsoCode)).AsInt32().NotNullable()
        .WithColumn(nameof(StateProvince.SubjectToVat)).AsBoolean().NotNullable()
        .WithColumn(nameof(StateProvince.Published)).AsBoolean().NotNullable()
        .WithColumn(nameof(StateProvince.DisplayOrder)).AsInt32().NotNullable()
        .WithColumn(nameof(StateProvince.LimitedToStores)).AsBoolean().NotNullable();

    #endregion
}