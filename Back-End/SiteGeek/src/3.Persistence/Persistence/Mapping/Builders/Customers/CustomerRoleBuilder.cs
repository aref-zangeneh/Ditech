using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer role entity builder
/// </summary>
public partial class CustomerRoleBuilder : EntityBuilder<CustomerRole>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerRole.Name)).AsString(255).NotNullable()
            .WithColumn(nameof(CustomerRole.SystemName)).AsString(255).Nullable()
            .WithColumn(nameof(CustomerRole.FreeShipping)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.TaxExempt)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.IsSystemRole)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.EnablePasswordLifetime)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.OverrideTaxDisplayType)).AsBoolean().NotNullable()
            .WithColumn(nameof(CustomerRole.DefaultTaxDisplayTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(CustomerRole.PurchasedWithProductId)).AsInt32().NotNullable();
    }

    #endregion
}