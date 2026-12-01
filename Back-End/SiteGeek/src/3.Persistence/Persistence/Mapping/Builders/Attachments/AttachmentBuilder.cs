using Domain.Entities.Attachments;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Attachments;

/// <summary>
/// Represents an attachment entity builder
/// </summary>
public partial class AttachmentBuilder : EntityBuilder<Attachment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Attachment.AttachmentMode)).AsInt32().NotNullable()
            .WithColumn(nameof(Attachment.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Attachment.ShortDescription)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Attachment.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Attachment.DownloadId)).AsInt32().Nullable()
            .WithColumn(nameof(Attachment.ImageId)).AsInt32().Nullable()
            .WithColumn(nameof(Attachment.CategoryId)).AsInt32().Nullable()
            .WithColumn(nameof(Attachment.LanguageId)).AsInt32().NotNullable()
            .WithColumn(nameof(Attachment.VideoEmbedCode)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(Attachment.Visible)).AsBoolean().NotNullable()
            .WithColumn(nameof(Attachment.DownloadCount)).AsInt32().NotNullable();
    }

    #endregion
}