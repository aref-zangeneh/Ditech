using Domain.Entities.Customers;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Customers;

/// <summary>
/// Represents an external authentication record entity builder
/// </summary>
public partial class ExternalAuthenticationRecordBuilder : EntityBuilder<ExternalAuthenticationRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ExternalAuthenticationRecord.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(ExternalAuthenticationRecord.Email)).AsString(1000).Nullable()
            .WithColumn(nameof(ExternalAuthenticationRecord.ExternalIdentifier)).AsString(1000).NotNullable()
            .WithColumn(nameof(ExternalAuthenticationRecord.ExternalDisplayIdentifier)).AsString(1000).Nullable()
            .WithColumn(nameof(ExternalAuthenticationRecord.OAuthToken)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ExternalAuthenticationRecord.OAuthAccessToken)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(ExternalAuthenticationRecord.ProviderSystemName)).AsString(400).NotNullable();
    }

    #endregion
}