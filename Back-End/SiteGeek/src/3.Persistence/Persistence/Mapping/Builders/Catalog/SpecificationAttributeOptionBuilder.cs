using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a specification attribute option entity builder
/// </summary>
public partial class SpecificationAttributeOptionBuilder : EntityBuilder<SpecificationAttributeOption>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SpecificationAttributeOption.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(SpecificationAttributeOption.ColorSquaresRgb)).AsString(100).Nullable()
            .WithColumn(nameof(SpecificationAttributeOption.SpecificationAttributeId)).AsInt32().NotNullable().ForeignKey<SpecificationAttribute>()
            .WithColumn(nameof(SpecificationAttributeOption.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}