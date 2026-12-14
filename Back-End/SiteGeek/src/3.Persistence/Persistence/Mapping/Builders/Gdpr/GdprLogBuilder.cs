using Domain.Entities.Gdpr;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Gdpr;

/// <summary>
/// Represents a GDPR log entity builder
/// </summary>
public partial class GdprLogBuilder : EntityBuilder<GdprLog>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(GdprLog.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(GdprLog.ConsentId)).AsInt32().NotNullable()
            .WithColumn(nameof(GdprLog.CustomerInfo)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(GdprLog.RequestTypeId)).AsInt32().NotNullable()
            .WithColumn(nameof(GdprLog.RequestDetails)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(GdprLog.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}
