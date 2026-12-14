using Domain.Entities.Affiliates;
using Domain.Entities.Common;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Affiliates;

/// <summary>
/// Represents an affiliate entity builder
/// </summary>
public class AffiliateBuilder : EntityBuilder<Affiliate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Affiliate.AddressId)).AsInt32().ForeignKey<Address>().OnDelete(Rule.None)
            .WithColumn(nameof(Affiliate.AdminComment)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Affiliate.FriendlyUrlName)).AsString(400).NotNullable()
            .WithColumn(nameof(Affiliate.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(Affiliate.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(Affiliate.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}