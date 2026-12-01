using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a specification attribute group entity builder
/// </summary>
public partial class SpecificationAttributeGroupBuilder : EntityBuilder<SpecificationAttributeGroup>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SpecificationAttributeGroup.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(SpecificationAttributeGroup.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}