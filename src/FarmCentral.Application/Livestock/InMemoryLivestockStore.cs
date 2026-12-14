using System.Collections.Concurrent;
using FarmCentral.Application.Livestock.Models;

namespace FarmCentral.Application.Livestock;

// Legacy implementation retained for compatibility; production handlers use IFarmCentralDbContext.
public interface ILivestockStore
{
    IReadOnlyList<LivestockDto> GetAll();
    LivestockDto? GetById(Guid id);
    LivestockDto Add(string tagNumber, string name, string type, DateOnly? birthDate);
}

public sealed class InMemoryLivestockStore : ILivestockStore
{
    private readonly ConcurrentDictionary<Guid, LivestockDto> _livestock = new();

    public InMemoryLivestockStore()
    {
        AddSeed(Guid.Parse("11111111-1111-1111-1111-111111111111"), "CAT-001", "Bessie", "Cattle", new DateOnly(2023, 3, 12));
        AddSeed(Guid.Parse("22222222-2222-2222-2222-222222222222"), "GOAT-001", "Billy", "Goat", new DateOnly(2024, 1, 8));
        AddSeed(Guid.Parse("33333333-3333-3333-3333-333333333333"), "PIG-001", "Porky", "Pig", new DateOnly(2024, 6, 20));
    }

    public IReadOnlyList<LivestockDto> GetAll() => _livestock.Values.OrderBy(x => x.TagNumber).ToArray();
    public LivestockDto? GetById(Guid id) => _livestock.TryGetValue(id, out var animal) ? animal : null;

    public LivestockDto Add(string tagNumber, string name, string type, DateOnly? birthDate)
    {
        var animal = new LivestockDto(Guid.NewGuid(), tagNumber, name, type, null, "Unknown",
            birthDate, null, null, null, "Active", null);
        _livestock[animal.Id] = animal;
        return animal;
    }

    private void AddSeed(Guid id, string tagNumber, string name, string type, DateOnly birthDate) =>
        _livestock[id] = new LivestockDto(id, tagNumber, name, type, null, "Unknown",
            birthDate, null, null, null, "Active", null);
}
