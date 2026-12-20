using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;
namespace FarmCentral.Application.Abstractions;
public interface IFarmCentralDbContext
{
    DbSet<LivestockEntity> Livestock { get; }
    DbSet<FarmCentral.Domain.Entities.FarmSetting> FarmSettings { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockWeightHistory> LivestockWeightHistory { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockHealthRecord> LivestockHealthRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockVaccination> LivestockVaccinations { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockBreedingRecord> LivestockBreedingRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockBirthRecord> LivestockBirthRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockExpense> LivestockExpenses { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockTransaction> LivestockTransactions { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockHeatRecord> LivestockHeatRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockStudRecord> LivestockStudRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockFeedingRecord> LivestockFeedingRecords { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockBatch> LivestockBatches { get; }
    DbSet<FarmCentral.Domain.Entities.ProductionGroup> ProductionGroups { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockBatchMember> LivestockBatchMembers { get; }
    DbSet<FarmCentral.Domain.Entities.ProductionGroupMember> ProductionGroupMembers { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockProductionStageHistory> LivestockProductionStageHistory { get; }
    DbSet<FarmCentral.Domain.Entities.FeedProduct> FeedProducts { get; }
    DbSet<FarmCentral.Domain.Entities.FeedSupplier> FeedSuppliers { get; }
    DbSet<FarmCentral.Domain.Entities.FeedSupplierPrice> FeedSupplierPrices { get; }
    DbSet<FarmCentral.Domain.Entities.FeedPurchase> FeedPurchases { get; }
    DbSet<FarmCentral.Domain.Entities.FeedStockTransaction> FeedStockTransactions { get; }
    DbSet<FarmCentral.Domain.Entities.FeedConsumptionRecord> FeedConsumptionRecords { get; }
    DbSet<FarmCentral.Domain.Entities.ProductionGroupExpense> ProductionGroupExpenses { get; }
    DbSet<FarmCentral.Domain.Entities.ProductionGroupValuation> ProductionGroupValuations { get; }
    DbSet<FarmCentral.Domain.Entities.GeneralLivestockExpense> GeneralLivestockExpenses { get; }
    DbSet<FarmCentral.Domain.Entities.GeneralLivestockExpenseAllocation> GeneralLivestockExpenseAllocations { get; }
    DbSet<FarmCentral.Domain.Entities.LivestockIncomeCalculation> LivestockIncomeCalculations { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
