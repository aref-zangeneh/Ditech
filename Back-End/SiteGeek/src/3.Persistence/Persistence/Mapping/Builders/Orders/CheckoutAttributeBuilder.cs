using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a checkout attribute entity builder
/// </summary>
public partial class CheckoutAttributeBuilder : EntityBuilder<CheckoutAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CheckoutAttribute.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CheckoutAttribute.TextPrompt)).AsString(400).Nullable()
            .WithColumn(nameof(CheckoutAttribute.IsRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.ShippableProductRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.IsTaxExempt)).AsBoolean().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.TaxCategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.AttributeControlTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.LimitedToStores)).AsBoolean().NotNullable()
            .WithColumn(nameof(CheckoutAttribute.ValidationMinLength)).AsInt32().Nullable()
            .WithColumn(nameof(CheckoutAttribute.ValidationMaxLength)).AsInt32().Nullable()
            .WithColumn(nameof(CheckoutAttribute.ValidationFileAllowedExtensions)).AsString(1000).Nullable()
            .WithColumn(nameof(CheckoutAttribute.ValidationFileMaximumSize)).AsInt32().Nullable()
            .WithColumn(nameof(CheckoutAttribute.DefaultValue)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(CheckoutAttribute.ConditionAttributeXml)).AsString(int.MaxValue).Nullable();
    }

    #endregion
}
