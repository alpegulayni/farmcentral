using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using FarmCentral.Infrastructure.Persistence;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261220040000_AddLivestockIncomeCalculations")]
public sealed class AddLivestockIncomeCalculations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LivestockIncomeCalculations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CalculatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SalesCount = table.Column<int>(type: "int", nullable: false),
                AnimalCount = table.Column<int>(type: "int", nullable: false),
                Revenue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Costs = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                NetIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                SelectedSaleIdsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_LivestockIncomeCalculations", x => x.Id));
        migrationBuilder.CreateIndex(name: "IX_LivestockIncomeCalculations_CalculatedAt",
            table: "LivestockIncomeCalculations", column: "CalculatedAt");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "LivestockIncomeCalculations");
}