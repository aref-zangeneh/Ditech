using Domain.Entities.Festival;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Festivals;

/// <summary>
/// Represents a festival item entity builder
/// </summary>
public partial class FestivalItemBuilder : EntityBuilder<FestivalItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>

    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FestivalItem.FestivalId)).AsInt32().NotNullable()
            .WithColumn(nameof(FestivalItem.ItemName)).AsString().NotNullable()
            .WithColumn(nameof(FestivalItem.ItemId)).AsInt32().NotNullable()
            .WithColumn(nameof(FestivalItem.Price)).AsDecimal().NotNullable();
    }

    #endregion
}