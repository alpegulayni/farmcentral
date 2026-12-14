using FarmCentral.Application.Livestock.Models;
using MediatR;
namespace FarmCentral.Application.Livestock.Queries.GetLivestock;
public sealed record GetLivestockQuery(string? Search=null,string? Type=null,string? Status=null,int Page=1,int PageSize=20):IRequest<PagedResult<LivestockDto>>;
public sealed record PagedResult<T>(IReadOnlyList<T> Items,int Page,int PageSize,int TotalCount);
