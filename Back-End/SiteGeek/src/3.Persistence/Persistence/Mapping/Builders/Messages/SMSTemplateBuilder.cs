using Domain.Entities.Messages;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents an SMS template entity builder
/// </summary>
public partial class SMSTemplateBuilder : EntityBuilder<SMSTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SMSTemplate.Name)).AsString(200).NotNullable()
            .WithColumn(nameof(SMSTemplate.SMSAccountId)).AsInt32().NotNullable()
            .WithColumn(nameof(SMSTemplate.Body)).AsString(1000).NotNullable()
            .WithColumn(nameof(SMSTemplate.IsActive)).AsBoolean().NotNullable();
    }

    #endregion
}
