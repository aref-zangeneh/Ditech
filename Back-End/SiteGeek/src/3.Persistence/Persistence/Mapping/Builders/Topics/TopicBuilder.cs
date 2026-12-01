using Domain.Entities.Topics;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Topics;

/// <summary>
/// Represents a topic entity builder
/// </summary>
public partial class TopicBuilder : EntityBuilder<Topic>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Topic.SystemName)).AsString(400).NotNullable()
            .WithColumn(nameof(Topic.IncludeInSitemap)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.IncludeInTopMenu)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.IncludeInFooterColumn1)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.IncludeInFooterColumn2)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.IncludeInFooterColumn3)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Topic.AccessibleWhenStoreClosed)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.IsPasswordProtected)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.Password)).AsString(400).NotNullable()
            .WithColumn(nameof(Topic.Title)).AsString(400).NotNullable()
            .WithColumn(nameof(Topic.Body)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Topic.Published)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.TopicTemplateId)).AsInt32().NotNullable()
            .WithColumn(nameof(Topic.MetaKeywords)).AsString(400).NotNullable()
            .WithColumn(nameof(Topic.MetaDescription)).AsString(1000).NotNullable()
            .WithColumn(nameof(Topic.MetaTitle)).AsString(400).NotNullable()
            .WithColumn(nameof(Topic.SubjectToAcl)).AsBoolean().NotNullable()
            .WithColumn(nameof(Topic.LimitedToStores)).AsBoolean().NotNullable();
    }

    #endregion
}
