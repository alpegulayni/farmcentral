using FarmCentral.Application.Livestock.Models;
using FarmCentral.Domain.Entities;
using MediatR;
namespace FarmCentral.Application.Livestock.Commands.CreateLivestock;
public sealed record CreateLivestockCommand(string TagNumber,string Name,LivestockType Type,LivestockGender Gender,string? Breed,DateOnly? BirthDate,DateOnly? DateAcquired,decimal? AcquisitionCost,decimal? CurrentWeight,LivestockStatus Status,string? Notes):IRequest<LivestockDto>;
