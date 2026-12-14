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
    private int _nextDisplayNumber;

    public InMemoryLivestockStore()
    {
        AddSeed(Guid.Parse("11111111-1111-1111-1111-111111111111"), 1, "CAT-001", "Bessie", "Cattle", new DateOnly(2023, 3, 12));
        AddSeed(Guid.Parse("22222222-2222-2222-2222-222222222222"), 2, "GOAT-001", "Billy", "Goat", new DateOnly(2024, 1, 8));
        AddSeed(Guid.Parse("33333333-3333-3333-3333-333333333333"), 3, "PIG-001", "Porky", "Pig", new DateOnly(2024, 6, 20));
        _nextDisplayNumber = 3;
    }

    public IReadOnlyList<LivestockDto> GetAll() => _livestock.Values.OrderBy(x => x.DisplayNumber).ToArray();
    public LivestockDto? GetById(Guid id) => _livestock.TryGetValue(id, out var animal) ? animal : null;

    public LivestockDto Add(string tagNumber, string name, string type, DateOnly? birthDate)
    {
        var displayNumber = Interlocked.Increment(ref _nextDisplayNumber);
        var animal = new LivestockDto(Guid.NewGuid(), displayNumber, tagNumber, name, type, null, "Unknown",
            birthDate, null, null, null, "Active", null, null);
        _livestock[animal.Id] = animal;
        return animal;
    }

    private void AddSeed(Guid id, int displayNumber, string tagNumber, string name, string type, DateOnly birthDate) =>
        _livestock[id] = new LivestockDto(id, displayNumber, tagNumber, name, type, null, "Unknown",
            birthDate, null, null, null, "Active", null, null);
}
