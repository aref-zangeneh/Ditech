using Domain.Entities.Attachments;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Attachments;

/// <summary>
/// Represents a file extension image entity builder
/// </summary>
public partial class FileExtensionImageBuilder : EntityBuilder<FileExtensionImage>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FileExtensionImage.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(FileExtensionImage.ImageId)).AsInt32().NotNullable()
            .WithColumn(nameof(FileExtensionImage.FileExtensions)).AsString(1000).NotNullable();
    }

    #endregion
}