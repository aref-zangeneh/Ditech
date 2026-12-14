using Domain.Entities.Messages;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents a news letter subscription entity builder
/// </summary>
public partial class NewsLetterSubscriptionBuilder : EntityBuilder<NewsLetterSubscription>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(NewsLetterSubscription.NewsLetterSubscriptionGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(NewsLetterSubscription.Email)).AsString(255).NotNullable()
            .WithColumn(nameof(NewsLetterSubscription.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(NewsLetterSubscription.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(NewsLetterSubscription.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
