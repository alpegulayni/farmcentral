using LivestockEntity = FarmCentral.Domain.Entities.Livestock;

namespace FarmCentral.Application.Livestock.Models;

public static class LivestockMapping
{
    public static LivestockDto ToDto(LivestockEntity animal) => new(
        animal.Id,
        animal.DisplayNumber,
        animal.TagNumber,
        animal.Name,
        animal.Type.ToString(),
        animal.Breed,
        animal.Gender.ToString(),
        animal.BirthDate,
        animal.DateAcquired,
        animal.PurchaseAmount,
        animal.CurrentWeight,
        animal.Status.ToString(),
        animal.Notes,
        string.IsNullOrWhiteSpace(animal.PhotoUrl) ? null : $"/api/v1/livestock/{animal.Id}/photo");
}
