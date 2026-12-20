// EF Core model snapshot
using System;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable enable annotations
#nullable disable warnings

namespace FarmCentral.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FarmCentralDbContext))]
    partial class FarmCentralDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockFeedingRecord", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("Caretaker").HasMaxLength(150).HasColumnType("nvarchar(150)");
                    b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                    b.Property<DateOnly>("FeedingDate").HasColumnType("date");
                    b.Property<TimeOnly>("FeedingTime").HasColumnType("time");
                    b.Property<string>("FeedName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                    b.Property<Guid>("LivestockId").HasColumnType("uniqueidentifier");
                    b.Property<string>("Notes").HasColumnType("nvarchar(max)");
                    b.Property<decimal>("Quantity").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
                    b.Property<string>("RecordType").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                    b.Property<string>("Unit").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                    b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                    b.HasKey("Id");
                    b.HasIndex("LivestockId", "FeedingDate");
                    b.ToTable("LivestockFeedingRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.Livestock", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<int>("DisplayNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .UseIdentityColumn();

                    b.Property<string>("AcquisitionType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateOnly?>("BirthDate")
                        .HasColumnType("date");

                    b.Property<decimal?>("BodyConditionScore")
                        .HasPrecision(3, 1)
                        .HasColumnType("decimal(3,1)");

                    b.Property<string>("Breed")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("BreedingStatus")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("Color")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<decimal?>("CurrentMarketValue")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<decimal?>("CurrentWeight")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateOnly?>("DateAcquired")
                        .HasColumnType("date");

                    b.Property<DateOnly?>("DateDeceased")
                        .HasColumnType("date");

                    b.Property<Guid?>("FatherId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Gender")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("HealthStatus")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int?>("HeatCycleMaxDays")
                        .HasColumnType("int");

                    b.Property<int?>("HeatCycleMinDays")
                        .HasColumnType("int");

                    b.Property<bool>("IsBreedingAnimal")
                        .HasColumnType("bit");

                    b.Property<DateOnly?>("LastCheckupDate")
                        .HasColumnType("date");

                    b.Property<string>("MicrochipNumber")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<Guid?>("MotherId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<DateOnly?>("NextVaccinationDate")
                        .HasColumnType("date");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("PenNumber")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("PhotoUrl")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<decimal?>("PurchaseAmount")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateOnly?>("PurchaseDate")
                        .HasColumnType("date");

                    b.Property<string>("PurchaseLocation")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<string>("SellerName")
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TagNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("DisplayNumber")
                        .IsUnique();

                    b.HasIndex("FatherId");

                    b.HasIndex("MicrochipNumber");

                    b.HasIndex("MotherId");

                    b.HasIndex("TagNumber")
                        .IsUnique();

                    b.HasIndex("Type", "Status");

                    b.ToTable("Livestock", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBirthRecord", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateOnly>("BirthDate")
                        .HasColumnType("date");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("DeliveryType")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<Guid?>("FatherId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<Guid>("MotherId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("NumberOfLiveBirths")
                        .HasColumnType("int");

                    b.Property<int>("NumberOfOffspring")
                        .HasColumnType("int");

                    b.Property<int>("NumberOfStillbirths")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("FatherId");

                    b.HasIndex("MotherId");

                    b.ToTable("LivestockBirthRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBreedingRecord", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateOnly?>("ActualDeliveryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("BreedingDate")
                        .HasColumnType("date");

                    b.Property<string>("BreedingMethod")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateOnly?>("ExpectedDeliveryDate")
                        .HasColumnType("date");

                    b.Property<Guid>("FemaleLivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<Guid?>("MaleLivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("PregnancyStatus")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("FemaleLivestockId");

                    b.HasIndex("MaleLivestockId");

                    b.ToTable("LivestockBreedingRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockExpense", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<decimal>("Amount")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ExpenseCategory")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateOnly>("ExpenseDate")
                        .HasColumnType("date");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ReceiptNumber")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("SupplierName")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId");

                    b.ToTable("LivestockExpenses", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockFeedingRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockHealthRecord", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Diagnosis")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Dosage")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateOnly?>("FollowUpDate")
                        .HasColumnType("date");

                    b.Property<string>("HealthIssue")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Medication")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset>("RecordDate")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("Symptoms")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Treatment")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Veterinarian")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId");

                    b.ToTable("LivestockHealthRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockHeatRecord", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<int?>("CycleLengthMaxDays")
                        .HasColumnType("int");

                    b.Property<int?>("CycleLengthMinDays")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("HeatEndAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("HeatStartAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ObservedSigns")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId", "HeatStartAt");

                    b.ToTable("LivestockHeatRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockStudRecord", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("BreedingMethod")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateOnly?>("ConfirmationDate")
                        .HasColumnType("date");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ExternalStudName")
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<Guid>("FemaleLivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<bool?>("PregnancyConfirmed")
                        .HasColumnType("bit");

                    b.Property<DateOnly>("ServiceDate")
                        .HasColumnType("date");

                    b.Property<string>("StudBreed")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal?>("StudFee")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<Guid?>("StudLivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("StudOwnerName")
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("FemaleLivestockId");

                    b.HasIndex("StudLivestockId");

                    b.ToTable("LivestockStudRecords", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockTransaction", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<decimal?>("Amount")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<bool>("IsVoided")
                        .HasColumnType("bit");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Location")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("PartyName")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ReferenceNumber")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateOnly>("TransactionDate")
                        .HasColumnType("date");

                    b.Property<string>("TransactionType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId");

                    b.ToTable("LivestockTransactions", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockVaccination", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("AdministeredBy")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("BatchNumber")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateOnly>("DateAdministered")
                        .HasColumnType("date");

                    b.Property<string>("Dosage")
                        .HasColumnType("nvarchar(max)");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateOnly?>("NextDueDate")
                        .HasColumnType("date");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ProductName")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("TreatmentType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId");

                    b.ToTable("LivestockVaccinations", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockWeightHistory", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<Guid>("LivestockId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Notes")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTimeOffset>("RecordedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<decimal>("Weight")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.HasKey("Id");

                    b.HasIndex("LivestockId");

                    b.ToTable("LivestockWeightHistory", (string)null);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.Livestock", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("FatherId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("MotherId")
                        .OnDelete(DeleteBehavior.Restrict);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBirthRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("FatherId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("MotherId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBreedingRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("FemaleLivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("MaleLivestockId")
                        .OnDelete(DeleteBehavior.Restrict);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockExpense", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockHealthRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockHeatRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockStudRecord", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("FemaleLivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("StudLivestockId")
                        .OnDelete(DeleteBehavior.Restrict);
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockTransaction", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockVaccination", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockWeightHistory", b =>
                {
                    b.HasOne("FarmCentral.Domain.Entities.Livestock", null)
                        .WithMany()
                        .HasForeignKey("LivestockId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBatch", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<string>("BatchNumber").IsRequired().HasColumnType("nvarchar(50)");
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(150)");
                b.Property<string>("LivestockType").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<DateOnly>("StartDate").HasColumnType("date");
                b.Property<DateOnly?>("EndDate").HasColumnType("date");
                b.Property<string>("Status").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("BatchNumber").IsUnique();
                b.ToTable("LivestockBatches", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroup", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("BatchId").HasColumnType("uniqueidentifier");
                b.Property<string>("GroupNumber").IsRequired().HasColumnType("nvarchar(50)");
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(150)");
                b.Property<string>("LivestockType").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<string>("Purpose").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<string>("Status").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<DateOnly>("StartDate").HasColumnType("date");
                b.Property<DateOnly?>("EndDate").HasColumnType("date");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("GroupNumber").IsUnique();
                b.HasIndex("BatchId", "Status");
                b.ToTable("ProductionGroups", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBatchMember", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("BatchId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("LivestockId").HasColumnType("uniqueidentifier");
                b.Property<DateOnly>("JoinedOn").HasColumnType("date");
                b.Property<DateOnly?>("RemovedOn").HasColumnType("date");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("BatchId", "LivestockId");
                b.HasIndex("LivestockId");
                b.ToTable("LivestockBatchMembers", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupMember", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("LivestockId").HasColumnType("uniqueidentifier");
                b.Property<DateOnly>("JoinedOn").HasColumnType("date");
                b.Property<DateOnly?>("LeftOn").HasColumnType("date");
                b.Property<string?>("ExitReason").HasColumnType("nvarchar(30)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("ProductionGroupId", "LivestockId", "JoinedOn").IsUnique();
                b.HasIndex("LivestockId").IsUnique().HasFilter("[LeftOn] IS NULL");
                b.ToTable("ProductionGroupMembers", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockProductionStageHistory", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("LivestockId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<string>("Stage").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<DateOnly>("StartedOn").HasColumnType("date");
                b.Property<DateOnly?>("EndedOn").HasColumnType("date");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("LivestockId", "StartedOn");
                b.ToTable("LivestockProductionStageHistory", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedProduct", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(150)");
                b.Property<string?>("Brand").HasColumnType("nvarchar(100)");
                b.Property<string?>("Description").HasColumnType("nvarchar(max)");
                b.Property<decimal>("DefaultUnitWeightKg").HasColumnType("decimal(10,3)");
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("Name", "Brand");
                b.ToTable("FeedProducts", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedSupplier", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(150)");
                b.Property<string?>("ContactPerson").HasColumnType("nvarchar(150)");
                b.Property<string?>("PhoneNumber").HasColumnType("nvarchar(50)");
                b.Property<string?>("Email").HasColumnType("nvarchar(150)");
                b.Property<string?>("Address").HasColumnType("nvarchar(max)");
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.ToTable("FeedSuppliers", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedSupplierPrice", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedProductId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedSupplierId").HasColumnType("uniqueidentifier");
                b.Property<decimal>("PricePerUnit").HasColumnType("decimal(18,2)");
                b.Property<decimal>("UnitWeightKg").HasColumnType("decimal(10,3)");
                b.Property<DateOnly>("EffectiveFrom").HasColumnType("date");
                b.Property<DateOnly?>("EffectiveTo").HasColumnType("date");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("FeedProductId", "FeedSupplierId", "EffectiveFrom");
                b.ToTable("FeedSupplierPrices", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedPurchase", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedProductId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedSupplierId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("BatchId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<string?>("ProductionStage").HasColumnType("nvarchar(30)");
                b.Property<string>("PurchaseReference").IsRequired().HasColumnType("nvarchar(80)");
                b.Property<DateOnly>("PurchaseDate").HasColumnType("date");
                b.Property<decimal>("QuantityPurchasedKg").HasColumnType("decimal(12,3)");
                b.Property<decimal>("PackageCount").HasColumnType("decimal(10,2)");
                b.Property<decimal>("UnitWeightKg").HasColumnType("decimal(10,3)");
                b.Property<decimal>("PricePerPackage").HasColumnType("decimal(18,2)");
                b.Property<decimal>("DiscountAmount").HasColumnType("decimal(18,2)");
                b.Property<decimal>("DeliveryCost").HasColumnType("decimal(18,2)");
                b.Property<decimal>("TotalCost").HasColumnType("decimal(18,2)");
                b.Property<DateOnly?>("FirstConsumedOn").HasColumnType("date");
                b.Property<DateOnly?>("LastConsumedOn").HasColumnType("date");
                b.Property<DateOnly?>("DepletedOn").HasColumnType("date");
                b.Property<string>("Status").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("PurchaseReference").IsUnique();
                b.HasIndex("FeedProductId", "PurchaseDate");
                b.HasIndex("ProductionGroupId");
                b.ToTable("FeedPurchases", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedStockTransaction", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedProductId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("FeedPurchaseId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<string>("TransactionType").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<DateOnly>("TransactionDate").HasColumnType("date");
                b.Property<decimal>("QuantityKg").HasColumnType("decimal(12,3)");
                b.Property<decimal?>("UnitCost").HasColumnType("decimal(18,2)");
                b.Property<string?>("Reference").HasColumnType("nvarchar(max)");
                b.Property<string?>("Reason").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("FeedProductId", "TransactionDate");
                b.ToTable("FeedStockTransactions", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedProductId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("FeedPurchaseId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("LivestockId").HasColumnType("uniqueidentifier");
                b.Property<Guid?>("StageHistoryId").HasColumnType("uniqueidentifier");
                b.Property<DateOnly>("ConsumptionDate").HasColumnType("date");
                b.Property<decimal>("QuantityKg").HasColumnType("decimal(12,3)");
                b.Property<string?>("RecordedBy").HasColumnType("nvarchar(150)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("ProductionGroupId", "ConsumptionDate");
                b.HasIndex("FeedPurchaseId", "ConsumptionDate");
                b.ToTable("FeedConsumptionRecords", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.GeneralLivestockExpense", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<string>("LivestockType").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                b.Property<string>("Category").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
                b.Property<string>("Description").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<decimal>("Amount").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<DateOnly>("ExpenseDate").HasColumnType("date");
                b.Property<string?>("SupplierName").HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<string?>("ReceiptNumber").HasMaxLength(100).HasColumnType("nvarchar(100)");
                b.Property<string?>("Notes").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("LivestockType", "ExpenseDate");
                b.ToTable("GeneralLivestockExpenses", (string)null);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.GeneralLivestockExpenseAllocation", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("GeneralLivestockExpenseId").HasColumnType("uniqueidentifier");
                b.Property<Guid>("LivestockId").HasColumnType("uniqueidentifier");
                b.Property<decimal>("AllocatedAmount").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<DateTimeOffset>("AllocatedAt").HasColumnType("datetimeoffset");
                b.Property<string>("AllocationMethod").IsRequired().HasMaxLength(40).HasColumnType("nvarchar(40)");
                b.Property<string?>("Notes").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("GeneralLivestockExpenseId", "LivestockId");
                b.HasIndex("LivestockId");
                b.ToTable("GeneralLivestockExpenseAllocations", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupExpense", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<string>("Category").IsRequired().HasColumnType("nvarchar(30)");
                b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(250)");
                b.Property<decimal>("Amount").HasColumnType("decimal(18,2)");
                b.Property<DateOnly>("ExpenseDate").HasColumnType("date");
                b.Property<string?>("Reference").HasColumnType("nvarchar(max)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("ProductionGroupId", "ExpenseDate");
                b.ToTable("ProductionGroupExpenses", (string)null);
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupValuation", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<Guid>("ProductionGroupId").HasColumnType("uniqueidentifier");
                b.Property<DateOnly>("ValuationDate").HasColumnType("date");
                b.Property<decimal?>("AverageWeightKg").HasColumnType("decimal(10,2)");
                b.Property<decimal?>("ExpectedPricePerKg").HasColumnType("decimal(18,2)");
                b.Property<decimal>("EstimatedMarketValue").HasColumnType("decimal(18,2)");
                b.Property<decimal>("AccumulatedCost").HasColumnType("decimal(18,2)");
                b.Property<decimal?>("ProjectedProfit").HasColumnType("decimal(18,2)");
                b.Property<string?>("Notes").HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("ProductionGroupId", "ValuationDate");
                b.ToTable("ProductionGroupValuations", (string)null);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroup", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.LivestockBatch", null).WithMany().HasForeignKey("BatchId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBatchMember", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.LivestockBatch", null).WithMany().HasForeignKey("BatchId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockBatchMember", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.Livestock", null).WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupMember", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupMember", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.Livestock", null).WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockProductionStageHistory", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.Livestock", null).WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockProductionStageHistory", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedSupplierPrice", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedProduct", null).WithMany().HasForeignKey("FeedProductId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedSupplierPrice", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedSupplier", null).WithMany().HasForeignKey("FeedSupplierId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedPurchase", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedProduct", null).WithMany().HasForeignKey("FeedProductId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedPurchase", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedSupplier", null).WithMany().HasForeignKey("FeedSupplierId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedPurchase", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.LivestockBatch", null).WithMany().HasForeignKey("BatchId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedPurchase", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedStockTransaction", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedProduct", null).WithMany().HasForeignKey("FeedProductId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedStockTransaction", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedPurchase", null).WithMany().HasForeignKey("FeedPurchaseId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedStockTransaction", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedProduct", null).WithMany().HasForeignKey("FeedProductId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.FeedPurchase", null).WithMany().HasForeignKey("FeedPurchaseId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.Livestock", null).WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.FeedConsumptionRecord", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.LivestockProductionStageHistory", null).WithMany().HasForeignKey("StageHistoryId").OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.GeneralLivestockExpenseAllocation", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.GeneralLivestockExpense", null).WithMany().HasForeignKey("GeneralLivestockExpenseId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.GeneralLivestockExpenseAllocation", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.Livestock", null).WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupExpense", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });
            modelBuilder.Entity("FarmCentral.Domain.Entities.ProductionGroupValuation", b =>
            {
                b.HasOne("FarmCentral.Domain.Entities.ProductionGroup", null).WithMany().HasForeignKey("ProductionGroupId").OnDelete(DeleteBehavior.Restrict) .IsRequired();
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.FarmSetting", b =>
            {
                b.Property<string>("Key").HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<DateTimeOffset>("UpdatedAt").HasColumnType("datetimeoffset");
                b.Property<string>("Value").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                b.HasKey("Key");
                b.ToTable("FarmSettings");
            });

            modelBuilder.Entity("FarmCentral.Domain.Entities.LivestockIncomeCalculation", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                b.Property<int>("AnimalCount").HasColumnType("int");
                b.Property<DateTimeOffset>("CalculatedAt").HasColumnType("datetimeoffset");
                b.Property<decimal>("Costs").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("datetimeoffset");
                b.Property<string>("Description").HasMaxLength(500).HasColumnType("nvarchar(500)");
                b.Property<string>("FiltersJson").HasColumnType("nvarchar(max)");
                b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.Property<decimal>("NetIncome").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<decimal>("Revenue").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<int>("SalesCount").HasColumnType("int");
                b.Property<string>("SelectedSaleIdsJson").IsRequired().HasColumnType("nvarchar(max)");
                b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("datetimeoffset");
                b.HasKey("Id");
                b.HasIndex("CalculatedAt");
                b.ToTable("LivestockIncomeCalculations", (string)null);
            });

#pragma warning restore 612, 618
        }
    }
}
