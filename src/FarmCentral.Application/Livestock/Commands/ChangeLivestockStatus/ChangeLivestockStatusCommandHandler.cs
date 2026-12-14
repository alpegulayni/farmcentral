using FarmCentral.Application.Abstractions;using MediatR;using Microsoft.EntityFrameworkCore;
namespace FarmCentral.Application.Livestock.Commands.ChangeLivestockStatus;
public sealed class ChangeLivestockStatusCommandHandler(IFarmCentralDbContext db):IRequestHandler<ChangeLivestockStatusCommand,bool>
{public async Task<bool> Handle(ChangeLivestockStatusCommand r,CancellationToken ct){var a=await db.Livestock.FirstOrDefaultAsync(x=>x.Id==r.Id,ct);if(a is null)return false;a.ChangeStatus(r.Status);await db.SaveChangesAsync(ct);return true;}}