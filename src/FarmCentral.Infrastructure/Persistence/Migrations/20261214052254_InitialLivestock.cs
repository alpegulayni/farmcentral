using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialLivestock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Livestock",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MicrochipNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Breed = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MotherId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FatherId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AcquisitionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PurchaseAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PurchaseLocation = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SellerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CurrentWeight = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    BodyConditionScore = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: true),
                    HealthStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LastCheckupDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NextVaccinationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsBreedingAnimal = table.Column<bool>(type: "bit", nullable: false),
                    BreedingStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    HeatCycleMinDays = table.Column<int>(type: "int", nullable: true),
                    HeatCycleMaxDays = table.Column<int>(type: "int", nullable: true),
                    PenNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrentMarketValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateAcquired = table.Column<DateOnly>(type: "date", nullable: true),
                    DateDeceased = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livestock", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Livestock_Livestock_FatherId",
                        column: x => x.FatherId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Livestock_Livestock_MotherId",
                        column: x => x.MotherId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockBirthRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MotherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FatherId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NumberOfOffspring = table.Column<int>(type: "int", nullable: false),
                    NumberOfLiveBirths = table.Column<int>(type: "int", nullable: false),
                    NumberOfStillbirths = table.Column<int>(type: "int", nullable: false),
                    DeliveryType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockBirthRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockBirthRecords_Livestock_FatherId",
                        column: x => x.FatherId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LivestockBirthRecords_Livestock_MotherId",
                        column: x => x.MotherId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockBreedingRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FemaleLivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaleLivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BreedingDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BreedingMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ExpectedDeliveryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ActualDeliveryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PregnancyStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockBreedingRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockBreedingRecords_Livestock_FemaleLivestockId",
                        column: x => x.FemaleLivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LivestockBreedingRecords_Livestock_MaleLivestockId",
                        column: x => x.MaleLivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockExpenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpenseCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockExpenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockExpenses_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockHealthRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    HealthIssue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symptoms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Diagnosis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Treatment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Medication = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Veterinarian = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FollowUpDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockHealthRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockHealthRecords_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockHeatRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HeatStartAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    HeatEndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ObservedSigns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CycleLengthMinDays = table.Column<int>(type: "int", nullable: true),
                    CycleLengthMaxDays = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockHeatRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockHeatRecords_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockStudRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FemaleLivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudLivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExternalStudName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    StudOwnerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    StudBreed = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ServiceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BreedingMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StudFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    PregnancyConfirmed = table.Column<bool>(type: "bit", nullable: true),
                    ConfirmationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockStudRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockStudRecords_Livestock_FemaleLivestockId",
                        column: x => x.FemaleLivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LivestockStudRecords_Livestock_StudLivestockId",
                        column: x => x.StudLivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockTransactions_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockVaccinations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateAdministered = table.Column<DateOnly>(type: "date", nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdministeredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NextDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockVaccinations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockVaccinations_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LivestockWeightHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LivestockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecordedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivestockWeightHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LivestockWeightHistory_Livestock_LivestockId",
                        column: x => x.LivestockId,
                        principalTable: "Livestock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_FatherId",
                table: "Livestock",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_MicrochipNumber",
                table: "Livestock",
                column: "MicrochipNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_MotherId",
                table: "Livestock",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_TagNumber",
                table: "Livestock",
                column: "TagNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Livestock_Type_Status",
                table: "Livestock",
                columns: new[] { "Type", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LivestockBirthRecords_FatherId",
                table: "LivestockBirthRecords",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockBirthRecords_MotherId",
                table: "LivestockBirthRecords",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockBreedingRecords_FemaleLivestockId",
                table: "LivestockBreedingRecords",
                column: "FemaleLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockBreedingRecords_MaleLivestockId",
                table: "LivestockBreedingRecords",
                column: "MaleLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockExpenses_LivestockId",
                table: "LivestockExpenses",
                column: "LivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockHealthRecords_LivestockId",
                table: "LivestockHealthRecords",
                column: "LivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockHeatRecords_LivestockId_HeatStartAt",
                table: "LivestockHeatRecords",
                columns: new[] { "LivestockId", "HeatStartAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LivestockStudRecords_FemaleLivestockId",
                table: "LivestockStudRecords",
                column: "FemaleLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockStudRecords_StudLivestockId",
                table: "LivestockStudRecords",
                column: "StudLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockTransactions_LivestockId",
                table: "LivestockTransactions",
                column: "LivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockVaccinations_LivestockId",
                table: "LivestockVaccinations",
                column: "LivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_LivestockWeightHistory_LivestockId",
                table: "LivestockWeightHistory",
                column: "LivestockId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LivestockBirthRecords");

            migrationBuilder.DropTable(
                name: "LivestockBreedingRecords");

            migrationBuilder.DropTable(
                name: "LivestockExpenses");

            migrationBuilder.DropTable(
                name: "LivestockHealthRecords");

            migrationBuilder.DropTable(
                name: "LivestockHeatRecords");

            migrationBuilder.DropTable(
                name: "LivestockStudRecords");

            migrationBuilder.DropTable(
                name: "LivestockTransactions");

            migrationBuilder.DropTable(
                name: "LivestockVaccinations");

            migrationBuilder.DropTable(
                name: "LivestockWeightHistory");

            migrationBuilder.DropTable(
                name: "Livestock");
        }
    }
}
