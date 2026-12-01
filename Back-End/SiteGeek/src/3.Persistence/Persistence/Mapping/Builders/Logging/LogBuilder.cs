using Domain.Entities.Customers;
using Domain.Entities.Logging;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Logging;

/// <summary>
/// Represents a log entity builder
/// </summary>
public partial class LogBuilder : EntityBuilder<Log>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Log.LogLevelId)).AsInt32().NotNullable()
            .WithColumn(nameof(Log.ShortMessage)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Log.FullMessage)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Log.IpAddress)).AsString(200).Nullable()
            .WithColumn(nameof(Log.PageUrl)).AsString(1000).Nullable()
            .WithColumn(nameof(Log.ReferrerUrl)).AsString(1000).Nullable()
            .WithColumn(nameof(Log.CustomerId)).AsInt32().Nullable().ForeignKey<Customer>()
            .WithColumn(nameof(Log.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
