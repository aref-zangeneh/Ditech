using Domain.Entities.Attachments;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Attachments;

/// <summary>
/// Represents an attachment category entity builder
/// </summary>
public partial class AttachmentCategoryBuilder : EntityBuilder<AttachmentCategory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AttachmentCategory.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(AttachmentCategory.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}
