using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261221100000_AddProductionGroupTargetProfitMargin")]
public partial class AddProductionGroupTargetProfitMargin : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "TargetProfitMargin",
            table: "ProductionGroups",
            type: "decimal(5,2)",
            precision: 5,
            scale: 2,
            nullable: true,
            defaultValue: 50m);

        migrationBuilder.Sql("UPDATE [ProductionGroups] SET [TargetProfitMargin] = 50 WHERE [TargetProfitMargin] IS NULL;");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "TargetProfitMargin", table: "ProductionGroups");
}