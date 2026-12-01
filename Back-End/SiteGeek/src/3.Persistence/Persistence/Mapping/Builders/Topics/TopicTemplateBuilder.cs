using Domain.Entities.Topics;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Topics;

/// <summary>
/// Represents a topic template entity builder
/// </summary>
public partial class TopicTemplateBuilder : EntityBuilder<TopicTemplate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(TopicTemplate.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(TopicTemplate.ViewPath)).AsString(400).NotNullable()
            .WithColumn(nameof(TopicTemplate.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}