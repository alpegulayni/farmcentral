using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261220110000_AddLivestockSaleVoidStatus")]
public partial class AddLivestockSaleVoidStatus : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsVoided",
            table: "LivestockTransactions",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsVoided", table: "LivestockTransactions");
    }
}