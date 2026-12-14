namespace FarmCentral.Application.Livestock.Models;
public sealed record LivestockDto(Guid Id,int DisplayNumber,string TagNumber,string Name,string Type,string? Breed,string Gender,DateOnly? BirthDate,DateOnly? DateAcquired,decimal? AcquisitionCost,decimal? CurrentWeight,string Status,string? Notes,string? PhotoUrl);
