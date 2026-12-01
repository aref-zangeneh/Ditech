using Domain.Entities.Common;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Common;

/// <summary>
/// Represents a search term entity builder
/// </summary>
public partial class SearchTermBuilder : EntityBuilder<SearchTerm>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SearchTerm.Keyword)).AsString(400).NotNullable()
            .WithColumn(nameof(SearchTerm.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(SearchTerm.Count)).AsInt32().NotNullable();
    }

    #endregion
}
