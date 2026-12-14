using FarmCentral.Application.Livestock;
using FarmCentral.Application.Livestock.Models;
using MediatR;

namespace FarmCentral.Application.Livestock.Queries.GetLivestock;

public sealed class GetLivestockQueryHandler(ILivestockStore store)
    : IRequestHandler<GetLivestockQuery, IReadOnlyList<LivestockDto>>
{
    public Task<IReadOnlyList<LivestockDto>> Handle(
        GetLivestockQuery request,
        CancellationToken cancellationToken) =>
        Task.FromResult(store.GetAll());
}
