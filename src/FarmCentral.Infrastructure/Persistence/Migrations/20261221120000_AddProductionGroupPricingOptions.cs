using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261221120000_AddProductionGroupPricingOptions")]
public partial class AddProductionGroupPricingOptions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IncludeGeneralLivestockExpenses",
            table: "ProductionGroups",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IncludeProductionFeedCosts",
            table: "ProductionGroups",
            type: "bit",
            nullable: false,
            defaultValue: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IncludeGeneralLivestockExpenses", table: "ProductionGroups");
        migrationBuilder.DropColumn(name: "IncludeProductionFeedCosts", table: "ProductionGroups");
    }
}