using Domain.Entities.Customers;
using Domain.Entities.Messages;
using Domain.Entities.Stores;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Messages;

/// <summary>
/// Represents a campaign entity builder
/// </summary>
public partial class CampaignBuilder : EntityBuilder<Campaign>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Campaign.Name)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Campaign.Subject)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Campaign.Body)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Campaign.StoreId)).AsInt32().ForeignKey<Store>()
            .WithColumn(nameof(Campaign.CustomerRoleId)).AsInt32().ForeignKey<CustomerRole>()
            .WithColumn(nameof(Campaign.DontSendBeforeDateUtc)).AsDateTime().Nullable()
            .WithColumn(nameof(Campaign.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
