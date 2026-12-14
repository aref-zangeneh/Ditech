using Domain.Entities.Vendors;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor note entity builder
/// </summary>
public partial class VendorNoteBuilder : EntityBuilder<VendorNote>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(VendorNote.Note)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(VendorNote.VendorId)).AsInt32().ForeignKey<Vendor>()
            .WithColumn(nameof(VendorNote.CreatedOnUtc)).AsDateTime().NotNullable();
    }

    #endregion
}