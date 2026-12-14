using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;
namespace FarmCentral.Infrastructure.Persistence;
public sealed class FarmCentralDbContext(DbContextOptions<FarmCentralDbContext> options) : DbContext(options), IFarmCentralDbContext
{
    public DbSet<LivestockEntity> Livestock => Set<LivestockEntity>();
    public DbSet<LivestockWeightHistory> LivestockWeightHistory => Set<LivestockWeightHistory>();
    public DbSet<LivestockHealthRecord> LivestockHealthRecords => Set<LivestockHealthRecord>();
    public DbSet<LivestockVaccination> LivestockVaccinations => Set<LivestockVaccination>();
    public DbSet<LivestockBreedingRecord> LivestockBreedingRecords => Set<LivestockBreedingRecord>();
    public DbSet<LivestockBirthRecord> LivestockBirthRecords => Set<LivestockBirthRecord>();
    public DbSet<LivestockExpense> LivestockExpenses => Set<LivestockExpense>();
    public DbSet<LivestockTransaction> LivestockTransactions => Set<LivestockTransaction>();
    public DbSet<LivestockHeatRecord> LivestockHeatRecords => Set<LivestockHeatRecord>();
    public DbSet<LivestockStudRecord> LivestockStudRecords => Set<LivestockStudRecord>();
    public DbSet<LivestockFeedingRecord> LivestockFeedingRecords => Set<LivestockFeedingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<LivestockEntity>(e =>
        {
            e.ToTable("Livestock"); e.HasKey(x => x.Id);
            e.Property(x => x.DisplayNumber).UseIdentityColumn();
            e.HasIndex(x => x.DisplayNumber).IsUnique();
            e.Property(x => x.TagNumber).HasMaxLength(50).IsRequired(); e.HasIndex(x => x.TagNumber).IsUnique();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired(); e.Property(x => x.MicrochipNumber).HasMaxLength(100);
            e.Property(x => x.PhotoUrl).HasMaxLength(500); e.Property(x => x.Type).HasConversion<string>().HasMaxLength(50);
            e.Property(x => x.Breed).HasMaxLength(100); e.Property(x => x.Gender).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Color).HasMaxLength(50); e.Property(x => x.AcquisitionType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.PurchaseAmount).HasPrecision(18,2); e.Property(x => x.PurchaseLocation).HasMaxLength(255);
            e.Property(x => x.SellerName).HasMaxLength(150); e.Property(x => x.CurrentWeight).HasPrecision(10,2);
            e.Property(x => x.BodyConditionScore).HasPrecision(3,1); e.Property(x => x.HealthStatus).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.BreedingStatus).HasConversion<string>().HasMaxLength(30); e.Property(x => x.PenNumber).HasMaxLength(50);
            e.Property(x => x.CurrentMarketValue).HasPrecision(18,2); e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.MotherId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.FatherId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.MicrochipNumber); e.HasIndex(x => new { x.Type, x.Status });
        });
        ConfigureAnimalRecord<LivestockWeightHistory>(modelBuilder, "LivestockWeightHistory");
        ConfigureAnimalRecord<LivestockHealthRecord>(modelBuilder, "LivestockHealthRecords");
        ConfigureAnimalRecord<LivestockVaccination>(modelBuilder, "LivestockVaccinations");
        ConfigureAnimalRecord<LivestockExpense>(modelBuilder, "LivestockExpenses");
        ConfigureAnimalRecord<LivestockTransaction>(modelBuilder, "LivestockTransactions");
        ConfigureAnimalRecord<LivestockHeatRecord>(modelBuilder, "LivestockHeatRecords");
        ConfigureAnimalRecord<LivestockFeedingRecord>(modelBuilder, "LivestockFeedingRecords");
        modelBuilder.Entity<LivestockFeedingRecord>(e =>
        {
            e.Property(x => x.RecordType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.FeedName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            e.Property(x => x.Caretaker).HasMaxLength(150);
            e.HasIndex(x => new { x.LivestockId, x.FeedingDate });
        });
        modelBuilder.Entity<LivestockBreedingRecord>(e =>
        {
            e.ToTable("LivestockBreedingRecords"); e.HasKey(x => x.Id);
            e.Property(x => x.BreedingMethod).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.PregnancyStatus).HasConversion<string>().HasMaxLength(30);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.FemaleLivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.MaleLivestockId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<LivestockBirthRecord>(e =>
        {
            e.ToTable("LivestockBirthRecords"); e.HasKey(x => x.Id);
            e.Property(x => x.DeliveryType).HasConversion<string>().HasMaxLength(30);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.MotherId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.FatherId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<LivestockStudRecord>(e =>
        {
            e.ToTable("LivestockStudRecords"); e.HasKey(x => x.Id);
            e.Property(x => x.ExternalStudName).HasMaxLength(150); e.Property(x => x.StudOwnerName).HasMaxLength(150);
            e.Property(x => x.StudBreed).HasMaxLength(100); e.Property(x => x.BreedingMethod).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.StudFee).HasPrecision(18,2);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.FemaleLivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.StudLivestockId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<LivestockVaccination>().Property(x => x.TreatmentType).HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<LivestockHealthRecord>().Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<LivestockExpense>().Property(x => x.ExpenseCategory).HasConversion<string>().HasMaxLength(50);
        modelBuilder.Entity<LivestockTransaction>().Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(30);

        modelBuilder.Entity<LivestockExpense>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);
        modelBuilder.Entity<LivestockTransaction>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);
        modelBuilder.Entity<LivestockWeightHistory>()
            .Property(x => x.Weight)
            .HasPrecision(10, 2);
        modelBuilder.Entity<LivestockHeatRecord>().HasIndex(x => new { x.LivestockId, x.HeatStartAt });
    }
    private static void ConfigureAnimalRecord<TEntity>(ModelBuilder modelBuilder, string tableName) where TEntity : Entity
    {
        modelBuilder.Entity<TEntity>(e =>
        {
            e.ToTable(tableName); e.HasKey("Id");
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey("LivestockId").OnDelete(DeleteBehavior.Restrict);
        });
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
            if (entry.State == EntityState.Modified) entry.Property(nameof(Entity.UpdatedAt)).CurrentValue = DateTimeOffset.UtcNow;
        return base.SaveChangesAsync(cancellationToken);
    }
}
