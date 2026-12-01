using Domain.Entities.Vendors;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor attribute entity builder
/// </summary>
public partial class VendorAttributeBuilder : EntityBuilder<VendorAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(VendorAttribute.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(VendorAttribute.IsRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(VendorAttribute.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(VendorAttribute.AttributeControlTypeId)).AsInt32().NotNullable();
    }

    #endregion
}