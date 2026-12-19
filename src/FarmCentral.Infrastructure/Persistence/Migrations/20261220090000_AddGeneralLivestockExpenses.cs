using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261220090000_AddGeneralLivestockExpenses")]
public partial class AddGeneralLivestockExpenses : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "GeneralLivestockExpenses", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            LivestockType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
            Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
            Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
            Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
            ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
            SupplierName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
            ReceiptNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
            CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
            UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
        }, constraints: table => table.PrimaryKey("PK_GeneralLivestockExpenses", x => x.Id));
        migrationBuilder.CreateTable(name: "GeneralLivestockExpenseAllocations", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            GeneralLivestockExpenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            AllocatedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
            AllocatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
            AllocationMethod = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
            Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
            CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
            UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_GeneralLivestockExpenseAllocations", x => x.Id);
            table.ForeignKey("FK_GeneralLivestockExpenseAllocations_GeneralLivestockExpenses_GeneralLivestockExpenseId", x => x.GeneralLivestockExpenseId, "GeneralLivestockExpenses", "Id", onDelete: ReferentialAction.Restrict);
            table.ForeignKey("FK_GeneralLivestockExpenseAllocations_Livestock_LivestockId", x => x.LivestockId, "Livestock", "Id", onDelete: ReferentialAction.Restrict);
        });
        migrationBuilder.CreateIndex(name: "IX_GeneralLivestockExpenses_LivestockType_ExpenseDate", table: "GeneralLivestockExpenses", columns: new[] { "LivestockType", "ExpenseDate" });
        migrationBuilder.CreateIndex(name: "IX_GeneralLivestockExpenseAllocations_GeneralLivestockExpenseId_LivestockId", table: "GeneralLivestockExpenseAllocations", columns: new[] { "GeneralLivestockExpenseId", "LivestockId" });
        migrationBuilder.CreateIndex(name: "IX_GeneralLivestockExpenseAllocations_LivestockId", table: "GeneralLivestockExpenseAllocations", column: "LivestockId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "GeneralLivestockExpenseAllocations");
        migrationBuilder.DropTable(name: "GeneralLivestockExpenses");
    }
}
