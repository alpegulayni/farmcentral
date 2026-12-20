using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using FarmCentral.Infrastructure.Persistence;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261220130000_AddFiltersJsonToLivestockIncomeCalculations")]
public sealed class AddFiltersJsonToLivestockIncomeCalculations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "FiltersJson",
            table: "LivestockIncomeCalculations",
            type: "nvarchar(max)",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FiltersJson",
            table: "LivestockIncomeCalculations");
    }
}
