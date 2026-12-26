using Domain.Entities.Directory;
using Domain.Entities.Shipping;
using FluentMigrator;
using Persistence.Extensions;
using Persistence.Migrations;
using Persistence.Migrations.Enums;

namespace Persistence.Migrations.Update;

[SiteGeekMigration("2026/12/26 18:00:00:0000000", "Ensure ShippingMethodStateProvinceMapping table exists", MigrationProcessType.Update)]
public class ShippingMethodStateProvinceMappingMigration : Migration
{
    public override void Up()
    {
        if (!Schema.Table("ShippingMethodStateProvinceMapping").Exists())
        {
            Create.Table("ShippingMethodStateProvinceMapping")
                .WithColumn("ShippingMethodId").AsInt32().NotNullable().PrimaryKey().ForeignKey<ShippingMethod>()
                .WithColumn("StateProvinceId").AsInt32().NotNullable().PrimaryKey().ForeignKey<StateProvince>();
        }
    }

    public override void Down()
    {
        if (Schema.Table("ShippingMethodStateProvinceMapping").Exists())
            Delete.Table("ShippingMethodStateProvinceMapping");
    }
}
