using Domain.Entities.Messages;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents a queued SMS entity builder
/// </summary>
public partial class QueuedSMSBuilder : EntityBuilder<QueuedSMS>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(QueuedSMS.PriorityId)).AsInt32().NotNullable()
            .WithColumn(nameof(QueuedSMS.From)).AsString(100).NotNullable()
            .WithColumn(nameof(QueuedSMS.To)).AsString(100).NotNullable()
            .WithColumn(nameof(QueuedSMS.Body)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(QueuedSMS.SentTries)).AsInt32().NotNullable()
            .WithColumn(nameof(QueuedSMS.SentOnUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(QueuedSMS.SMSAccountId)).AsInt32().NotNullable()
            .WithColumn(nameof(QueuedSMS.ReferenceId)).AsInt64().NotNullable()
            .WithColumn(nameof(QueuedSMS.StatusId)).AsInt32().Nullable()
            .WithColumn(nameof(QueuedSMS.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}