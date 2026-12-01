using Domain.Entities.Guaranties;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;
using System.Data;

namespace Persistence.Mapping.Builders.Guaranties;

/// <summary>
/// Represents a guaranty entity builder
/// </summary>
public partial class GuarantyBuilder : EntityBuilder<Guaranty>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>

    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Guaranty.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Guaranty.LogoId)).AsInt32().Nullable()
            .WithColumn(nameof(Guaranty.ParentId)).AsInt32().Nullable().ForeignKey<Guaranty>(onDelete: Rule.None)
            .WithColumn(nameof(Guaranty.IsDeleted)).AsBoolean().NotNullable().WithDefaultValue(false);
    }

    #endregion
}
