using Domain.Entities.Vendors;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor attribute value entity builder
/// </summary>
public partial class VendorAttributeValueBuilder : EntityBuilder<VendorAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(VendorAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(VendorAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(VendorAttributeValue.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(VendorAttributeValue.VendorAttributeId)).AsInt32().ForeignKey<VendorAttribute>();
    }

    #endregion
}