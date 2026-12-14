using FarmCentral.Application.Abstractions;using MediatR;using Microsoft.EntityFrameworkCore;
namespace FarmCentral.Application.Livestock.Commands.DeleteLivestock;
public sealed class DeleteLivestockCommandHandler(IFarmCentralDbContext db):IRequestHandler<DeleteLivestockCommand,bool>
{public async Task<bool> Handle(DeleteLivestockCommand r,CancellationToken ct){var a=await db.Livestock.FirstOrDefaultAsync(x=>x.Id==r.Id,ct);if(a is null)return false;db.Livestock.Remove(a);await db.SaveChangesAsync(ct);return true;}}