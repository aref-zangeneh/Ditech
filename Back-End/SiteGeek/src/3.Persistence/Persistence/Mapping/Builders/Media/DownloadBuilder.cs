using Domain.Entities.Media;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Media;

/// <summary>
/// Represents a download entity builder
/// </summary>
public partial class DownloadBuilder : EntityBuilder<Download>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Download.DownloadGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(Download.UseDownloadUrl)).AsBoolean().NotNullable()
            .WithColumn(nameof(Download.DownloadUrl)).AsString(400).Nullable()
            .WithColumn(nameof(Download.DownloadBinary)).AsBinary(int.MaxValue).Nullable()
            .WithColumn(nameof(Download.ContentType)).AsString(20).NotNullable()
            .WithColumn(nameof(Download.Filename)).AsString(100).NotNullable()
            .WithColumn(nameof(Download.Extension)).AsString(20).NotNullable()
            .WithColumn(nameof(Download.IsNew)).AsBoolean().NotNullable();
    }

    #endregion
}
