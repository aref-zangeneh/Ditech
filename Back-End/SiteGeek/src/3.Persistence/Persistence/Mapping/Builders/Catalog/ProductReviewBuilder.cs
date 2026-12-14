using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Stores;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product review entity builder
/// </summary>
public partial class ProductReviewBuilder : EntityBuilder<ProductReview>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductReview.CustomerId)).AsInt32().NotNullable().ForeignKey<Customer>()
            .WithColumn(nameof(ProductReview.ProductId)).AsInt32().NotNullable().ForeignKey<Product>()
            .WithColumn(nameof(ProductReview.StoreId)).AsInt32().NotNullable().ForeignKey<Store>()
            .WithColumn(nameof(ProductReview.IsApproved)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductReview.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(ProductReview.ReviewText)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ProductReview.ReplyText)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(ProductReview.CustomerNotifiedOfReply)).AsBoolean().NotNullable()
            .WithColumn(nameof(ProductReview.Rating)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductReview.HelpfulYesTotal)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductReview.HelpfulNoTotal)).AsInt32().NotNullable()
            .WithColumn(nameof(ProductReview.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}