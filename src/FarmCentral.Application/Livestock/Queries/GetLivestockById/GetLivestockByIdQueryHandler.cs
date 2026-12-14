using FarmCentral.Application.Livestock;
using FarmCentral.Application.Livestock.Models;
using MediatR;

namespace FarmCentral.Application.Livestock.Queries.GetLivestockById;

public sealed class GetLivestockByIdQueryHandler(ILivestockStore store)
    : IRequestHandler<GetLivestockByIdQuery, LivestockDto?>
{
    public Task<LivestockDto?> Handle(
        GetLivestockByIdQuery request,
        CancellationToken cancellationToken) =>
        Task.FromResult(store.GetById(request.Id));
}
