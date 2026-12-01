using Domain.Entities.Vendors;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor entity builder
/// </summary>
public partial class VendorBuilder : EntityBuilder<Vendor>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Vendor.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(Vendor.Email)).AsString(400).Nullable()
            .WithColumn(nameof(Vendor.Description)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Vendor.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(Vendor.AddressId)).AsInt32().NotNullable()
            .WithColumn(nameof(Vendor.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(Vendor.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(Vendor.Deleted)).AsBoolean().NotNullable()
            .WithColumn(nameof(Vendor.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(Vendor.MetaKeywords)).AsString(400).Nullable()
            .WithColumn(nameof(Vendor.MetaDescription)).AsString(400).Nullable()
            .WithColumn(nameof(Vendor.MetaTitle)).AsString(400).Nullable()
            .WithColumn(nameof(Vendor.PageSize)).AsInt32().NotNullable()
            .WithColumn(nameof(Vendor.AllowCustomersToSelectPageSize)).AsBoolean().NotNullable()
            .WithColumn(nameof(Vendor.PageSizeOptions)).AsString(200).Nullable()
            .WithColumn(nameof(Vendor.PriceRangeFiltering)).AsBoolean().NotNullable()
            .WithColumn(nameof(Vendor.PriceFrom)).AsDecimal().NotNullable()
            .WithColumn(nameof(Vendor.PriceTo)).AsDecimal().NotNullable()
            .WithColumn(nameof(Vendor.ManuallyPriceRange)).AsBoolean().NotNullable();
    }

    #endregion
}
