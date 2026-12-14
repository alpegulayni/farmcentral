using FarmCentral.Application.Livestock.Models;
using FarmCentral.Domain.Entities;
using MediatR;
namespace FarmCentral.Application.Livestock.Commands.UpdateLivestock;
public sealed record UpdateLivestockCommand(Guid Id,string Name,LivestockType Type,LivestockGender Gender,string? Breed,DateOnly? BirthDate,DateOnly? DateAcquired,decimal? AcquisitionCost,decimal? CurrentWeight,string? Notes):IRequest<LivestockDto?>;
