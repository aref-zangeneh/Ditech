using Domain.Entities.Common;
using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Common;

/// <summary>
/// Represents an address entity builder
/// </summary>
public partial class AddressBuilder : EntityBuilder<Address>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Address.CityId)).AsInt32().Nullable().ForeignKey<City>(onDelete: Rule.None)
            .WithColumn(nameof(Address.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}