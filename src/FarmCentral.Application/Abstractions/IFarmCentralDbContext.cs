using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;
namespace FarmCentral.Application.Abstractions;
public interface IFarmCentralDbContext
{
    DbSet<LivestockEntity> Livestock { get; }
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
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
