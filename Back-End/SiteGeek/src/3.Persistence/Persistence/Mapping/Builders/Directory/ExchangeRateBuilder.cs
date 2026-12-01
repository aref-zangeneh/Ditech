using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents an exchange rate entity builder
/// </summary>
public partial class ExchangeRateBuilder : EntityBuilder<ExchangeRate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ExchangeRate.CurrencyCode)).AsString(10).NotNullable()
            .WithColumn(nameof(ExchangeRate.Rate)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(ExchangeRate.UpdatedOn)).AsDateTime().NotNullable();
    }

    #endregion
}