using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer password entity builder
/// </summary>
public partial class CustomerPasswordBuilder : EntityBuilder<CustomerPassword>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerPassword.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(CustomerPassword.Password)).AsString(1000).NotNullable()
            .WithColumn(nameof(CustomerPassword.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(CustomerPassword.PasswordFormatId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerPassword.PasswordSalt)).AsString(1000).Nullable(); // salt can be optional
    }

    #endregion
}