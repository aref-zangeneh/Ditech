using Domain.Entities.Tax;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Tax;

/// <summary>
/// Represents tax category builder
/// </summary>
public partial class TaxCategoryBuilder : EntityBuilder<TaxCategory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(TaxCategory.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(TaxCategory.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}