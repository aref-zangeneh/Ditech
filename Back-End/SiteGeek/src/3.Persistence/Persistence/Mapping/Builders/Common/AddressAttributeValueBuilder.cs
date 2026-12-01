using Domain.Entities.Common;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Common;

/// <summary>
/// Represents an address attribute value entity builder
/// </summary>
public partial class AddressAttributeValueBuilder : EntityBuilder<AddressAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AddressAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(AddressAttributeValue.AddressAttributeId)).AsInt32().NotNullable().ForeignKey<AddressAttribute>()
            .WithColumn(nameof(AddressAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(AddressAttributeValue.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}