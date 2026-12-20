using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;
namespace FarmCentral.Infrastructure.Persistence;
public sealed class FarmCentralDbContext(DbContextOptions<FarmCentralDbContext> options) : DbContext(options), IFarmCentralDbContext
{
    public DbSet<LivestockEntity> Livestock => Set<LivestockEntity>();
    public DbSet<FarmSetting> FarmSettings => Set<FarmSetting>();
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

    public DbSet<LivestockBatch> LivestockBatches => Set<LivestockBatch>();
    public DbSet<ProductionGroup> ProductionGroups => Set<ProductionGroup>();
    public DbSet<LivestockBatchMember> LivestockBatchMembers => Set<LivestockBatchMember>();
    public DbSet<ProductionGroupMember> ProductionGroupMembers => Set<ProductionGroupMember>();
    public DbSet<LivestockProductionStageHistory> LivestockProductionStageHistory => Set<LivestockProductionStageHistory>();
    public DbSet<FeedProduct> FeedProducts => Set<FeedProduct>();
    public DbSet<FeedSupplier> FeedSuppliers => Set<FeedSupplier>();
    public DbSet<FeedSupplierPrice> FeedSupplierPrices => Set<FeedSupplierPrice>();
    public DbSet<FeedPurchase> FeedPurchases => Set<FeedPurchase>();
    public DbSet<FeedStockTransaction> FeedStockTransactions => Set<FeedStockTransaction>();
    public DbSet<FeedConsumptionRecord> FeedConsumptionRecords => Set<FeedConsumptionRecord>();
    public DbSet<ProductionGroupExpense> ProductionGroupExpenses => Set<ProductionGroupExpense>();
    public DbSet<ProductionGroupValuation> ProductionGroupValuations => Set<ProductionGroupValuation>();
    public DbSet<GeneralLivestockExpense> GeneralLivestockExpenses => Set<GeneralLivestockExpense>();
    public DbSet<GeneralLivestockExpenseAllocation> GeneralLivestockExpenseAllocations => Set<GeneralLivestockExpenseAllocation>();
    public DbSet<LivestockIncomeCalculation> LivestockIncomeCalculations => Set<LivestockIncomeCalculation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<GeneralLivestockExpense>(e =>
        {
            e.ToTable("GeneralLivestockExpenses"); e.HasKey(x => x.Id);
            e.Property(x => x.LivestockType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Category).HasMaxLength(80).IsRequired();
            e.Property(x => x.Description).HasMaxLength(250).IsRequired();
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.SupplierName).HasMaxLength(150);
            e.Property(x => x.ReceiptNumber).HasMaxLength(100);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasIndex(x => new { x.LivestockType, x.ExpenseDate });
        });
        modelBuilder.Entity<LivestockIncomeCalculation>(e =>
        {
            e.ToTable("LivestockIncomeCalculations"); e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.Revenue).HasPrecision(18, 2);
            e.Property(x => x.Costs).HasPrecision(18, 2);
            e.Property(x => x.NetIncome).HasPrecision(18, 2);
            e.Property(x => x.SelectedSaleIdsJson).IsRequired();
            e.HasIndex(x => x.CalculatedAt);
        });
        modelBuilder.Entity<GeneralLivestockExpenseAllocation>(e =>
        {
            e.ToTable("GeneralLivestockExpenseAllocations"); e.HasKey(x => x.Id);
            e.Property(x => x.AllocatedAmount).HasPrecision(18, 2);
            e.Property(x => x.AllocationMethod).HasMaxLength(40).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasOne<GeneralLivestockExpense>().WithMany().HasForeignKey(x => x.GeneralLivestockExpenseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.LivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.GeneralLivestockExpenseId, x.LivestockId });
        });
        modelBuilder.Entity<FarmSetting>(e =>
        {
            e.ToTable("FarmSettings"); e.HasKey(x => x.Key);
            e.Property(x => x.Key).HasMaxLength(150);
            e.Property(x => x.Value).HasMaxLength(100).IsRequired();
        });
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

        modelBuilder.Entity<LivestockBatch>(e =>
        {
            e.ToTable("LivestockBatches"); e.HasKey(x => x.Id);
            e.Property(x => x.BatchNumber).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.BatchNumber).IsUnique();
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.LivestockType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        });
        modelBuilder.Entity<ProductionGroup>(e =>
        {
            e.ToTable("ProductionGroups"); e.HasKey(x => x.Id);
            e.Property(x => x.GroupNumber).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.GroupNumber).IsUnique();
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.LivestockType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Purpose).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.TargetProfitMargin).HasPrecision(5, 2);
            e.Property(x => x.IncludeGeneralLivestockExpenses).HasDefaultValue(false);
            e.Property(x => x.IncludeProductionFeedCosts).HasDefaultValue(true);
            e.HasOne<LivestockBatch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.BatchId, x.Status });
            e.HasAlternateKey(x => new { x.Id, x.BatchId });
        });
        modelBuilder.Entity<LivestockBatchMember>(e =>
        {
            e.ToTable("LivestockBatchMembers"); e.HasKey(x => x.Id);
            e.HasOne<LivestockBatch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.LivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasAlternateKey(x => new { x.BatchId, x.LivestockId });
            e.HasIndex(x => x.LivestockId);
            e.HasIndex(x => x.LivestockId).IsUnique().HasFilter("[RemovedOn] IS NULL");
        });
        modelBuilder.Entity<ProductionGroupMember>(e =>
        {
            e.ToTable("ProductionGroupMembers"); e.HasKey(x => x.Id);
            e.Property(x => x.ExitReason).HasConversion<string>().HasMaxLength(30);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => new { x.ProductionGroupId, x.BatchId }).HasPrincipalKey(x => new { x.Id, x.BatchId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockBatchMember>().WithMany().HasForeignKey(x => new { x.BatchId, x.LivestockId }).HasPrincipalKey(x => new { x.BatchId, x.LivestockId }).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProductionGroupId, x.LivestockId, x.JoinedOn }).IsUnique();
            e.HasIndex(x => x.LivestockId).IsUnique().HasFilter("[LeftOn] IS NULL");
        });
        modelBuilder.Entity<LivestockProductionStageHistory>(e =>
        {
            e.ToTable("LivestockProductionStageHistory"); e.HasKey(x => x.Id);
            e.Property(x => x.Stage).HasConversion<string>().HasMaxLength(30);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.LivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.LivestockId, x.StartedOn });
        });
        modelBuilder.Entity<FeedProduct>(e =>
        {
            e.ToTable("FeedProducts"); e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Brand).HasMaxLength(100);
            e.Property(x => x.DefaultUnitWeightKg).HasPrecision(10, 3);
            e.HasIndex(x => new { x.Name, x.Brand });
        });
        modelBuilder.Entity<FeedSupplier>(e =>
        {
            e.ToTable("FeedSuppliers"); e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.ContactPerson).HasMaxLength(150);
            e.Property(x => x.PhoneNumber).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(150);
        });
        modelBuilder.Entity<FeedSupplierPrice>(e =>
        {
            e.ToTable("FeedSupplierPrices"); e.HasKey(x => x.Id);
            e.Property(x => x.PricePerUnit).HasPrecision(18, 2);
            e.Property(x => x.UnitWeightKg).HasPrecision(10, 3);
            e.HasOne<FeedProduct>().WithMany().HasForeignKey(x => x.FeedProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<FeedSupplier>().WithMany().HasForeignKey(x => x.FeedSupplierId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.FeedProductId, x.FeedSupplierId, x.EffectiveFrom });
        });
        modelBuilder.Entity<FeedPurchase>(e =>
        {
            e.ToTable("FeedPurchases"); e.HasKey(x => x.Id);
            e.Property(x => x.PurchaseReference).HasMaxLength(80).IsRequired();
            e.HasIndex(x => x.PurchaseReference).IsUnique();
            e.Property(x => x.ProductionStage).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.QuantityPurchasedKg).HasPrecision(12, 3);
            e.Property(x => x.PackageCount).HasPrecision(10, 2);
            e.Property(x => x.UnitWeightKg).HasPrecision(10, 3);
            e.Property(x => x.PricePerPackage).HasPrecision(18, 2);
            e.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            e.Property(x => x.DeliveryCost).HasPrecision(18, 2);
            e.Property(x => x.TotalCost).HasPrecision(18, 2);
            e.HasOne<FeedProduct>().WithMany().HasForeignKey(x => x.FeedProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<FeedSupplier>().WithMany().HasForeignKey(x => x.FeedSupplierId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockBatch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.FeedProductId, x.PurchaseDate });
            e.HasIndex(x => x.ProductionGroupId);
        });
        modelBuilder.Entity<FeedStockTransaction>(e =>
        {
            e.ToTable("FeedStockTransactions"); e.HasKey(x => x.Id);
            e.Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.QuantityKg).HasPrecision(12, 3);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.HasOne<FeedProduct>().WithMany().HasForeignKey(x => x.FeedProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<FeedPurchase>().WithMany().HasForeignKey(x => x.FeedPurchaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.FeedProductId, x.TransactionDate });
        });
        modelBuilder.Entity<FeedConsumptionRecord>(e =>
        {
            e.ToTable("FeedConsumptionRecords"); e.HasKey(x => x.Id);
            e.Property(x => x.QuantityKg).HasPrecision(12, 3);
            e.Property(x => x.RecordedBy).HasMaxLength(150);
            e.HasOne<FeedProduct>().WithMany().HasForeignKey(x => x.FeedProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<FeedPurchase>().WithMany().HasForeignKey(x => x.FeedPurchaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockEntity>().WithMany().HasForeignKey(x => x.LivestockId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<LivestockProductionStageHistory>().WithMany().HasForeignKey(x => x.StageHistoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProductionGroupId, x.ConsumptionDate });
            e.HasIndex(x => new { x.FeedPurchaseId, x.ConsumptionDate });
        });
        modelBuilder.Entity<ProductionGroupExpense>(e =>
        {
            e.ToTable("ProductionGroupExpenses"); e.HasKey(x => x.Id);
            e.Property(x => x.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Description).HasMaxLength(250).IsRequired();
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProductionGroupId, x.ExpenseDate });
        });
        modelBuilder.Entity<ProductionGroupValuation>(e =>
        {
            e.ToTable("ProductionGroupValuations"); e.HasKey(x => x.Id);
            e.Property(x => x.AverageWeightKg).HasPrecision(10, 2);
            e.Property(x => x.ExpectedPricePerKg).HasPrecision(18, 2);
            e.Property(x => x.EstimatedMarketValue).HasPrecision(18, 2);
            e.Property(x => x.AccumulatedCost).HasPrecision(18, 2);
            e.Property(x => x.ProjectedProfit).HasPrecision(18, 2);
            e.HasOne<ProductionGroup>().WithMany().HasForeignKey(x => x.ProductionGroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProductionGroupId, x.ValuationDate });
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
