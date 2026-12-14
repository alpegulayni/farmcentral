using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations
{
    public partial class AddLivestockDisplayNumberIdentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayNumber",
                table: "Livestock",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_DisplayNumber",
                table: "Livestock",
                column: "DisplayNumber",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Livestock_DisplayNumber",
                table: "Livestock");

            migrationBuilder.DropColumn(
                name: "DisplayNumber",
                table: "Livestock");
        }
    }
}
