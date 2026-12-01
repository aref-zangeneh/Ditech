using Domain.Entities.Messages;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents a message template entity builder
/// </summary>
public partial class MessageTemplateBuilder : EntityBuilder<MessageTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(MessageTemplate.Name)).AsString(200).NotNullable()
            .WithColumn(nameof(MessageTemplate.BccEmailAddresses)).AsString(200).Nullable()
            .WithColumn(nameof(MessageTemplate.Subject)).AsString(1000).Nullable()
            .WithColumn(nameof(MessageTemplate.Body)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(MessageTemplate.IsActive)).AsBoolean().NotNullable()
            .WithColumn(nameof(MessageTemplate.DelayBeforeSend)).AsInt32().Nullable()
            .WithColumn(nameof(MessageTemplate.DelayPeriodId)).AsInt32().NotNullable()
            .WithColumn(nameof(MessageTemplate.AttachedDownloadId)).AsInt32().NotNullable()
            .WithColumn(nameof(MessageTemplate.EmailAccountId)).AsInt32().NotNullable()
            .WithColumn(nameof(MessageTemplate.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}
