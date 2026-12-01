using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer recommendation entity builder
/// </summary>
public partial class CustomerRecommendationBuilder : EntityBuilder<CustomerRecommendation>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(CustomerRecommendation.CustomerId)).AsInt32().ForeignKey<Customer>().NotNullable()
            .WithColumn(nameof(CustomerRecommendation.ProductId)).AsInt32().ForeignKey<Product>().NotNullable()
            .WithColumn(nameof(CustomerRecommendation.CreatedOnUtc)).AsSiteGeekDateTime2().NotNullable()
            .WithColumn(nameof(CustomerRecommendation.Recommend)).AsBoolean().NotNullable();
    }

    #endregion
}