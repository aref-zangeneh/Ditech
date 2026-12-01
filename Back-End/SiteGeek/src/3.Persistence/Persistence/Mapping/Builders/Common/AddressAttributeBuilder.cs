using Domain.Entities.Common;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Common;

/// <summary>
/// Represents an address attribute entity builder
/// </summary>
public partial class AddressAttributeBuilder : EntityBuilder<AddressAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AddressAttribute.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(AddressAttribute.IsRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(AddressAttribute.AttributeControlTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(AddressAttribute.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}