using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a specification attribute entity builder
/// </summary>
public partial class SpecificationAttributeBuilder : EntityBuilder<SpecificationAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SpecificationAttribute.Name)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(SpecificationAttribute.SpecificationAttributeGroupId)).AsInt32().Nullable().ForeignKey<SpecificationAttributeGroup>()
            .WithColumn(nameof(SpecificationAttribute.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(SpecificationAttribute.AllowFiltering)).AsBoolean().NotNullable()
            .WithColumn(nameof(SpecificationAttribute.Highlight)).AsBoolean().NotNullable();
    }

    #endregion
}