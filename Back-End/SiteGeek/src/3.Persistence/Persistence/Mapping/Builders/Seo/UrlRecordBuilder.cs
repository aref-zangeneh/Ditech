using Domain.Entities.Seo;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Seo;

/// <summary>
/// Represents a URL record entity builder
/// </summary>
public partial class UrlRecordBuilder : EntityBuilder<UrlRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(UrlRecord.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(UrlRecord.EntityName)).AsString(400).NotNullable()
            .WithColumn(nameof(UrlRecord.Slug)).AsString(400).NotNullable()
            .WithColumn(nameof(UrlRecord.LanguageId)).AsInt32().NotNullable();
    }

    #endregion
}