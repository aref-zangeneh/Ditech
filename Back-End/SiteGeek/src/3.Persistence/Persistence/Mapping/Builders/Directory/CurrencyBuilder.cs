using Domain.Entities.Directory;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Directory;

/// <summary>
/// Represents a currency entity builder
/// </summary>
public partial class CurrencyBuilder : EntityBuilder<Currency>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Currency.Name)).AsString(50).NotNullable()
            .WithColumn(nameof(Currency.CurrencyCode)).AsString(5).NotNullable()
            .WithColumn(nameof(Currency.Rate)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(Currency.DisplayLocale)).AsString(50).Nullable()
            .WithColumn(nameof(Currency.CustomFormatting)).AsString(50).Nullable()
            .WithColumn(nameof(Currency.LimitedToStores)).AsBoolean().NotNullable()
            .WithColumn(nameof(Currency.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(Currency.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Currency.RoundingTypeId)).AsInt32().NotNullable();
    }

    #endregion
}