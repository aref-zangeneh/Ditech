using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a payment method category product entity builder
/// </summary>
public partial class PaymentMethodCategoryProductBuilder : EntityBuilder<PaymentMethodCategoryProduct>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PaymentMethodCategoryProduct.CategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(PaymentMethodCategoryProduct.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(PaymentMethodCategoryProduct.PaymentMethodSystemName)).AsString(400).NotNullable();
    }

    #endregion
}