using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;

namespace FarmCentral.Infrastructure.Persistence;

public sealed class FarmCentralDbContext(DbContextOptions<FarmCentralDbContext> options)
    : DbContext(options), IFarmCentralDbContext
{
    public DbSet<LivestockEntity> Livestock => Set<LivestockEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LivestockEntity>(entity =>
        {
            entity.ToTable("livestock");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TagNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.TagNumber).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(32);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Property(nameof(Entity.UpdatedAt)).CurrentValue = DateTimeOffset.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
