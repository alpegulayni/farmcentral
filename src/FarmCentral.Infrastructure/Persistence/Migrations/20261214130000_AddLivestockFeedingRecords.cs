using System;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FarmCentralDbContext))]
    [Migration("20261214130000_AddLivestockFeedingRecords")]
    public partial class AddLivestockFeedingRecords : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LivestockFeedingRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeedingDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FeedingTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    RecordType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FeedName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Caretaker = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockFeedingRecords", x => x.Id);
                    table.ForeignKey("FK_LivestockFeedingRecords_Livestock_LivestockId", x => x.LivestockId,
                        "Livestock", "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LivestockFeedingRecords_LivestockId_FeedingDate",
                table: "LivestockFeedingRecords",
                columns: new[] { "LivestockId", "FeedingDate" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "LivestockFeedingRecords");
        }
    }
}
