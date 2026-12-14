using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace FarmCentral.Application.Livestock.Commands.UpdateLivestock;
public sealed class UpdateLivestockCommandHandler(IFarmCentralDbContext db):IRequestHandler<UpdateLivestockCommand,LivestockDto?>
{
 public async Task<LivestockDto?> Handle(UpdateLivestockCommand r,CancellationToken ct){var a=await db.Livestock.FirstOrDefaultAsync(x=>x.Id==r.Id,ct);if(a is null)return null;a.UpdateRegistrationDetails(r.Name,r.Type,r.Gender,r.Breed,r.BirthDate,r.DateAcquired,r.AcquisitionCost,r.CurrentWeight,r.Notes);await db.SaveChangesAsync(ct);return LivestockMapping.ToDto(a);}
}
