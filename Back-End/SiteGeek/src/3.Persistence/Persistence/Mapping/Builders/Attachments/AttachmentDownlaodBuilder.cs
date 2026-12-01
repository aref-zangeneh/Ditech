using Domain.Entities.Attachments;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Attachments;

/// <summary>
/// Represents an attachment download entity builder
/// </summary>
public partial class AttachmentDownloadBuilder : EntityBuilder<AttachmentDownload>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AttachmentDownload.DownloadGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(AttachmentDownload.UseDownloadUrl)).AsBoolean().NotNullable()
            .WithColumn(nameof(AttachmentDownload.DownloadUrl)).AsString(1000).Nullable()
            .WithColumn(nameof(AttachmentDownload.FileBinary)).AsBinary(int.MaxValue).NotNullable()
            .WithColumn(nameof(AttachmentDownload.ContentType)).AsString(200).NotNullable()
            .WithColumn(nameof(AttachmentDownload.Filename)).AsString(400).NotNullable()
            .WithColumn(nameof(AttachmentDownload.Extension)).AsString(50).NotNullable();
    }

    #endregion
}
