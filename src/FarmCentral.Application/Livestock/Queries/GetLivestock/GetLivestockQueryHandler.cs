using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FarmCentral.Domain.Entities;
namespace FarmCentral.Application.Livestock.Queries.GetLivestock;
public sealed class GetLivestockQueryHandler(IFarmCentralDbContext db):IRequestHandler<GetLivestockQuery,PagedResult<LivestockDto>>
{
 public async Task<PagedResult<LivestockDto>> Handle(GetLivestockQuery r,CancellationToken ct)
 {
  var page=Math.Max(1,r.Page); var size=Math.Clamp(r.PageSize,1,100); var q=db.Livestock.AsNoTracking();
  if(!string.IsNullOrWhiteSpace(r.Search)){var s=r.Search.Trim();q=q.Where(x=>x.TagNumber.Contains(s)||x.Name.Contains(s));}
  if(!string.IsNullOrWhiteSpace(r.Type)){if(!Enum.TryParse<LivestockType>(r.Type,true,out var t)||!Enum.IsDefined(t))throw new ArgumentException("Invalid livestock type.");q=q.Where(x=>x.Type==t);}
  if(!string.IsNullOrWhiteSpace(r.Status)){if(!Enum.TryParse<LivestockStatus>(r.Status,true,out var s)||!Enum.IsDefined(s))throw new ArgumentException("Invalid livestock status.");q=q.Where(x=>x.Status==s);}
  var total=await q.CountAsync(ct);var items=await q.OrderBy(x=>x.TagNumber).Skip((page-1)*size).Take(size).ToListAsync(ct);
  return new PagedResult<LivestockDto>(items.Select(LivestockMapping.ToDto).ToArray(),page,size,total);
 }
}
