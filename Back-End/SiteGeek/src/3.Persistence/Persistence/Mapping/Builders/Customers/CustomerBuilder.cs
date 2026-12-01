using Domain.Entities.Common;
using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer entity builder
/// </summary>
public partial class CustomerBuilder : EntityBuilder<Customer>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Customer.CustomerGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(Customer.Username)).AsString(1000).Nullable()
            .WithColumn(nameof(Customer.Email)).AsString(1000).Nullable()
            .WithColumn(nameof(Customer.Firstname)).AsString(400).Nullable()
            .WithColumn(nameof(Customer.Lastname)).AsString(400).Nullable()
            .WithColumn(nameof(Customer.NationalCode)).AsString(50).Nullable()
            .WithColumn(nameof(Customer.NationalId)).AsString(50).Nullable()
            .WithColumn(nameof(Customer.CitizenCode)).AsString(50).Nullable()
            .WithColumn(nameof(Customer.EconomicCode)).AsString(50).Nullable()
            .WithColumn(nameof(Customer.IBANNumber)).AsString(50).Nullable()
            .WithColumn(nameof(Customer.UseLegalInfo)).AsBoolean().Nullable()
            .WithColumn(nameof(Customer.RegistrationNumber)).AsString(100).Nullable()
            .WithColumn(nameof(Customer.JobName)).AsString(400).Nullable()
            .WithColumn(nameof(Customer.Company)).AsString(400).Nullable()
            .WithColumn(nameof(Customer.EmailToRevalidate)).AsString(1000).Nullable()
            .WithColumn(nameof(Customer.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Customer.IsTaxExempt)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.AffiliateId)).AsInt32().NotNullable()
            .WithColumn(nameof(Customer.VendorId)).AsInt32().NotNullable()
            .WithColumn(nameof(Customer.HasShoppingCartItems)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.RequireReLogin)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.FailedLoginAttempts)).AsInt32().NotNullable()
            .WithColumn(nameof(Customer.CannotLoginUntilDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Customer.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.IsSystemAccount)).AsBoolean().NotNullable()
            .WithColumn(nameof(Customer.SystemName)).AsString(400).Nullable()
            .WithColumn(nameof(Customer.LastIpAddress)).AsString(100).Nullable()
            .WithColumn(nameof(Customer.LastLoginDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Customer.LastActivityDateUtc)).AsDateTime().NotNullable()
            .WithColumn(nameof(Customer.RegisteredInStoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(Customer.BirthdayDateTimeUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Customer.Sex)).AsBoolean().Nullable()
            .WithColumn(nameof(Customer.Gender)).AsString(100).Nullable()
            .WithColumn(nameof(Customer.CreatedOnUtc)).AsDateTime().NotNullable()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(Customer), nameof(Customer.BillingAddressId))).AsInt32().ForeignKey<Address>(onDelete: Rule.None).Nullable()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(Customer), nameof(Customer.ShippingAddressId))).AsInt32().ForeignKey<Address>(onDelete: Rule.None).Nullable();
    }

    #endregion
}
