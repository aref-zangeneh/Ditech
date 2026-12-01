using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer attribute value entity builder
/// </summary>
public partial class CustomerAttributeValueBuilder : EntityBuilder<CustomerAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CustomerAttributeValue.IsPreSelected)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerAttributeValue.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerAttributeValue.CustomerAttributeId)).AsInt32().ForeignKey<CustomerAttribute>();
    }

    #endregion
}