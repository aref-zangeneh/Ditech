using Domain.Entities.Messages;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents an email account entity builder
/// </summary>
public partial class SMSAccountBuilder : EntityBuilder<SMSAccount>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SMSAccount.OperatorName)).AsString(255).Nullable()
            .WithColumn(nameof(SMSAccount.SenderNumber)).AsString(255).NotNullable()
            .WithColumn(nameof(SMSAccount.Token)).AsString(255).NotNullable();
    }

    #endregion
}