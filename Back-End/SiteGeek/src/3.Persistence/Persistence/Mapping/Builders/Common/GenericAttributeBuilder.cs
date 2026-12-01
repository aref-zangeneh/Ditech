using Domain.Entities.Common;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Common;

/// <summary>
/// Represents a generic attribute entity builder
/// </summary>
public partial class GenericAttributeBuilder : EntityBuilder<GenericAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(GenericAttribute.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(GenericAttribute.KeyGroup)).AsString(400).NotNullable()
            .WithColumn(nameof(GenericAttribute.Key)).AsString(400).NotNullable()
            .WithColumn(nameof(GenericAttribute.Value)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(GenericAttribute.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(GenericAttribute.CreatedOrUpdatedDateUtc)).AsDateTime().Nullable();
    }

    #endregion
}