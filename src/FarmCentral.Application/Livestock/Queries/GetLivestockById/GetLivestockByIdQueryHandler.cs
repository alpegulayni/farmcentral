using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace FarmCentral.Application.Livestock.Queries.GetLivestockById;
public sealed class GetLivestockByIdQueryHandler(IFarmCentralDbContext db):IRequestHandler<GetLivestockByIdQuery,LivestockDto?>
{
 public async Task<LivestockDto?> Handle(GetLivestockByIdQuery r,CancellationToken ct){var a=await db.Livestock.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==r.Id,ct);return a is null?null:LivestockMapping.ToDto(a);}
}
