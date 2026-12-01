using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer attribute entity builder
/// </summary>
public partial class CustomerAttributeBuilder : EntityBuilder<CustomerAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerAttribute.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CustomerAttribute.IsRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerAttribute.AttributeControlTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerAttribute.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}