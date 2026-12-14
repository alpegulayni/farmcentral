using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;

namespace FarmCentral.Application.Abstractions;

public interface IFarmCentralDbContext
{
    DbSet<LivestockEntity> Livestock { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
