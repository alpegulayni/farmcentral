using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace FarmCentral.Application.Livestock.Commands.CreateLivestock;
public sealed class CreateLivestockCommandHandler(IFarmCentralDbContext db):IRequestHandler<CreateLivestockCommand,LivestockDto>
{
 public async Task<LivestockDto> Handle(CreateLivestockCommand r,CancellationToken ct)
 {
  var tag=r.TagNumber?.Trim();
  if(string.IsNullOrWhiteSpace(tag)) throw new ArgumentException("Tag number is required.");
  if(string.IsNullOrWhiteSpace(r.Name)) throw new ArgumentException("Name is required.");
  if(await db.Livestock.AnyAsync(x=>x.TagNumber==tag,ct)) throw new InvalidOperationException($"Tag number '{tag}' already exists.");
  var a=new LivestockEntity(tag,r.Name,r.Type,r.Gender,r.Breed,r.BirthDate,r.DateAcquired,r.AcquisitionCost,r.CurrentWeight,r.Status,r.Notes);
  db.Livestock.Add(a); await db.SaveChangesAsync(ct); return LivestockMapping.ToDto(a);
 }
}
