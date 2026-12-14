using Domain.Entities.Customers;
using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a gift card entity builder
/// </summary>
public partial class GiftCardBuilder : EntityBuilder<GiftCard>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(GiftCard.Name)).AsString(255).NotNullable()
            .WithColumn(nameof(GiftCard.PurchasedWithOrderItemId)).AsInt32().Nullable().ForeignKey<OrderItem>(onDelete: Rule.None)
            .WithColumn(nameof(GiftCard.GiftCardTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(GiftCard.Amount)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(GiftCard.IsGiftCardActivated)).AsBoolean().NotNullable()
            .WithColumn(nameof(GiftCard.GiftCardCouponCode)).AsString(100).Nullable()
            .WithColumn(nameof(GiftCard.RecipientName)).AsString(200).Nullable()
            .WithColumn(nameof(GiftCard.RecipientEmail)).AsString(500).Nullable()
            .WithColumn(nameof(GiftCard.SenderName)).AsString(200).Nullable()
            .WithColumn(nameof(GiftCard.SenderEmail)).AsString(500).Nullable()
            .WithColumn(nameof(GiftCard.Message)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(GiftCard.IsRecipientNotified)).AsBoolean().NotNullable()
            .WithColumn(nameof(GiftCard.RemainingDays)).AsInt32().NotNullable()
            .WithColumn(nameof(GiftCard.CustomerId)).AsInt32().Nullable().ForeignKey<Customer>()
            .WithColumn(nameof(GiftCard.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
