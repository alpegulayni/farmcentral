namespace FarmCentral.Application.Livestock.Models;

public sealed record LivestockDto(
    Guid Id,
    string TagNumber,
    string Name,
    string Type,
    DateOnly? BirthDate,
    string Status);
