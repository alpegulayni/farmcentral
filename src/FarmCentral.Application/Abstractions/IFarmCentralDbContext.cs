using FarmCentral.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Application.Abstractions;

public interface IFarmCentralDbContext
{
    DbSet<Livestock> Livestock { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
